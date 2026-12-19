
#nullable enable

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Shape
    {
        partial class _m_SquareProxy
        {
            private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
                "Square",
                typeof(Serde.Test.AsyncDeserializeTests.Shape.Square).GetCustomAttributesData(),
                new global::Serde.SerdeInfo.FieldInfo[] {
                    new("side", global::Serde.SerdeInfoProvider.GetSerializeInfo<double, global::Serde.F64Proxy>())
                }
            );
        }
    }
}
