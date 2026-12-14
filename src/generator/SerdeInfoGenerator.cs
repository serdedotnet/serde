using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Serde;

internal static class SerdeInfoGenerator
{
    /// <summary>
    /// Generate the TypeInfo for the given type declaration.
    /// Looks like:
    /// <code>
    /// partial {typeKind} {typeName}
    /// {
    ///     internal static ISerdeInfo ISerdeInfoProvider.SerdeInfo { get; } = Serde.SerdeInfo.MakeCustom(
    ///         {typeName},
    ///         typeof({typeName}).GetCustomAttributesData(),
    ///         [
    ///             new("{{fieldName}}", SerdeInfoProvider.GetInfo&lt;{wrapperName}&gt;())
    ///             {
    ///                 MemberInfo = typeof({typeName}).GetField("{fieldName}"),
    ///             },
    ///             ...
    ///         ]);
    /// }
    /// </code>
    /// </summary>
    public static void GenerateSerdeInfo(
        TypeDeclContext typeDeclContext,
        INamedTypeSymbol receiverType,
        INamedTypeSymbol? foreignType,
        GeneratorExecutionContext context,
        SerdeUsage usage,
        ITypeSymbol? initializerScope,
        ImmutableList<(ITypeSymbol Receiver, ITypeSymbol Containing)> inProgress,
        string? adjacentCaseName = null
    )
    {
        if (receiverType.IsAbstract)
        {
            GenerateUnionInfoAndSerdeImpls(
                typeDeclContext.TypeDecl,
                receiverType,
                context,
                usage,
                initializerScope,
                inProgress
            );
            return;
        }

        // For custom types we only a single SerdeUsage, either Serialize or Deserialize.
        // For Both we'll normalize to Serialize.
        if (usage == SerdeUsage.Both)
        {
            usage = SerdeUsage.Serialize;
        }

        bool isEnum = receiverType.TypeKind == TypeKind.Enum;
        string makeFuncSuffix;
        string fieldArrayType;
        if (isEnum)
        {
            makeFuncSuffix = "Enum";
            fieldArrayType = "(string, System.Reflection.MemberInfo?)[]";
        }
        else
        {
            makeFuncSuffix = "Custom";
            fieldArrayType = "global::Serde.SerdeInfo.FieldInfo[]";
        }

        var reflectionTypeString = GetReflectionTypeString(receiverType);
        var classScopeProxyMap = ProxyMap.FromSymbol(receiverType);

        var memberEntries = isEnum
            ? SymbolUtilities
                .GetDataMembers(receiverType, SerdeUsage.Both, context)
                .Select(m =>
                    $"(\"{m.GetFormattedName()}\", {GetMemberInfoExpr(m, reflectionTypeString)})"
                )
                .ToList()
            : GetFieldEntries(
                receiverType,
                usage,
                emitOrdinals: true,
                context,
                initializerScope,
                inProgress
            );

        // Type identity: the SerdeInfo Name is the conceptual type being
        // (de)serialized. For a non-empty conversion proxy that is the foreign
        // type, not the proxy (which is an implementation detail). Type-level
        // attributes and member reflection still come from the proxy, since
        // that is where serde configuration and the mirrored members live.
        var identityName = adjacentCaseName ?? (foreignType ?? receiverType).Name;
        List<string> makeArgs =
        [
            SymbolDisplay.FormatLiteral(identityName, quote: true),
            $"typeof({reflectionTypeString}).GetCustomAttributesData()",
        ];

        if (isEnum)
        {
            var proxyContext = ProxyContext.Create(classScopeProxyMap, ProxyMap.Empty);

            string underlyingInfo;
            if (
                Proxies.TryGetImplicitWrapper(
                    receiverType.EnumUnderlyingType!,
                    context,
                    usage,
                    inProgress,
                    proxyContext
                ) is
                { Proxy: { } wrap }
            )
            {
                underlyingInfo = wrap.ToString();
            }
            else
            {
                // This should never happen. Produce a bogus string
                underlyingInfo = "<underlying info not found, this is a bug>";
            }
            string name = usage == SerdeUsage.Serialize ? "Serialize" : "Deserialize";
            makeArgs.Add(
                $"global::Serde.SerdeInfoProvider.Get{name}Info<{receiverType.EnumUnderlyingType}, {underlyingInfo}>()"
            );
        }

        makeArgs.Add(FormatList($"new {fieldArrayType} {{", memberEntries, "}"));

        var openLine = isEnum
            ? $"global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo {{ get; }} = Serde.SerdeInfo.Make{makeFuncSuffix}("
            : $"private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.Make{makeFuncSuffix}(";
        var body = new SourceBuilder(FormatList(openLine, makeArgs, ");"));
        var (fileName, newType) = SerdeImplRoslynGenerator.MakePartialDecl(
            typeDeclContext,
            baseList: isEnum ? " : global::Serde.ISerdeInfoProvider" : null,
            body,
            "ISerdeInfoProvider"
        );

        context.AddSource(fileName, newType);
    }

