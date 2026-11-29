
#nullable enable

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        private static global::Serde.ISerdeInfo s_serdeInfo { get; } = Serde.SerdeInfo.MakeCustom(
            "Request",
            typeof(Serde.Test.AdjacentlyTaggedUnionTests.Request).GetCustomAttributesData(),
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
                new("params", Serde.SerdeInfo.MakeUnion(
                    "Request",
                    typeof(Serde.Test.AdjacentlyTaggedUnionTests.Request).GetCustomAttributesData(),
                    System.Collections.Immutable.ImmutableArray.Create<global::Serde.ISerdeInfo>(
                        global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize, _m_InitializeProxy>(),
                        global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover, _m_HoverProxy>(),
                        global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown, _m_ShutdownProxy>()
                    )
                )) { IsOptional = true }
            }
        );

        [global::Serde.GenerateSerde]
        private sealed partial class _m_InitializeProxy {}
        [global::Serde.GenerateSerde]
        private sealed partial class _m_HoverProxy {}
        [global::Serde.GenerateSerde]
        private sealed partial class _m_ShutdownProxy {}

    }
}
