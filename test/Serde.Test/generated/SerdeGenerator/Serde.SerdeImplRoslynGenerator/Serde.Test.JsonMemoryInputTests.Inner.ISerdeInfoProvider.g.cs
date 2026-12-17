
#nullable enable

namespace Serde.Test;

partial class JsonMemoryInputTests
{
    partial record Inner
    {
        private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
            "Inner",
            typeof(Serde.Test.JsonMemoryInputTests.Inner).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("score", global::Serde.SerdeInfoProvider.GetSerializeInfo<double, global::Serde.F64Proxy>()),
                new("flag", global::Serde.SerdeInfoProvider.GetSerializeInfo<bool, global::Serde.BoolProxy>())
            }
        );
    }
}