    /// <summary>
    /// Returns a Serde.SerdeInfo.FieldInfo object initializer for each member of a custom type.
    /// </summary>
    private static List<string> GetFieldEntries(
        INamedTypeSymbol type,
        SerdeUsage usage,
        bool emitOrdinals,
        GeneratorExecutionContext context,
        ITypeSymbol? initializerScope,
        ImmutableList<(ITypeSymbol Receiver, ITypeSymbol Containing)> inProgress
    )
    {
        var reflectionTypeString = GetReflectionTypeString(type);
        var classScopeProxyMap = ProxyMap.FromSymbol(type);

        // Materialize the (member, wrapper) pairs once so the emitted field array stays aligned, and
        // so GetWrapperName's diagnostics fire only once per member.
        var emittedMembers = new List<(DataMemberSymbol Member, string Wrapper)>();
        foreach (var m in SymbolUtilities.GetDataMembers(type, SerdeUsage.Both, context))
        {
            var proxyContext = ProxyContext.Create(
                classScopeProxyMap,
                ProxyMap.FromSymbol(m.Symbol)
            );
            // A missing wrapper is an error, but it should have already been produced by the
            // serialization or deserialization generator.
            if (GetWrapperName(m, context, usage, inProgress, proxyContext) is { } wrapper)
            {
                emittedMembers.Add((m, wrapper));
            }
        }

        // When every member has an explicit ordinal, emit the ordinals (in physical/field-array
        // order). Their presence is what makes the generated ISerdeInfo report
        // HasExplicitFieldOrdinals == true, so the ordinals are emitted even when they happen to
        // equal the default 0..n sequence: that presence distinguishes "explicitly assigned" (a
        // stable identity) from "incidental physical position". The partial case (some but not all)
        // is a reported error and is skipped here to avoid emitting bogus data.
        var allExplicit =
            emitOrdinals
            && emittedMembers.Count > 0
            && emittedMembers.All(e => e.Member.Ordinal is int);

        return emittedMembers
            .Select(e =>
                GetFieldEntry(
                    e.Member,
                    e.Wrapper,
                    reflectionTypeString,
                    usage,
                    allExplicit,
                    context,
                    initializerScope
                )
            )
            .ToList();
    }

    /// <summary>
    /// Formats <paramref name="items"/> one per line, separated by commas and indented between
    /// <paramref name="open"/> and <paramref name="close"/>.
    /// </summary>
    private static string FormatList(string open, List<string> items, string close)
    {
        var sb = new SourceBuilder();
        sb.AppendLine(open);
        sb.Indent();
        for (int i = 0; i < items.Count; i++)
        {
            var trailing = i < items.Count - 1 ? "," : "";
            sb.AppendLine(items[i] + trailing);
        }
        sb.Dedent();
        sb.Append(close);
        return sb.ToString();
    }

    private static string GetReflectionTypeString(INamedTypeSymbol type)
    {
        // Used for typeof() in reflection calls, so generic types must be unbound.
        var typeString = type.ToDisplayString();
        if (typeString.IndexOf('<') is var index && index != -1)
        {
            typeString =
                typeString[..index] + "<" + new string(',', type.TypeParameters.Length - 1) + ">";
        }
        return typeString;
    }

    private static string GetMemberInfoExpr(DataMemberSymbol m, string reflectionTypeString)
    {
        var getAccessor = m.Symbol.Kind == SymbolKind.Field ? "GetField" : "GetProperty";
        // Member reflection points at the member source type (proxy when non-empty).
        return $"typeof({reflectionTypeString}).{getAccessor}(\"{m.Name}\")";
    }

