//HintName: Base.ISerdeInfoProvider.g.cs

#nullable enable
partial record Base
{
    private static readonly global::Serde.IAdjacentUnionSerdeInfo s_adjacentUnion = Serde.SerdeInfo.MakeAdjacentUnion(
        "Base",
        typeof(Base).GetCustomAttributesData(),
        System.Collections.Immutable.ImmutableArray.Create<global::Serde.ISerdeInfo>(
            Serde.SerdeInfo.MakeCustom(
                "A",
                typeof(Base.A).GetCustomAttributesData(),
                new global::Serde.SerdeInfo.FieldInfo[] {
                    new("x", global::Serde.SerdeInfoProvider.GetDeserializeInfo<int, global::Serde.I32Proxy>())
                }
            ),
            Serde.SerdeInfo.MakeCustom(
                "B",
                typeof(Base.B).GetCustomAttributesData(),
                new global::Serde.SerdeInfo.FieldInfo[] {
                }
            )
        ),
        "t"
    );
    private static global::Serde.ISerdeInfo s_serdeInfo { get; } = Serde.SerdeInfo.MakeCustom(
        "Base",
        typeof(Base).GetCustomAttributesData(),
        new global::Serde.SerdeInfo.FieldInfo[] {
            new("id", global::Serde.SerdeInfoProvider.GetDeserializeInfo<int, global::Serde.I32Proxy>()),
            new("t", global::Serde.StringProxy.SerdeInfo),
            new("c", s_adjacentUnion) { IsOptional = true }
        }
    );
}
