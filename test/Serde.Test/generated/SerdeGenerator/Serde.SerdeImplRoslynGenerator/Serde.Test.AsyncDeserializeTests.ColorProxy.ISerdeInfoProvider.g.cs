
#nullable enable

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial class ColorProxy : global::Serde.ISerdeInfoProvider
    {
        global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo { get; } = Serde.SerdeInfo.MakeEnum(
            "Color",
            typeof(Serde.Test.AsyncDeserializeTests.Color).GetCustomAttributesData(),
            global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>(),
            new (string, System.Reflection.MemberInfo?)[] {
                ("red", typeof(Serde.Test.AsyncDeserializeTests.Color).GetField("Red")),
                ("green", typeof(Serde.Test.AsyncDeserializeTests.Color).GetField("Green")),
                ("blue", typeof(Serde.Test.AsyncDeserializeTests.Color).GetField("Blue"))
            }
        );
    }
}