    /// <summary>
    /// Returns a Serde.SerdeInfo.FieldInfo object initializer for a custom type member, as consumed
    /// by MakeCustom.
    /// </summary>
    private static string GetFieldEntry(
        DataMemberSymbol m,
        string wrapperName,
        string reflectionTypeString,
        SerdeUsage usage,
        bool emitOrdinal,
        GeneratorExecutionContext context,
        ITypeSymbol? initializerScope
    )
    {
        var memberInfoExpr = GetMemberInfoExpr(m, reflectionTypeString);
        string name = usage == SerdeUsage.Serialize ? "Serialize" : "Deserialize";
        var infoExpr =
            $"global::Serde.SerdeInfoProvider.Get{name}Info<{m.Type.ToDisplayString()}, {wrapperName}>()";

        // MemberInfo only exists to lazily supply the field's custom attributes. If the member
        // has no attributes, skip it entirely so the runtime never does the reflection lookup.
        var emitMemberInfo = !m.Attributes.IsEmpty;
        var isOptional =
            m.SkipDeserialize
            || !m.GetDeserializeInitializer(context.Compilation, initializerScope).Required;

        var sb = new StringBuilder();
        sb.Append($"new(\"{m.GetFormattedName()}\", {infoExpr})");
        if (emitMemberInfo || emitOrdinal || isOptional)
        {
            sb.Append(Utilities.NewLine).Append("{").Append(Utilities.NewLine);
            if (emitMemberInfo)
            {
                sb.Append($"    MemberInfo = {memberInfoExpr},").Append(Utilities.NewLine);
            }
            if (emitOrdinal)
            {
                sb.Append($"    Ordinal = {(int)m.Ordinal!},").Append(Utilities.NewLine);
            }
            if (isOptional)
            {
                sb.Append("    IsOptional = true,").Append(Utilities.NewLine);
            }
            sb.Append("}");
        }
        return sb.ToString();
    }

