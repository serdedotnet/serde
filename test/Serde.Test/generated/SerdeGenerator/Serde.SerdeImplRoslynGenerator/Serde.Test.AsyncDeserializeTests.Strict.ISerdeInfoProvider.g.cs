
#nullable enable

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Strict
    {
        private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
            "Strict",
            typeof(Serde.Test.AsyncDeserializeTests.Strict).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("a", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>())
            }
        );
    }
}
