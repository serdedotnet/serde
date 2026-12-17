
#nullable enable

namespace Serde.Test;

partial class JsonMemoryInputTests
{
    partial record Sample
    {
        private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
            "Sample",
            typeof(Serde.Test.JsonMemoryInputTests.Sample).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("id", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>()),
                new("name", global::Serde.SerdeInfoProvider.GetSerializeInfo<string, global::Serde.StringProxy>()),
                new("escaped", global::Serde.SerdeInfoProvider.GetSerializeInfo<string, global::Serde.StringProxy>()),
                new("values", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.Collections.Generic.List<int>, Serde.ListProxy.Ser<int, global::Serde.I32Proxy>>()),
                new("nested", global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.JsonMemoryInputTests.Inner, Serde.Test.JsonMemoryInputTests.Inner>())
            }
        );
    }
}
