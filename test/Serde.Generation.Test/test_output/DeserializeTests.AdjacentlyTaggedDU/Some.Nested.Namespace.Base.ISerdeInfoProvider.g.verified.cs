//HintName: Some.Nested.Namespace.Base.ISerdeInfoProvider.g.cs

#nullable enable

namespace Some.Nested.Namespace;

partial record Base
{
    private static readonly global::Serde.IAdjacentUnionSerdeInfo s_adjacentUnion = Serde.SerdeInfo.MakeAdjacentUnion(
        "Base",
        typeof(Some.Nested.Namespace.Base).GetCustomAttributesData(),
        System.Collections.Immutable.ImmutableArray.Create<global::Serde.ISerdeInfo>(
            global::Serde.SerdeInfoProvider.GetSerializeInfo<Some.Nested.Namespace.Base.A, _m_AProxy>(),
            global::Serde.SerdeInfoProvider.GetSerializeInfo<Some.Nested.Namespace.Base.B, _m_BProxy>()
        ),
        "method"
    );
    private static global::Serde.ISerdeInfo s_serdeInfo { get; } = Serde.SerdeInfo.MakeCustom(
        "Base",
        typeof(Some.Nested.Namespace.Base).GetCustomAttributesData(),
        new global::Serde.SerdeInfo.FieldInfo[] {
            new("jsonrpc", global::Serde.SerdeInfoProvider.GetSerializeInfo<string, global::Serde.StringProxy>())
            {
                IsOptional = true,
            },
            new("id", global::Serde.SerdeInfoProvider.GetSerializeInfo<int?, Serde.NullableProxy.Ser<int, global::Serde.I32Proxy>>())
            {
                IsOptional = true,
            },
            new("method", global::Serde.StringProxy.SerdeInfo),
            new("params", s_adjacentUnion) { IsOptional = true }
        }
    );

    [global::Serde.GenerateSerde]
    private sealed partial class _m_AProxy {}
    [global::Serde.GenerateSerde]
    private sealed partial class _m_BProxy {}

}
