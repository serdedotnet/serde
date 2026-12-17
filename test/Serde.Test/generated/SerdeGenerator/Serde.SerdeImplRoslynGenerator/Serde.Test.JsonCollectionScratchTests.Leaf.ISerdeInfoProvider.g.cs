
#nullable enable

namespace Serde.Test;

partial class JsonCollectionScratchTests
{
    partial record Leaf
    {
        private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
            "Leaf",
            typeof(Serde.Test.JsonCollectionScratchTests.Leaf).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("name", global::Serde.SerdeInfoProvider.GetSerializeInfo<string, global::Serde.StringProxy>())
            }
        );
    }
}
