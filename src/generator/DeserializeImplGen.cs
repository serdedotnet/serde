using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
using static Serde.Diagnostics;
using static Serde.SerdeImplRoslynGenerator;

namespace Serde
{
    internal partial class DeserializeImplGen
    {
        /// <summary>
        /// Attributes placed on every generated async method. Async methods are only generated
        /// for net11.0 and later, where they're compiled as runtime-async.
        /// </summary>
        internal const string AsyncMethodAttributes = """
            [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            """;

        /// <summary>
        /// Whether the referenced Serde has the async deserialization API (net11.0 and later).
        /// </summary>
        internal static bool SupportsAsyncDeserialize(Compilation compilation) =>
            compilation.GetTypeByMetadataName("Serde.IAsyncDeserialize`1") is not null;

        /// <summary>
        /// Converts a generated ITypeDeserializer read call, like <c>ReadI32</c> or
        /// <c>ReadValue&lt;T, TProvider&gt;</c>, to its IAsyncTypeDeserializer equivalent.
        /// </summary>
        private static string ToAsyncReadCall(string readCall)
        {
            var genericStart = readCall.IndexOf('<');
            return genericStart < 0
                ? readCall + "Async"
                : readCall.Substring(0, genericStart) + "Async" + readCall.Substring(genericStart);
        }

        /// <summary>
        /// Generates the IDeserialize implementation and, when <paramref name="emitAsync"/> is
        /// set, the IAsyncDeserialize implementation. Both are generated from a single analysis
        /// of the type so that diagnostics are only reported once.
        /// </summary>
        internal static SourceBuilder GenDeserialize(
            GeneratorExecutionContext context,
            ITypeSymbol receiverType,
            INamedTypeSymbol? foreignType,
            ITypeSymbol? initializerScope,
            ImmutableList<(ITypeSymbol Receiver, ITypeSymbol Containing)> inProgress,
            bool emitAsync
        )
        {
            var typeFqn = receiverType.ToDisplayString();
            TypeSyntax typeSyntax = ParseTypeName(typeFqn);

            if (receiverType.IsAbstract)
            {
                var unionType = (INamedTypeSymbol)receiverType;
                return SymbolUtilities.IsAdjacentlyTaggedUnion(unionType)
                    ? GenAdjacentlyTaggedUnionDeserializeMethod(
                        context,
                        unionType,
                        initializerScope,
                        inProgress,
                        emitAsync
                    )
                    : GenUnionDeserializeMethod(unionType, emitAsync);
            }

            // Generate members for IDeserialize.Deserialize implementation
            var members =
                receiverType.TypeKind == TypeKind.Enum
                    ? GenerateEnumDeserializeMethod(context, receiverType, typeSyntax, emitAsync)
                    : GenerateCustomDeserializeMethod(
                        context,
                        receiverType,
                        typeSyntax,
                        foreignType,
                        initializerScope,
                        inProgress,
                        emitAsync
                    );
            return members;
        }

