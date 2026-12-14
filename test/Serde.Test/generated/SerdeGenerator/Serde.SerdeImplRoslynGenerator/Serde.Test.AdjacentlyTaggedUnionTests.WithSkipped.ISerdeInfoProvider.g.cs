
#nullable enable

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record WithSkipped
    {
        private static readonly global::Serde.IAdjacentUnionSerdeInfo s_adjacentUnion = Serde.SerdeInfo.MakeAdjacentUnion(
            "WithSkipped",
            typeof(Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped).GetCustomAttributesData(),
            System.Collections.Immutable.ImmutableArray.Create<global::Serde.ISerdeInfo>(
                global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped.A, _m_AProxy>()
            ),
            "t"
        );
        private static global::Serde.ISerdeInfo s_serdeInfo { get; } = Serde.SerdeInfo.MakeCustom(
            "WithSkipped",
            typeof(Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("incoming", global::Serde.SerdeInfoProvider.GetSerializeInfo<string?, Serde.NullableRefProxy.Ser<string, global::Serde.StringProxy>>())
                {
                    MemberInfo = typeof(Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped).GetProperty("Incoming"),
                    IsOptional = true,
                },
                new("computed", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>())
                {
                    MemberInfo = typeof(Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped).GetProperty("Computed"),
                    IsOptional = true,
                },
                new("note", global::Serde.SerdeInfoProvider.GetSerializeInfo<string?, Serde.NullableRefProxy.Ser<string, global::Serde.StringProxy>>())
                {
                    IsOptional = true,
                },
                new("t", global::Serde.StringProxy.SerdeInfo),
                new("c", s_adjacentUnion)
            }
        );

        [global::Serde.GenerateSerde]
        private sealed partial class _m_AProxy {}

    }
}
