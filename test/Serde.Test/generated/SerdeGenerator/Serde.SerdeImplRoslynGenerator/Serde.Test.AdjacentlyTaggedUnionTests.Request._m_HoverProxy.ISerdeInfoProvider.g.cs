
#nullable enable

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_HoverProxy
        {
            private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
                "textDocument/hover",
                typeof(Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover).GetCustomAttributesData(),
                new global::Serde.SerdeInfo.FieldInfo[] {
                    new("uri", global::Serde.SerdeInfoProvider.GetSerializeInfo<string, global::Serde.StringProxy>()),
                    new("line", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>())
                }
            );
        }
    }
}
