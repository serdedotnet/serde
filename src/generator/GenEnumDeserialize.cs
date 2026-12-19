using System;
using System.Diagnostics;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Serde;

internal partial class DeserializeImplGen
{
    /// <summary>
    /// Generates the method body for deserializing an enum.
    /// Code looks like:
    /// <code>
    /// static T IDeserialize&lt;T&gt;Deserialize(IDeserializer deserializer)
    /// {
    ///    var serdeInfo = GetInfo(this);
    ///    var index = deserializer.ReadEnum(serdeInfo);
    ///    return index switch
    ///    {
    ///      {index} =&gt; {enum member},
    ///      ...
    ///      _ =&gt; throw new InvalidDeserializeValueException($"Unexpected index: {index}")
    ///    };
    /// }
    /// </code>
    /// </summary>
    private static SourceBuilder GenerateEnumDeserializeMethod(
        GeneratorExecutionContext context,
        ITypeSymbol type,
        TypeSyntax typeSyntax,
        bool emitAsync
    )
    {
        Debug.Assert(type.TypeKind == TypeKind.Enum);
        var enumType = (INamedTypeSymbol)type;
        var typeFqn = typeSyntax.ToString();

        // When `AsUnderlying = true`, read the underlying integral value directly (e.g.
        // `(Color)deserializer.ReadI32()`) instead of reading a name.
        if (Proxies.EnumSerializesAsUnderlying(enumType))
        {
            var primName = Proxies.TryGetPrimitiveName(enumType.EnumUnderlyingType!)!;
            var underlyingSrc = new SourceBuilder(
                $$"""
{{typeFqn}} IDeserialize<{{typeFqn}}>.Deserialize(IDeserializer deserializer)
{
    return ({{typeFqn}})deserializer.Read{{primName}}();
}
"""
            );
            if (emitAsync)
            {
                var underlyingType = enumType.EnumUnderlyingType!.ToDisplayString();
                underlyingSrc.AppendLine("");
                underlyingSrc.AppendLine(
                    $$"""
global::System.Threading.Tasks.ValueTask<{{typeFqn}}> global::Serde.IAsyncDeserialize<{{typeFqn}}>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
{
    var valueTask = deserializer.Read{{primName}}Async();
    return valueTask.IsCompletedSuccessfully
        ? new global::System.Threading.Tasks.ValueTask<{{typeFqn}}>(({{typeFqn}})valueTask.Result)
        : AwaitValue(valueTask);

{{AsyncMethodAttributes}}
    static async global::System.Threading.Tasks.ValueTask<{{typeFqn}}> AwaitValue(global::System.Threading.Tasks.ValueTask<{{underlyingType}}> valueTask)
        => ({{typeFqn}})await valueTask.ConfigureAwait(false);
}
"""
                );
            }
            return underlyingSrc;
        }

        var members = SymbolUtilities.GetDataMembers(type, SerdeUsage.Both, context);
        var indexCases = string.Join(
            "," + Utilities.NewLine,
            members.Select((m, i) => $"{i} => {typeSyntax}.{m.Name}")
        );
        var src = new SourceBuilder(
            $$"""
{{typeFqn}} IDeserialize<{{typeFqn}}>.Deserialize(IDeserializer deserializer)
{
    var serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
    var index = deserializer.ReadEnum(serdeInfo);
    {{typeFqn}} _l_result = index switch {
        {{string.Join("," + Utilities.NewLine, members
        .Select((m, i) => $"{i} => {typeSyntax}.{m.Name}"))}},
        _ => throw new InvalidOperationException($"Unexpected index: {index}")
    };
    return _l_result;
}
"""
        );
        if (emitAsync)
        {
            src.AppendLine("");
            src.AppendLine(
                $$"""
global::System.Threading.Tasks.ValueTask<{{typeFqn}}> global::Serde.IAsyncDeserialize<{{typeFqn}}>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
{
    var serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
    var indexTask = deserializer.ReadEnumAsync(serdeInfo);
    return indexTask.IsCompletedSuccessfully
        ? new global::System.Threading.Tasks.ValueTask<{{typeFqn}}>(FromIndex(indexTask.Result))
        : AwaitIndex(indexTask);

{{AsyncMethodAttributes}}
    static async global::System.Threading.Tasks.ValueTask<{{typeFqn}}> AwaitIndex(global::System.Threading.Tasks.ValueTask<int> indexTask)
        => FromIndex(await indexTask.ConfigureAwait(false));

    static {{typeFqn}} FromIndex(int index) => index switch {
        {{indexCases}},
        _ => throw new InvalidOperationException($"Unexpected index: {index}")
    };
}
"""
            );
        }
        return src;
    }
}