    private static void GenerateUnionInfoAndSerdeImpls(
        BaseTypeDeclarationSyntax typeDecl,
        INamedTypeSymbol receiverType,
        GeneratorExecutionContext context,
        SerdeUsage usage,
        ITypeSymbol? initializerScope,
        ImmutableList<(ITypeSymbol Receiver, ITypeSymbol Containing)> inProgress
    )
    {
        var typeMembers = SymbolUtilities.GetDUTypeMembers(receiverType);
        bool adjacent = SymbolUtilities.IsAdjacentlyTaggedUnion(receiverType);
        var originalCtx = new TypeDeclContext(typeDecl);
        var caseUsage = adjacent && usage == SerdeUsage.Both ? SerdeUsage.Serialize : usage;
        var caseInfos = new List<string>();
        var proxyDefs = new StringBuilder();
        foreach (var m in typeMembers)
        {
            var caseProgress = inProgress.Add((m, receiverType));
            var caseName = adjacent ? SerdeImplRoslynGenerator.GetSerdeName(m) : null;
            if (adjacent && caseUsage == SerdeUsage.Deserialize)
            {
                // The payload reader decodes fields without constructing the case, so there is
                // no standalone case provider to supply its metadata.
                var fields = GetFieldEntries(
                    m,
                    caseUsage,
                    emitOrdinals: true,
                    context,
                    initializerScope,
                    caseProgress
                );
                caseInfos.Add(
                    MakeCustomInfo(
                        GetReflectionTypeString(m),
                        SymbolDisplay.FormatLiteral(caseName!, quote: true),
                        fields
                    )
                );
                continue;
            }

            var proxyName = GetUnionProxyName(m);
            string typeName = originalCtx.Name;
            var typeKind = originalCtx.Kind;
            string declKeywords;
            (typeName, declKeywords) =
                typeKind == SyntaxKind.EnumDeclaration
                    ? (Proxies.GetProxyName(typeName), "class")
                    : (typeName, TypeDeclContext.TypeKindToString(typeKind));
            var nestedType = originalCtx.MakeSiblingType(
                new SourceBuilder(
                    $$"""
partial {{declKeywords}} {{typeName}}{{originalCtx.TypeParameterList}}
{
    private sealed partial class {{proxyName}} {}
}
"""
                )
            );
            var newCtx = TypeDeclContext.FromFile(nestedType.ToString(), proxyName);
            // The case's proxy is nested in the union, so it shares the union's initializer scope.
            SerdeImplRoslynGenerator.GenerateInfoAndSerdeImpls(
                caseUsage,
                context,
                newCtx,
                m,
                foreignType: null,
                initializerScope,
                caseProgress,
                caseName: caseName
            );
            var serdeObjFqn = $"{newCtx.GetFqn()}.{caseUsage.GetSerdeObjName()}";
            SerdeImplRoslynGenerator.GenerateProviderImpls(
                caseUsage,
                context,
                serdeObjFqn,
                newCtx,
                m,
                foreignType: null
            );
            string infoName = usage.HasFlag(SerdeUsage.Serialize) ? "Serialize" : "Deserialize";
            caseInfos.Add(
                $"global::Serde.SerdeInfoProvider.Get{infoName}Info<{m.ToDisplayString()}, {proxyName}>()"
            );
            string attrString = usage switch
            {
                SerdeUsage.Both => "Serde",
                SerdeUsage.Serialize => "Serialize",
                SerdeUsage.Deserialize => "Deserialize",
            };
            proxyDefs.AppendLine($"[global::Serde.Generate{attrString}]");
            proxyDefs.AppendLine($"private sealed partial class {proxyName} {{}}");
        }

        var members = string.Join("," + Utilities.NewLine, caseInfos);
        var typeNameLiteral = SymbolDisplay.FormatLiteral(
            SerdeImplRoslynGenerator.GetSerdeName(receiverType),
            quote: true
        );
        var declarations = new SourceBuilder();
        var unionInfo = adjacent
            ? GetAdjacentlyTaggedInfo()
            : new SourceBuilder(
                $$"""
Serde.SerdeInfo.MakeUnion(
    {{typeNameLiteral}},
    typeof({{receiverType.ToDisplayString()}}).GetCustomAttributesData(),
    System.Collections.Immutable.ImmutableArray.Create<global::Serde.ISerdeInfo>(
        {{members}}
    )
)
"""
            );
        var bodies = new SourceBuilder(
            $$"""{{declarations}}private static global::Serde.ISerdeInfo s_serdeInfo { get; } = {{unionInfo}};"""
        );
        if (proxyDefs.Length != 0)
        {
            bodies.Append(Utilities.NewLine + Utilities.NewLine + proxyDefs);
        }

        var typeDeclContext = new TypeDeclContext(typeDecl);
        var (fileName, newType) = SerdeImplRoslynGenerator.MakePartialDecl(
            typeDeclContext,
            baseList: null,
            bodies,
            "ISerdeInfoProvider"
        );
        context.AddSource(fileName, newType);

        return;

        // An adjacently tagged union is a custom type whose fields are the members of the union
        // type, followed by the tag (the case name) and the content (the case itself).
        SourceBuilder GetAdjacentlyTaggedInfo()
        {
            var options = SymbolUtilities.GetTypeOptions(receiverType);
            var infoUsage = usage.HasFlag(SerdeUsage.Serialize)
                ? SerdeUsage.Serialize
                : SerdeUsage.Deserialize;
            var entries = GetFieldEntries(
                receiverType,
                infoUsage,
                emitOrdinals: false,
                context,
                initializerScope,
                inProgress
            );
            var tag = SymbolDisplay.FormatLiteral(options.Tag!, quote: true);
            var content = SymbolDisplay.FormatLiteral(options.Content!, quote: true);
            declarations.AppendLine(
                $$"""
                private static readonly global::Serde.IAdjacentUnionSerdeInfo s_adjacentUnion = Serde.SerdeInfo.MakeAdjacentUnion(
                    {{typeNameLiteral}},
                    typeof({{receiverType.ToDisplayString()}}).GetCustomAttributesData(),
                    System.Collections.Immutable.ImmutableArray.Create<global::Serde.ISerdeInfo>(
                        {{members}}
                    ),
                    {{tag}}
                );
                """
            );
            entries.Add($"new({tag}, global::Serde.StringProxy.SerdeInfo)");
            var contentEntry = $"new({content}, s_adjacentUnion)";
            if (typeMembers.Any(m => !HasContent(m, context)))
            {
                contentEntry += " { IsOptional = true }";
            }
            entries.Add(contentEntry);

            return new SourceBuilder(
                MakeCustomInfo(receiverType.ToDisplayString(), typeNameLiteral, entries)
            );
        }

        static string MakeCustomInfo(
            string reflectionType,
            string nameLiteral,
            List<string> entries
        ) =>
            FormatList(
                "Serde.SerdeInfo.MakeCustom(",
                [
                    nameLiteral,
                    $"typeof({reflectionType}).GetCustomAttributesData()",
                    FormatList("new global::Serde.SerdeInfo.FieldInfo[] {", entries, "}"),
                ],
                ")"
            );
    }

    internal static string GetUnionProxyName(INamedTypeSymbol member) => $"_m_{member.Name}Proxy";

    /// <summary>
    /// Whether a case of an adjacently tagged union writes a content field. Cases without any
    /// members of their own omit it.
    /// </summary>
    internal static bool HasContent(
        INamedTypeSymbol unionCase,
        GeneratorExecutionContext context
    ) => SymbolUtilities.GetDataMembers(unionCase, SerdeUsage.Both, context).Count != 0;

    private static string? GetWrapperName(
        DataMemberSymbol m,
        GeneratorExecutionContext context,
        SerdeUsage usage,
        ImmutableList<(ITypeSymbol Receiver, ITypeSymbol Containing)> inProgress,
        ProxyContext proxyContext
    )
    {
        return Proxies.TryGetProxyString(
            m.Symbol,
            m.Type,
            context,
            usage,
            inProgress,
            proxyContext
        );
    }
}