        /// <summary>
        /// Generates the method body for deserializing a union.
        /// Code looks like:
        /// <code>
        /// static T IDeserialize&lt;T&gt;Deserialize(IDeserializer deserializer)
        /// {
        ///   var serdeInfo = GetInfo(this);
        ///   var de = deserializer.ReadType(serdeInfo);
        ///   var (index, errorName) = de.TryReadIndexWithName(serdeInfo);
        ///   if (index == ITypeDeserializer.IndexNotFound)
        ///   {
        ///    throw new InvalidDeserializeValueException($"Unexpected value: {errorName}");
        ///   }
        ///   return index switch
        ///   {
        ///     {index} => deserializer.Deserialize({union member}),
        ///     ...
        ///     _ => throw new InvalidDeserializeValueException($"Unexpected index: {index}")
        ///   };
        /// }
        /// </code>
        /// </summary>
        private static SourceBuilder GenUnionDeserializeMethod(
            INamedTypeSymbol type,
            bool emitAsync
        )
        {
            Debug.Assert(type.IsAbstract);

            var members = SymbolUtilities.GetDUTypeMembers(type);
            var typeFqn = type.ToDisplayString();
            var membersBuilder = new StringBuilder();
            var asyncMembersBuilder = new StringBuilder();
            for (int i = 0; i < members.Length; i++)
            {
                var m = members[i];
                var typeArgs =
                    $"<{m.ToDisplayString()}, {SerdeInfoGenerator.GetUnionProxyName(m)}>";
                membersBuilder.AppendLine($"{i} => de.ReadValue{typeArgs}(_l_serdeInfo, {i}),");
                asyncMembersBuilder.AppendLine(
                    $"{i} => await de.ReadValueAsync{typeArgs}(_l_serdeInfo, {i}).ConfigureAwait(false),"
                );
            }

            var src = new SourceBuilder(
                $$"""
{{typeFqn}} IDeserialize<{{typeFqn}}>.Deserialize(IDeserializer deserializer)
{
    var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
    var de = deserializer.ReadType(_l_serdeInfo);
    var (index, errorName) = de.TryReadIndexWithName(_l_serdeInfo);
    if (index == ITypeDeserializer.IndexNotFound)
    {
        throw Serde.DeserializeException.UnknownMember(errorName!, _l_serdeInfo);
    }
    {{typeFqn}} _l_result = index switch {
        {{membersBuilder}}
        _ => throw new InvalidOperationException($"Unexpected index: {index}")
    };
    index = de.TryReadIndex(_l_serdeInfo);
    if (index != ITypeDeserializer.EndOfType)
    {
        throw Serde.DeserializeException.ExpectedEndOfType(index);
    }
    de.End(_l_serdeInfo);
    return _l_result;
}
"""
            );
            if (emitAsync)
            {
                src.AppendLine("");
                src.AppendLine(
                    $$"""
{{AsyncMethodAttributes}}
async global::System.Threading.Tasks.ValueTask<{{typeFqn}}> global::Serde.IAsyncDeserialize<{{typeFqn}}>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
{
    var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
    var de = await deserializer.ReadTypeAsync(_l_serdeInfo).ConfigureAwait(false);
    var (index, errorName) = await de.TryReadIndexWithNameAsync(_l_serdeInfo).ConfigureAwait(false);
    if (index == ITypeDeserializer.IndexNotFound)
    {
        throw Serde.DeserializeException.UnknownMember(errorName!, _l_serdeInfo);
    }
    {{typeFqn}} _l_result = index switch {
        {{asyncMembersBuilder}}
        _ => throw new InvalidOperationException($"Unexpected index: {index}")
    };
    index = await de.TryReadIndexAsync(_l_serdeInfo).ConfigureAwait(false);
    if (index != ITypeDeserializer.EndOfType)
    {
        throw Serde.DeserializeException.ExpectedEndOfType(index);
    }
    await de.EndAsync(_l_serdeInfo).ConfigureAwait(false);
    return _l_result;
}
"""
                );
            }
            return src;
        }

