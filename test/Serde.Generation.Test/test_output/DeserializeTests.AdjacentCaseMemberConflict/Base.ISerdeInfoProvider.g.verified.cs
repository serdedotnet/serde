//HintName: Base.ISerdeInfoProvider.g.cs

#nullable enable
partial record Base
{
    private static readonly global::Serde.IAdjacentUnionSerdeInfo s_adjacentUnion = Serde.SerdeInfo.MakeAdjacentUnion(
        "Base",
        typeof(Base).GetCustomAttributesData(),
        System.Collections.Immutable.ImmutableArray.Create<global::Serde.ISerdeInfo>(
            global::Serde.SerdeInfoProvider.GetSerializeInfo<Base.A, _m_AProxy>()
        ),
        "t"
    );
    private static global::Serde.ISerdeInfo s_serdeInfo { get; } = Serde.SerdeInfo.MakeCustom(
        "Base",
        typeof(Base).GetCustomAttributesData(),
        new global::Serde.SerdeInfo.FieldInfo[] {
            new("shared", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>()),
            new("t", global::Serde.StringProxy.SerdeInfo),
            new("c", s_adjacentUnion)
        }
    );

    [global::Serde.GenerateSerde]
    private sealed partial class _m_AProxy {}

}
