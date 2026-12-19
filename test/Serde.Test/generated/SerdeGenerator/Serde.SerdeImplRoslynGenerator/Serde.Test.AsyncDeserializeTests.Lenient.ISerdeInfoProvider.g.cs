
#nullable enable

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Lenient
    {
        private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
            "Lenient",
            typeof(Serde.Test.AsyncDeserializeTests.Lenient).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("a", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>())
            }
        );
    }
}