        /// <summary>
        /// Generates the method body for deserializing an adjacently tagged union. The members of
        /// the union type are read like a custom type. The tag selects the case, and the content
        /// is read as that case, so the tag must come before the content. Construct the selected
        /// case once the shared members and payload have been decoded.
        /// </summary>
        private static SourceBuilder GenAdjacentlyTaggedUnionDeserializeMethod(
            GeneratorExecutionContext context,
            INamedTypeSymbol type,
            ITypeSymbol? initializerScope,
            ImmutableList<(ITypeSymbol Receiver, ITypeSymbol Containing)> inProgress,
            bool emitAsync
        )
        {
            var typeFqn = type.ToDisplayString();
            var members = SymbolUtilities.GetDataMembers(type, SerdeUsage.Both, context);
            var options = SymbolUtilities.GetTypeOptions(type);
            var tagIndex = members.Count;
            var contentIndex = tagIndex + 1;

            var caseTypes = SymbolUtilities.GetDUTypeMembers(type);
            var tagArms = new SourceBuilder();
            var readContentArms = new SourceBuilder();
            var asyncReadContentArms = new SourceBuilder();
            var payloadLocals = new SourceBuilder();
            var payloadDeserializers = new SourceBuilder();
            var constructionArms = new SourceBuilder();
            for (int i = 0; i < caseTypes.Length; i++)
            {
                var t = caseTypes[i];
                var tString = t.ToDisplayString();
                var payloadName = $"_m_AdjacentPayload{i}";
                var payloadDeserializerName = $"_m_AdjacentPayloadDeserializer{i}";
                var payloadAsyncDeserializerName = $"_m_AdjacentPayloadAsyncDeserializer{i}";
                var payloadLocalName = $"_l_adjacentPayload{i}";
                var payloadMembers = SymbolUtilities.GetDataMembers(t, SerdeUsage.Both, context);
                var decodedMembers = payloadMembers.Where(m => !m.SkipDeserialize).ToList();
                bool hasMemberConflict = false;

                foreach (var payloadMember in payloadMembers)
                {
                    if (members.Any(m => m.Name == payloadMember.Name))
                    {
                        hasMemberConflict = true;
                        context.ReportDiagnostic(
                            CreateDiagnostic(
                                DiagId.ERR_AdjacentCaseMemberConflict,
                                payloadMember.Locations[0],
                                payloadMember.Name,
                                type
                            )
                        );
                    }
                }

                tagArms.AppendLine(
                    $"{SymbolDisplay.FormatLiteral(GetSerdeName(t), quote: true)} => {i},"
                );
                readContentArms.AppendLine(
                    $"""
                    case {i}:
                        {payloadLocalName} = typeDeserialize.ReadValue<{payloadName}>({TypeInfoLocalName}, {IndexLocalName}, {payloadDeserializerName}.Instance);
                        break;
                    """
                );
                asyncReadContentArms.AppendLine(
                    $"""
                    case {i}:
                        {payloadLocalName} = await typeDeserialize.ReadValueAsync<{payloadName}>({TypeInfoLocalName}, {IndexLocalName}, {payloadAsyncDeserializerName}.Instance).ConfigureAwait(false);
                        break;
                    """
                );
                payloadLocals.AppendLine($"{payloadName}? {payloadLocalName} = null;");

                var payloadFields = new SourceBuilder();
                var payloadConstructorParameters = new SourceBuilder();
                var payloadConstructorAssignments = new SourceBuilder();
                var payloadArguments = new List<string>();
                for (int fieldIndex = 0; fieldIndex < decodedMembers.Count; fieldIndex++)
                {
                    var memberType = decodedMembers[fieldIndex]
                        .Type.WithNullableAnnotation(decodedMembers[fieldIndex].NullableAnnotation)
                        .ToDisplayString();
                    var fieldName = $"_f{fieldIndex}";
                    var parameterName = $"p{fieldIndex}";
                    payloadFields.AppendLine($"internal readonly {memberType} {fieldName};");
                    payloadConstructorParameters.Append(fieldIndex == 0 ? "" : ", ");
                    payloadConstructorParameters.Append($"{memberType} {parameterName}");
                    payloadConstructorAssignments.AppendLine(
                        $"this.{fieldName} = {parameterName};"
                    );
                    payloadArguments.Add(GetLocalName(decodedMembers[fieldIndex]));
                }

                var payloadStruct = new SourceBuilder(
                    $$"""
                    private readonly struct {{payloadName}}
                    {
                        {{payloadFields}}
                        {{(
                        decodedMembers.Count == 0
                            ? ""
                            : $"internal {payloadName}({payloadConstructorParameters}) {{ {payloadConstructorAssignments} }}"
                    )}}
                    }
                    """
                );

                var (
                    payloadLocalsForRead,
                    payloadReadLoop,
                    payloadAsyncReadLoop,
                    payloadRequiredMask
                ) = GenReadFields(
                    context,
                    t,
                    payloadMembers,
                    initializerScope,
                    inProgress.Add((t, type)),
                    extraFields: [],
                    emitAsync
                );
                payloadDeserializers.AppendLine(
                    $$"""
                    {{payloadStruct}}

                    private sealed class {{payloadDeserializerName}} : IDeserialize<{{payloadName}}>
                    {
                        internal static readonly {{payloadDeserializerName}} Instance = new();

                        public ISerdeInfo SerdeInfo => s_adjacentUnion.CaseInfos[{{i}}];

                        public {{payloadName}} Deserialize(IDeserializer deserializer)
                        {
                            {{payloadLocalsForRead}}
                            {{payloadReadLoop}}
                            if (({{AssignedVarName}} & {{FormatMask(
                        payloadRequiredMask
                    )}}) != {{FormatMask(payloadRequiredMask)}})
                            {
                                throw Serde.DeserializeException.UnassignedMember({{AssignedVarName}}, {{FormatMask(
                        payloadRequiredMask
                    )}}, {{TypeInfoLocalName}});
                            }
                            return {{(
                        payloadArguments.Count == 0
                            ? $"new {payloadName}()"
                            : $"new {payloadName}({string.Join(", ", payloadArguments)})"
                    )}};
                        }
                    }
                    """
                );

                if (emitAsync)
                {
                    // A separate class, so that the sync output is unchanged for net10.0 consumers.
                    var payloadMask = FormatMask(payloadRequiredMask);
                    var payloadReturn =
                        payloadArguments.Count == 0
                            ? $"new {payloadName}()"
                            : $"new {payloadName}({string.Join(", ", payloadArguments)})";
                    payloadDeserializers.AppendLine(
                        $$"""

                        private sealed class {{payloadAsyncDeserializerName}} : global::Serde.IAsyncDeserialize<{{payloadName}}>
                        {
                            internal static readonly {{payloadAsyncDeserializerName}} Instance = new();

                            public ISerdeInfo SerdeInfo => s_adjacentUnion.CaseInfos[{{i}}];

                            {{AsyncMethodAttributes}}
                            public async global::System.Threading.Tasks.ValueTask<{{payloadName}}> DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
                            {
                                {{payloadLocalsForRead}}
                                {{payloadAsyncReadLoop}}
                                if (({{AssignedVarName}} & {{payloadMask}}) != {{payloadMask}})
                                {
                                    throw Serde.DeserializeException.UnassignedMember({{AssignedVarName}}, {{payloadMask}}, {{TypeInfoLocalName}});
                                }
                                return {{payloadReturn}};
                            }
                        }
                        """
                    );
                }

                if (hasMemberConflict)
                {
                    constructionArms.AppendLine(
                        $"case {i}: throw new InvalidOperationException(\"Cannot construct an adjacent union case with a shared-member name conflict.\");"
                    );
                    continue;
                }

                var constructorMembers = new List<DataMemberSymbol>(members);
                constructorMembers.AddRange(payloadMembers);
                string ConstructionLocalName(DataMemberSymbol member)
                {
                    for (int fieldIndex = 0; fieldIndex < decodedMembers.Count; fieldIndex++)
                    {
                        if (
                            SymbolEqualityComparer.Default.Equals(
                                member.Symbol,
                                decodedMembers[fieldIndex].Symbol
                            )
                        )
                        {
                            return $"{payloadLocalName}.GetValueOrDefault()._f{fieldIndex}";
                        }
                    }
                    return GetLocalName(member);
                }

                var creation = GenerateTypeCreation(
                    context,
                    tString,
                    t,
                    constructorMembers,
                    assignedMask: null,
                    getLocalName: ConstructionLocalName
                );
                constructionArms.AppendLine(
                    $$"""
                    case {{i}}:
                    {
                        {{creation}}
                        return newType;
                    }
                    """
                );
            }

            var tagBeforeContent =
                $"Expected '{options.Tag}' before '{options.Content}' in type '{GetSerdeName(type)}'.";
            var readTag = new SourceBuilder(
                $$"""
                _l_case = typeDeserialize.ReadString({{TypeInfoLocalName}}, {{IndexLocalName}}) switch
                {
                    {{tagArms}}
                    var _l_tag => throw Serde.DeserializeException.UnknownMember(_l_tag, {{TypeInfoLocalName}}),
                };
                """
            );
            var readContent = new SourceBuilder(
                $$"""
                switch (_l_case)
                {
                    {{readContentArms}}
                    default:
                        throw new Serde.DeserializeException({{SymbolDisplay.FormatLiteral(
                    tagBeforeContent,
                    quote: true
                )}});
                };
                """
            );
            var asyncReadTag = new SourceBuilder(
                $$"""
                _l_case = (await typeDeserialize.ReadStringAsync({{TypeInfoLocalName}}, {{IndexLocalName}}).ConfigureAwait(false)) switch
                {
                    {{tagArms}}
                    var _l_tag => throw Serde.DeserializeException.UnknownMember(_l_tag, {{TypeInfoLocalName}}),
                };
                """
            );
            var asyncReadContent = new SourceBuilder(
                $$"""
                switch (_l_case)
                {
                    {{asyncReadContentArms}}
                    default:
                        throw new Serde.DeserializeException({{SymbolDisplay.FormatLiteral(
                    tagBeforeContent,
                    quote: true
                )}});
                };
                """
            );
            var (locals, readLoop, asyncReadLoop, memberMask) = GenReadFields(
                context,
                type,
                members,
                initializerScope,
                inProgress,
                [
                    (tagIndex, readTag.ToString(), asyncReadTag.ToString(), true),
                    (contentIndex, readContent.ToString(), asyncReadContent.ToString(), true),
                ],
                emitAsync
            );
            // The tag is always required. The content is required unless the case has no members,
            // which is checked once the case is known.
            var requiredMask = FormatMask(memberMask | (1L << tagIndex));
            var contentMask = FormatMask(1L << contentIndex);
            var contentRequired = string.Join(
                " || ",
                caseTypes
                    .Select((caseType, index) => (caseType, index))
                    .Where(pair => SerdeInfoGenerator.HasContent(pair.caseType, context))
                    .Select(pair => $"_l_case == {pair.index}")
            );
            var contentPresenceCheck =
                contentRequired.Length == 0
                    ? ""
                    : $$"""
                        if (({{AssignedVarName}} & {{contentMask}}) == 0 && ({{contentRequired}}))
                        {
                            throw Serde.DeserializeException.UnassignedMember({{AssignedVarName}}, {{requiredMask}} | {{contentMask}}, {{TypeInfoLocalName}});
                        }
                        """;

            var result = new SourceBuilder(
                $$"""
{{typeFqn}} IDeserialize<{{typeFqn}}>.Deserialize(IDeserializer deserializer)
{
    {{locals}}
    {{payloadLocals}}
    int _l_case = -1;
    {{readLoop}}
    if (({{AssignedVarName}} & {{requiredMask}}) != {{requiredMask}})
    {
        throw Serde.DeserializeException.UnassignedMember({{AssignedVarName}}, {{requiredMask}}, {{TypeInfoLocalName}});
    }
    {{contentPresenceCheck}}
    switch (_l_case)
    {
        {{constructionArms}}
        default:
            throw new InvalidOperationException($"Unexpected case: {_l_case}");
    }
}

{{payloadDeserializers}}
"""
            );
            if (emitAsync)
            {
                result.AppendLine("");
                result.AppendLine(
                    $$"""
{{AsyncMethodAttributes}}
async global::System.Threading.Tasks.ValueTask<{{typeFqn}}> global::Serde.IAsyncDeserialize<{{typeFqn}}>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
{
    {{locals}}
    {{payloadLocals}}
    int _l_case = -1;
    {{asyncReadLoop}}
    if (({{AssignedVarName}} & {{requiredMask}}) != {{requiredMask}})
    {
        throw Serde.DeserializeException.UnassignedMember({{AssignedVarName}}, {{requiredMask}}, {{TypeInfoLocalName}});
    }
    {{contentPresenceCheck}}
    switch (_l_case)
    {
        {{constructionArms}}
        default:
            throw new InvalidOperationException($"Unexpected case: {_l_case}");
    }
}
"""
                );
            }
            return result;
        }

