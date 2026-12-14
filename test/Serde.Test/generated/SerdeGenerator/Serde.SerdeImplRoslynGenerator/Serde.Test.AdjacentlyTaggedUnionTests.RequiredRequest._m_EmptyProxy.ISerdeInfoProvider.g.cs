
#nullable enable

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record RequiredRequest
    {
        partial class _m_EmptyProxy
        {
            private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
                "empty\"case",
                typeof(Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Empty).GetCustomAttributesData(),
                new global::Serde.SerdeInfo.FieldInfo[] {
                }
            );
        }
    }
}
