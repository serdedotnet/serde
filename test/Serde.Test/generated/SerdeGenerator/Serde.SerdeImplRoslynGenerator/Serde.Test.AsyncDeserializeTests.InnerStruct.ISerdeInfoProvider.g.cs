
#nullable enable

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial struct InnerStruct
    {
        private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
            "InnerStruct",
            typeof(Serde.Test.AsyncDeserializeTests.InnerStruct).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("x", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>())
            }
        );
    }
}
