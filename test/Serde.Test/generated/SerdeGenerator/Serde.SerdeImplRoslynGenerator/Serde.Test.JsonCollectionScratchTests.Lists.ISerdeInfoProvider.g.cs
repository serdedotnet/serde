
#nullable enable

namespace Serde.Test;

partial class JsonCollectionScratchTests
{
    partial record Lists
    {
        private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
            "Lists",
            typeof(Serde.Test.JsonCollectionScratchTests.Lists).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("array", global::Serde.SerdeInfoProvider.GetSerializeInfo<int[], Serde.ArrayProxy.Ser<int, global::Serde.I32Proxy>>()),
                new("list", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.Collections.Generic.List<string>, Serde.ListProxy.Ser<string, global::Serde.StringProxy>>()),
                new("immutable", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.Collections.Immutable.ImmutableArray<int>, Serde.ImmutableArrayProxy.Ser<int, global::Serde.I32Proxy>>())
            }
        );
    }
}