        /// <summary>
        /// Generates
        /// <code>
        /// T IDeserialize&lt;T&gt;.Deserialize(IDeserializer deserializer)
        /// {
        ///     var _local1 = default!;
        ///     ...
        ///     var _localN = default!;
        ///
        ///     var serdeInfo = {typeName}SerdeInfo.Instance;
        ///     var typDeserializer = deserializer.DeserializeType(serdeInfo);
        ///     while (true)
        ///     {
        ///         var (index, errorName) = typeDeserialize.TryReadIndexWithName(serdeInfo);
        ///         if (index == ITypeDeserializer.IndexNotFound)
        ///         {
        ///             throw new InvalidDeserializeValueException($"Unexpected value: {errorName}");
        ///         }
        ///         switch (index)
        ///         {
        ///         }
        ///     }
        /// }
        /// </code>
        /// </summary>
        private static SourceBuilder GenerateCustomDeserializeMethod(
            GeneratorExecutionContext context,
            ITypeSymbol type,
            TypeSyntax typeSyntax,
            INamedTypeSymbol? foreignType,
            ITypeSymbol? initializerScope,
            ImmutableList<(ITypeSymbol Receiver, ITypeSymbol Containing)> inProgress,
            bool emitAsync
        )
        {
            Debug.Assert(type.TypeKind != TypeKind.Enum);

            var members = SymbolUtilities.GetDataMembers(type, SerdeUsage.Both, context);
            var typeFqn = typeSyntax.ToString();
            var (locals, readLoop, asyncReadLoop, requiredMask) = GenReadFields(
                context,
                type,
                members,
                initializerScope,
                inProgress,
                extraFields: [],
                emitAsync
            );
            var typeCreationExpr = GenerateTypeCreation(
                context,
                typeFqn,
                type,
                members,
                FormatMask(requiredMask)
            );
            string foreignTypeConversionOpt = foreignType is not null
                ? $"({foreignType.ToDisplayString()})"
                : "";

            var interfaceString = (foreignType ?? type).ToDisplayString(SymbolUtilities.FqnFormat);
            var methodText = new SourceBuilder(
                $$"""
{{interfaceString}} Serde.IDeserialize<{{interfaceString}}>.Deserialize(IDeserializer deserializer)
{
    {{locals}}
    {{readLoop}}
    {{typeCreationExpr}}
    return {{foreignTypeConversionOpt}}newType;
}
"""
            );
            if (emitAsync)
            {
                methodText.AppendLine("");
                methodText.AppendLine(
                    $$"""
{{AsyncMethodAttributes}}
async global::System.Threading.Tasks.ValueTask<{{interfaceString}}> global::Serde.IAsyncDeserialize<{{interfaceString}}>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
{
    {{locals}}
    {{asyncReadLoop}}
    {{typeCreationExpr}}
    return {{foreignTypeConversionOpt}}newType;
}
"""
                );
            }
            return methodText;
        }

