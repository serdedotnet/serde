
#nullable enable

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_InitializeProxy
        {
            private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
                "Initialize",
                typeof(Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize).GetCustomAttributesData(),
                new global::Serde.SerdeInfo.FieldInfo[] {
                    new("processId", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>()),
                    new("rootUri", global::Serde.SerdeInfoProvider.GetSerializeInfo<string?, Serde.NullableRefProxy.Ser<string, global::Serde.StringProxy>>())
                    {
                        IsOptional = true,
                    }
                }
            );
        }
    }
}
