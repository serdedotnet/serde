
#nullable enable

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_ShutdownProxy
        {
            private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
                "shutdown",
                typeof(Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown).GetCustomAttributesData(),
                new global::Serde.SerdeInfo.FieldInfo[] {
                }
            );
        }
    }
}
