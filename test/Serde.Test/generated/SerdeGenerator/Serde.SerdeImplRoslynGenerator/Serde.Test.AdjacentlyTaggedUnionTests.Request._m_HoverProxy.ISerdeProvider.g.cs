
namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_HoverProxy : Serde.ISerdeProvider<Serde.Test.AdjacentlyTaggedUnionTests.Request._m_HoverProxy, Serde.Test.AdjacentlyTaggedUnionTests.Request._m_HoverProxy._SerdeObj, Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover>
        {
            static Serde.Test.AdjacentlyTaggedUnionTests.Request._m_HoverProxy._SerdeObj global::Serde.ISerdeProvider<Serde.Test.AdjacentlyTaggedUnionTests.Request._m_HoverProxy, Serde.Test.AdjacentlyTaggedUnionTests.Request._m_HoverProxy._SerdeObj, Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover>.Instance { get; }
                = new Serde.Test.AdjacentlyTaggedUnionTests.Request._m_HoverProxy._SerdeObj();
        }
    }
}
