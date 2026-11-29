
#nullable enable

namespace Serde.Test;

partial class JsonSerializerTests
{
    partial record SkipSerializeFirst
    {
        private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
            "SkipSerializeFirst",
            typeof(Serde.Test.JsonSerializerTests.SkipSerializeFirst).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("secret", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>())
                {
                    MemberInfo = typeof(Serde.Test.JsonSerializerTests.SkipSerializeFirst).GetProperty("Secret"),
                },
                new("a", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>()),
                new("b", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>())
            }
        );
    }
}
