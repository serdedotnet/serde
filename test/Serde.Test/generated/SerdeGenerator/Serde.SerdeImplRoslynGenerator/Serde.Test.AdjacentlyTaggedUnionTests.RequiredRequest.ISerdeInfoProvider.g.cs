
#nullable enable

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record RequiredRequest
    {
        private static readonly global::Serde.IAdjacentUnionSerdeInfo s_adjacentUnion = Serde.SerdeInfo.MakeAdjacentUnion(
            "RequiredRequest",
            typeof(Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest).GetCustomAttributesData(),
            System.Collections.Immutable.ImmutableArray.Create<global::Serde.ISerdeInfo>(
                global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Value, _m_ValueProxy>(),
                global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Empty, _m_EmptyProxy>()
            ),
            "kind"
        );
        private static global::Serde.ISerdeInfo s_serdeInfo { get; } = Serde.SerdeInfo.MakeCustom(
            "RequiredRequest",
            typeof(Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("id", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>()),
                new("version", global::Serde.SerdeInfoProvider.GetSerializeInfo<string, global::Serde.StringProxy>())
                {
                    IsOptional = true,
                },
                new("kind", global::Serde.StringProxy.SerdeInfo),
                new("data", s_adjacentUnion) { IsOptional = true }
            }
        );

        [global::Serde.GenerateSerde]
        private sealed partial class _m_ValueProxy {}
        [global::Serde.GenerateSerde]
        private sealed partial class _m_EmptyProxy {}

    }
}
