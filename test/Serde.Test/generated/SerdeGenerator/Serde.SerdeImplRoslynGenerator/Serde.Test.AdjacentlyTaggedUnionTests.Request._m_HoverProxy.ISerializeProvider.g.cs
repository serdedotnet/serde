
namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_HoverProxy : Serde.ISerializeProvider<Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover>
        {
            static global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover> global::Serde.ISerializeProvider<Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover>.Instance { get; }
                = new Serde.Test.AdjacentlyTaggedUnionTests.Request._m_HoverProxy._SerObj();
        }
    }
}
