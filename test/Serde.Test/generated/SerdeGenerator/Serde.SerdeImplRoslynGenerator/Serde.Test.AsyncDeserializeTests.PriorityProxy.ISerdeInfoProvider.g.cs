
#nullable enable

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial class PriorityProxy : global::Serde.ISerdeInfoProvider
    {
        global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo { get; } = Serde.SerdeInfo.MakeEnum(
            "Priority",
            typeof(Serde.Test.AsyncDeserializeTests.Priority).GetCustomAttributesData(),
            global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>(),
            new (string, System.Reflection.MemberInfo?)[] {
                ("low", typeof(Serde.Test.AsyncDeserializeTests.Priority).GetField("Low")),
                ("high", typeof(Serde.Test.AsyncDeserializeTests.Priority).GetField("High"))
            }
        );
    }
}