        private const string TypeInfoLocalName = "_l_serdeInfo";
        private const string IndexLocalName = "_l_index_";
        private const string IndexErrorName = "_l_errorName";

        /// <summary>
        /// Generates the locals that hold each member while deserializing, and the loop that reads
        /// the fields of the type into them, tracking which were assigned in <see
        /// cref="AssignedVarName"/>. Each of <paramref name="extraFields"/> is a field index and
        /// the statements that read it (sync and async), for fields that aren't members. When
        /// <paramref name="emitAsync"/> is set, an async version of the loop is generated from the
        /// same analysis, so diagnostics are only reported once.
        /// </summary>
        private static (
            string Locals,
            string ReadLoop,
            string? AsyncReadLoop,
            long RequiredMask
        ) GenReadFields(
            GeneratorExecutionContext context,
            ITypeSymbol type,
            List<DataMemberSymbol> members,
            ITypeSymbol? initializerScope,
            ImmutableList<(ITypeSymbol Receiver, ITypeSymbol Containing)> inProgress,
            List<(
                int Index,
                string ReadStatement,
                string? AsyncReadStatement,
                bool AlwaysRejectDuplicate
            )> extraFields,
            bool emitAsync
        )
        {
            var options = SymbolUtilities.GetTypeOptions(type);
            var assignedVarType = (members.Count + extraFields.Count) switch
            {
                <= 8 => "byte",
                <= 16 => "ushort",
                <= 32 => "uint",
                <= 64 => "ulong",
                _ => throw new InvalidOperationException("Too many members in type"),
            };
            var classScopeProxyMap = ProxyMap.FromSymbol(type);
            var casesBuilder = new SourceBuilder();
            var asyncCasesBuilder = new SourceBuilder();
            var localsBuilder = new StringBuilder();
            long assignedMaskValue = 0;
            var skippedIndices = new List<int>();
            for (int fieldIndex = 0; fieldIndex < members.Count; fieldIndex++)
            {
                if (members[fieldIndex].SkipDeserialize)
                {
                    skippedIndices.Add(fieldIndex);
                    continue;
                }

                var m = members[fieldIndex];
                var memberType = m
                    .Type.WithNullableAnnotation(m.NullableAnnotation)
                    .ToDisplayString();
                string readMethodName = "ReadValue";
                string readValueCall;

                var proxyContext = ProxyContext.Create(
                    classScopeProxyMap,
                    ProxyMap.FromSymbol(m.Symbol)
                );

                if (
                    Proxies.TryGetExplicitWrapper(
                        m,
                        context,
                        SerdeUsage.Deserialize,
                        inProgress,
                        proxyContext
                    ) is
                    { } explicitWrap
                )
                {
                    readValueCall = $"{readMethodName}<{memberType}, {explicitWrap}>";
                }
                else if (ImplementsSerde(m.Type, m.Type, context, SerdeUsage.Deserialize))
                {
                    readValueCall = $"{readMethodName}<{memberType}, {memberType}>";
                }
                else if (Proxies.TryGetPrimitiveName(m.Type) is { } primitiveName)
                {
                    readValueCall = $"Read{primitiveName}";
                }
                else if (
                    Proxies.TryGetImplicitWrapper(
                        m.Type,
                        context,
                        SerdeUsage.Deserialize,
                        inProgress,
                        proxyContext
                    ) is
                    { Proxy: { } wrap }
                )
                {
                    readValueCall = $"{readMethodName}<{memberType}, {wrap}>";
                }
                else
                {
                    // No built-in handling and doesn't implement IDeserialize, error
                    context.ReportDiagnostic(
                        CreateDiagnostic(
                            DiagId.ERR_DoesntImplementInterface,
                            m.Locations[0],
                            m.Symbol,
                            memberType,
                            "Serde.IDeserializeProvider<T>"
                        )
                    );
                    readValueCall = $"ReadValue<{memberType}, {memberType}>";
                }
                var localName = GetLocalName(m);
                var (initializer, isRequired) = m.GetDeserializeInitializer(
                    context.Compilation,
                    initializerScope
                );
                localsBuilder.AppendLine($"{memberType} {localName} = {initializer};");
                var asyncReadCall = ToAsyncReadCall(readValueCall);
                AppendFieldCase(
                    fieldIndex,
                    $"{localName} = typeDeserialize.{readValueCall}({TypeInfoLocalName}, {IndexLocalName});",
                    $"{localName} = await typeDeserialize.{asyncReadCall}({TypeInfoLocalName}, {IndexLocalName}).ConfigureAwait(false);",
                    alwaysRejectDuplicate: false
                );

                if (isRequired)
                {
                    assignedMaskValue |= 1L << fieldIndex;
                }
            }
            foreach (
                var (index, readStatement, asyncReadStatement, alwaysRejectDuplicate) in extraFields
            )
            {
                AppendFieldCase(index, readStatement, asyncReadStatement, alwaysRejectDuplicate);
            }
            // Skipped members fall through to the unknown member case, so they must come directly
            // before it.
            foreach (var i in skippedIndices)
            {
                casesBuilder.AppendLine($"case {i}:");
                asyncCasesBuilder.AppendLine($"case {i}:");
            }
            var unknownMemberBehavior = options.DenyUnknownMembers
                ? $"""
                    throw Serde.DeserializeException.UnknownMember(_l_errorName!, {TypeInfoLocalName});
                    """
                : $"""
                    typeDeserialize.SkipValue(_l_serdeInfo, {IndexLocalName});
                    break;
                    """;
            var asyncUnknownMemberBehavior = options.DenyUnknownMembers
                ? unknownMemberBehavior
                : $"""
                    await typeDeserialize.SkipValueAsync(_l_serdeInfo, {IndexLocalName}).ConfigureAwait(false);
                    break;
                    """;
            AppendTrailingCases(casesBuilder, unknownMemberBehavior);
            AppendTrailingCases(asyncCasesBuilder, asyncUnknownMemberBehavior);

            var errorNameOrDiscard = options.DenyUnknownMembers ? IndexErrorName : "_";
            var readLoop = new SourceBuilder(
                $$"""
                {{assignedVarType}} {{AssignedVarName}} = 0;

                var {{TypeInfoLocalName}} = global::Serde.SerdeInfoProvider.GetInfo(this);
                var typeDeserialize = deserializer.ReadType({{TypeInfoLocalName}});
                while (true)
                {
                    var ({{IndexLocalName}}, {{errorNameOrDiscard}}) = typeDeserialize.TryReadIndexWithName({{TypeInfoLocalName}});
                    if ({{IndexLocalName}} == Serde.ITypeDeserializer.EndOfType)
                    {
                        break;
                    }

                    switch ({{IndexLocalName}})
                    {
                        {{casesBuilder}}
                    }
                }
                typeDeserialize.End({{TypeInfoLocalName}});
                """
            );

            string? asyncReadLoop = null;
            if (emitAsync)
            {
                // When the error name isn't used, read just the index. It avoids a tuple-returning
                // ValueTask and its deconstruction temporaries on every iteration.
                var asyncTryReadIndex = options.DenyUnknownMembers
                    ? $"var ({IndexLocalName}, {errorNameOrDiscard}) = await typeDeserialize.TryReadIndexWithNameAsync({TypeInfoLocalName}).ConfigureAwait(false);"
                    : $"var {IndexLocalName} = await typeDeserialize.TryReadIndexAsync({TypeInfoLocalName}).ConfigureAwait(false);";
                asyncReadLoop = new SourceBuilder(
                    $$"""
                    {{assignedVarType}} {{AssignedVarName}} = 0;

                    var {{TypeInfoLocalName}} = global::Serde.SerdeInfoProvider.GetInfo(this);
                    var typeDeserialize = await deserializer.ReadTypeAsync({{TypeInfoLocalName}}).ConfigureAwait(false);
                    while (true)
                    {
                        {{asyncTryReadIndex}}
                        if ({{IndexLocalName}} == Serde.ITypeDeserializer.EndOfType)
                        {
                            break;
                        }

                        switch ({{IndexLocalName}})
                        {
                            {{asyncCasesBuilder}}
                        }
                    }
                    await typeDeserialize.EndAsync({{TypeInfoLocalName}}).ConfigureAwait(false);
                    """
                ).ToString();
            }
            return (
                localsBuilder.ToString(),
                readLoop.ToString(),
                asyncReadLoop,
                assignedMaskValue
            );

            void AppendFieldCase(
                int index,
                string readStatement,
                string? asyncReadStatement,
                bool alwaysRejectDuplicate
            )
            {
                var duplicateKeyCheck =
                    options.AllowDuplicateKeys && !alwaysRejectDuplicate
                        ? ""
                        : $"Serde.DeserializeException.ThrowIfDuplicate({AssignedVarName}, {index}, {TypeInfoLocalName});";
                casesBuilder.AppendLine(
                    $"""
                    case {index}:
                        {duplicateKeyCheck}
                        {readStatement}
                        {AssignedVarName} |= (({assignedVarType})1) << {index};
                        break;
                    """
                );
                asyncCasesBuilder.AppendLine(
                    $"""
                    case {index}:
                        {duplicateKeyCheck}
                        {asyncReadStatement}
                        {AssignedVarName} |= (({assignedVarType})1) << {index};
                        break;
                    """
                );
            }

            void AppendTrailingCases(SourceBuilder builder, string unknownBehavior)
            {
                builder.AppendLine(
                    $"""
                    case Serde.ITypeDeserializer.IndexNotFound:
                        {unknownBehavior}
                    """
                );
                builder.Append(
                    $"""
                    default:
                        throw new InvalidOperationException("Unexpected index: " + {IndexLocalName});
                    """
                );
            }
        }

