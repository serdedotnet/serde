
#nullable enable

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Shape
    {
        partial class _m_CircleProxy
        {
            private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
                "Circle",
                typeof(Serde.Test.AsyncDeserializeTests.Shape.Circle).GetCustomAttributesData(),
                new global::Serde.SerdeInfo.FieldInfo[] {
                    new("radius", global::Serde.SerdeInfoProvider.GetSerializeInfo<double, global::Serde.F64Proxy>())
                }
            );
        }
    }
}
