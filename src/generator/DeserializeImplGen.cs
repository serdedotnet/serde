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
        internal static SourceBuilder GenDeserialize(
            GeneratorExecutionContext context,
            ITypeSymbol receiverType,
            INamedTypeSymbol? foreignType,
            ITypeSymbol? initializerScope,
            ImmutableList<(ITypeSymbol Receiver, ITypeSymbol Containing)> inProgress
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
                        inProgress
                    )
                    : GenUnionDeserializeMethod(unionType);
            }

            // Generate members for IDeserialize.Deserialize implementation
            var members =
                receiverType.TypeKind == TypeKind.Enum
                    ? GenerateEnumDeserializeMethod(context, receiverType, typeSyntax)
                    : GenerateCustomDeserializeMethod(
                        context,
                        receiverType,
                        typeSyntax,
                        foreignType,
                        initializerScope,
                        inProgress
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
        private static SourceBuilder GenUnionDeserializeMethod(INamedTypeSymbol type)
        {
            Debug.Assert(type.IsAbstract);

            var members = SymbolUtilities.GetDUTypeMembers(type);
            var typeFqn = type.ToDisplayString();
            var membersBuilder = new StringBuilder();
            for (int i = 0; i < members.Length; i++)
            {
                var m = members[i];
                membersBuilder.AppendLine(
                    $"{i} => de.ReadValue<{m.ToDisplayString()}, {SerdeInfoGenerator.GetUnionProxyName(m)}>(_l_serdeInfo, {i}),"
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
            return src;
        }

        /// <summary>
        /// Generates the method body for deserializing an adjacently tagged union. The members of
        /// the union type are read like a custom type. The tag selects the case, and the content
        /// is read as that case, so the tag must come before the content. The union members are
        /// then copied onto the case with a <c>with</c> expression.
        /// </summary>
        private static SourceBuilder GenAdjacentlyTaggedUnionDeserializeMethod(
            GeneratorExecutionContext context,
            INamedTypeSymbol type,
            ITypeSymbol? initializerScope,
            ImmutableList<(ITypeSymbol Receiver, ITypeSymbol Containing)> inProgress
        )
        {
            var typeFqn = type.ToDisplayString();
            var members = SymbolUtilities.GetDataMembers(type, SerdeUsage.Both, context);
            var options = SymbolUtilities.GetTypeOptions(type);
            var tagIndex = members.Count;
            var contentIndex = tagIndex + 1;
            var assignedVarType = (members.Count + 2) switch
            {
                <= 8 => "byte",
                <= 16 => "ushort",
                <= 32 => "uint",
                <= 64 => "ulong",
                _ => throw new InvalidOperationException("Too many members in type"),
            };
            var duplicateKeyCheck = (int index) =>
                options.AllowDuplicateKeys
                    ? ""
                    : $"Serde.DeserializeException.ThrowIfDuplicate({AssignedVarName}, {index}, {TypeInfoLocalName});";

            var caseTypes = SymbolUtilities.GetDUTypeMembers(type);
            var tagArms = new SourceBuilder();
            var readContentArms = new SourceBuilder();
            var noContentArms = new SourceBuilder();
            for (int i = 0; i < caseTypes.Length; i++)
            {
                var t = caseTypes[i];
                var tString = t.ToDisplayString();
                tagArms.AppendLine($"\"{GetSerdeName(t)}\" => {i},");
                readContentArms.AppendLine(
                    $"{i} => typeDeserialize.ReadValue<{tString}, {SerdeInfoGenerator.GetUnionProxyName(t)}>({TypeInfoLocalName}, {IndexLocalName}),"
                );
                if (!SerdeInfoGenerator.HasContent(t, context))
                {
                    noContentArms.AppendLine($"{i} => new {tString}(),");
                }
            }

            var extraCases = new SourceBuilder(
                $$"""
                case {{tagIndex}}:
                    {{duplicateKeyCheck(tagIndex)}}
                    _l_case = typeDeserialize.ReadString({{TypeInfoLocalName}}, {{IndexLocalName}}) switch
                    {
                        {{tagArms}}
                        var _l_tag => throw Serde.DeserializeException.UnknownMember(_l_tag, {{TypeInfoLocalName}}),
                    };
                    {{AssignedVarName}} |= (({{assignedVarType}})1) << {{tagIndex}};
                    break;
                case {{contentIndex}}:
                    {{duplicateKeyCheck(contentIndex)}}
                    _l_content = _l_case switch
                    {
                        {{readContentArms}}
                        _ => throw new Serde.DeserializeException("Expected '{{options.Tag}}' before '{{options.Content}}' in type '{{GetSerdeName(
                    type
                )}}'."),
                    };
                    {{AssignedVarName}} |= (({{assignedVarType}})1) << {{contentIndex}};
                    break;

                """
            );
            var (cases, locals, memberMask) = GenMemberCasesAndLocals(
                context,
                type,
                members,
                assignedVarType,
                initializerScope,
                inProgress,
                extraCases
            );
            // The tag is always required. The content is required unless the case has no members,
            // which is checked once the case is known.
            var requiredMask = FormatMask(memberMask | (1L << tagIndex));
            var contentMask = FormatMask(1L << contentIndex);

            var withAssignments = string.Join(
                ", ",
                members.Where(m => !m.SkipDeserialize).Select(m => $"{m.Name} = {GetLocalName(m)}")
            );
            var returnExpr =
                withAssignments.Length == 0
                    ? "_l_content"
                    : $"_l_content with {{ {withAssignments} }}";

            var errorNameOrDiscard = options.DenyUnknownMembers ? IndexErrorName : "_";

            return new SourceBuilder(
                $$"""
{{typeFqn}} IDeserialize<{{typeFqn}}>.Deserialize(IDeserializer deserializer)
{
    {{locals}}
    {{assignedVarType}} {{AssignedVarName}} = 0;
    int _l_case = -1;
    {{typeFqn}}? _l_content = null;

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
            {{cases}}
        }
    }
    typeDeserialize.End({{TypeInfoLocalName}});
    if (({{AssignedVarName}} & {{requiredMask}}) != {{requiredMask}})
    {
        throw Serde.DeserializeException.UnassignedMember({{AssignedVarName}}, {{requiredMask}}, {{TypeInfoLocalName}});
    }
    _l_content ??= _l_case switch
    {
        {{noContentArms}}
        _ => throw Serde.DeserializeException.UnassignedMember({{AssignedVarName}}, {{requiredMask}} | {{contentMask}}, {{TypeInfoLocalName}}),
    };
    return {{returnExpr}};
}
"""
            );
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
            ImmutableList<(ITypeSymbol Receiver, ITypeSymbol Containing)> inProgress
        )
        {
            Debug.Assert(type.TypeKind != TypeKind.Enum);

            var members = SymbolUtilities.GetDataMembers(type, SerdeUsage.Both, context);
            var typeFqn = typeSyntax.ToString();
            var assignedVarType = members.Count switch
            {
                <= 8 => "byte",
                <= 16 => "ushort",
                <= 32 => "uint",
                <= 64 => "ulong",
                _ => throw new InvalidOperationException("Too many members in type"),
            };
            var (cases, locals, requiredMask) = GenMemberCasesAndLocals(
                context,
                type,
                members,
                assignedVarType,
                initializerScope,
                inProgress,
                extraCases: new SourceBuilder()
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

            var errorNameOrDiscard = SymbolUtilities.GetTypeOptions(type).DenyUnknownMembers
                ? IndexErrorName
                : "_";

            var interfaceString = (foreignType ?? type).ToDisplayString(SymbolUtilities.FqnFormat);
            var methodText = new SourceBuilder(
                $$"""
{{interfaceString}} Serde.IDeserialize<{{interfaceString}}>.Deserialize(IDeserializer deserializer)
{
    {{locals}}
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
            {{cases}}
        }
    }
    typeDeserialize.End({{TypeInfoLocalName}});
    {{typeCreationExpr}}
    return {{foreignTypeConversionOpt}}newType;
}
"""
            );
            return methodText;
        }

        private const string TypeInfoLocalName = "_l_serdeInfo";
        private const string IndexLocalName = "_l_index_";
        private const string IndexErrorName = "_l_errorName";

        /// <summary>
        /// Generates the locals that hold each member while deserializing, and the switch cases
        /// that read each member by field index. <paramref name="extraCases"/> is inserted before
        /// the cases for unknown members.
        /// </summary>
        private static (string Cases, string Locals, long RequiredMask) GenMemberCasesAndLocals(
            GeneratorExecutionContext context,
            ITypeSymbol type,
            List<DataMemberSymbol> members,
            string assignedVarType,
            ITypeSymbol? initializerScope,
            ImmutableList<(ITypeSymbol Receiver, ITypeSymbol Containing)> inProgress,
            SourceBuilder extraCases
        )
        {
            var classScopeProxyMap = ProxyMap.FromSymbol(type);
            var casesBuilder = new SourceBuilder();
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

                var typeOptions = SymbolUtilities.GetTypeOptions(type);
                var duplicateKeyCheck = !typeOptions.AllowDuplicateKeys
                    ? $"Serde.DeserializeException.ThrowIfDuplicate({AssignedVarName}, {fieldIndex}, {TypeInfoLocalName});"
                    : "";

                casesBuilder.AppendLine(
                    $"""
                    case {fieldIndex}:
                        {duplicateKeyCheck}
                        {localName} = typeDeserialize.{readValueCall}({TypeInfoLocalName}, {IndexLocalName});
                        {AssignedVarName} |= (({assignedVarType})1) << {fieldIndex};
                        break;
                    """
                );

                if (isRequired)
                {
                    assignedMaskValue |= 1L << fieldIndex;
                }
            }
            var unknownMemberBehavior = SymbolUtilities.GetTypeOptions(type).DenyUnknownMembers
                ? $"""
                    throw Serde.DeserializeException.UnknownMember(_l_errorName!, {TypeInfoLocalName});
                    """
                : $"""
                    typeDeserialize.SkipValue(_l_serdeInfo, {IndexLocalName});
                    break;
                    """;
            casesBuilder.Append(extraCases);
            // Skipped members fall through to the unknown member case, so they must come directly
            // before it.
            foreach (var i in skippedIndices)
            {
                casesBuilder.AppendLine(
                    $"""
                    case {i}:
                    """
                );
            }
            casesBuilder.AppendLine(
                $"""
                case Serde.ITypeDeserializer.IndexNotFound:
                    {unknownMemberBehavior}
                """
            );
            casesBuilder.Append(
                $"""
                default:
                    throw new InvalidOperationException("Unexpected index: " + {IndexLocalName});
                """
            );
            return (casesBuilder.ToString(), localsBuilder.ToString(), assignedMaskValue);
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
            string assignedMask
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
                    parameters.Append(GetLocalName(assignmentMembers[index]));
                    assignmentMembers.RemoveAt(index);
                }
            }

            var typeCreation = new SourceBuilder(
                $$"""
                if (({{AssignedVarName}} & {{assignedMask}}) != {{assignedMask}})
                {
                    throw Serde.DeserializeException.UnassignedMember({{AssignedVarName}}, {{assignedMask}}, _l_serdeInfo);
                }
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
                typeCreation.AppendLine($"{m.Name} = {GetLocalName(m)},");
            }
            typeCreation.Dedent();
            typeCreation.AppendLine("};");

            return typeCreation;
        }

        private static string GetLocalName(DataMemberSymbol m) => "_l_" + m.Name.ToLower();
    }
}
