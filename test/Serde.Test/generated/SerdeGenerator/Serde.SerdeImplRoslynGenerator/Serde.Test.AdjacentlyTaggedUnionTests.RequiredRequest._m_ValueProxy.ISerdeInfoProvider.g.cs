
#nullable enable

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record RequiredRequest
    {
        partial class _m_ValueProxy
        {
            private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
                "value",
                typeof(Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Value).GetCustomAttributesData(),
                new global::Serde.SerdeInfo.FieldInfo[] {
                    new("number", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>()),
                    new("label", global::Serde.SerdeInfoProvider.GetSerializeInfo<string, global::Serde.StringProxy>())
                }
            );
        }
    }
}