        private const string AssignedVarName = "_r_assignedValid";

        private static string FormatMask(long mask) => "0b" + Convert.ToString(mask, 2);

        /// <summary>
        /// If the type has a parameterless constructor then we will use that and just set
        /// each member in the initializer. If there is no parameterless constructor, there
        /// must be a primary constructor. When foreignType is set, the proxy (type) is
        /// constructed instead and converted to the foreign type via explicit conversion.
        /// </summary>
        private static SourceBuilder GenerateTypeCreation(
            GeneratorExecutionContext context,
            string typeName,
            ITypeSymbol type,
            List<DataMemberSymbol> members,
            string? assignedMask,
            Func<DataMemberSymbol, string>? getLocalName = null
        )
        {
            IMethodSymbol? primaryCtor = null;
            IMethodSymbol? parameterlessCtor = null;
            if (type is INamedTypeSymbol named)
            {
                foreach (var ctor in named.InstanceConstructors)
                {
                    foreach (var syntaxRef in ctor.DeclaringSyntaxReferences)
                    {
                        var syntax = syntaxRef.GetSyntax();
                        if (syntax is TypeDeclarationSyntax)
                        {
                            primaryCtor = ctor;
                        }
                    }
                    if (ctor.Parameters.Length == 0)
                    {
                        parameterlessCtor = ctor;
                        break;
                    }
                }
            }

            if (parameterlessCtor is null && primaryCtor is null)
            {
                context.ReportDiagnostic(
                    CreateDiagnostic(DiagId.ERR_MissingPrimaryCtor, type.Locations[0])
                );
                return new SourceBuilder($"var newType = new {typeName}();");
            }

            var assignmentMembers = new List<DataMemberSymbol>(members);
            var parameters = new StringBuilder();
            if (primaryCtor is not null)
            {
                foreach (var p in primaryCtor.Parameters)
                {
                    var index = assignmentMembers.FindIndex(m => m.Name == p.Name);
                    if (index < 0)
                    {
                        context.ReportDiagnostic(
                            CreateDiagnostic(
                                DiagId.ERR_CtorParamMismatch,
                                type.Locations[0],
                                p.Name,
                                type.ToDisplayString()
                            )
                        );
                        return new SourceBuilder($"var newType = new {typeName}();");
                    }
                    if (parameters.Length != 0)
                    {
                        parameters.Append(", ");
                    }
                    parameters.Append((getLocalName ?? GetLocalName)(assignmentMembers[index]));
                    assignmentMembers.RemoveAt(index);
                }
            }

            var requiredCheck = assignedMask is null
                ? ""
                : $$"""
                    if (({{AssignedVarName}} & {{assignedMask}}) != {{assignedMask}})
                    {
                        throw Serde.DeserializeException.UnassignedMember({{AssignedVarName}}, {{assignedMask}}, _l_serdeInfo);
                    }
                    """;
            var typeCreation = new SourceBuilder(
                $$"""
                {{requiredCheck}}
                var newType = new {{typeName}}({{parameters}}) {

                """
            );
            typeCreation.Indent();
            foreach (var m in assignmentMembers)
            {
                if (m.SkipDeserialize)
                {
                    continue;
                }
                typeCreation.AppendLine($"{m.Name} = {(getLocalName ?? GetLocalName)(m)},");
            }
            typeCreation.Dedent();
            typeCreation.AppendLine("};");

            return typeCreation;
        }

        private static string GetLocalName(DataMemberSymbol m) => "_l_" + m.Name.ToLower();
    }
}
