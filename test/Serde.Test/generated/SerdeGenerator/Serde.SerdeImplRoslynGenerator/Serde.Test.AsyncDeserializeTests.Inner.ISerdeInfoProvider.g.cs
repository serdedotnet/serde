
#nullable enable

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Inner
    {
        private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
            "Inner",
            typeof(Serde.Test.AsyncDeserializeTests.Inner).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("a", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>()),
                new("b", global::Serde.SerdeInfoProvider.GetSerializeInfo<string, global::Serde.StringProxy>())
            }
        );
    }
}
