
#nullable enable

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record DerivedFromNonUnion
    {
        private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
            "DerivedFromNonUnion",
            typeof(Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("b", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>()),
                new("a", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>())
            }
        );
    }
}
