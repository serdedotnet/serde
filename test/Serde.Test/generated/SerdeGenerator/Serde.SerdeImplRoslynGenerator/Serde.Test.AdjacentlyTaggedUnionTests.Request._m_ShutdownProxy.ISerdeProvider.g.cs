
namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_ShutdownProxy : Serde.ISerdeProvider<Serde.Test.AdjacentlyTaggedUnionTests.Request._m_ShutdownProxy, Serde.Test.AdjacentlyTaggedUnionTests.Request._m_ShutdownProxy._SerdeObj, Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown>
        {
            static Serde.Test.AdjacentlyTaggedUnionTests.Request._m_ShutdownProxy._SerdeObj global::Serde.ISerdeProvider<Serde.Test.AdjacentlyTaggedUnionTests.Request._m_ShutdownProxy, Serde.Test.AdjacentlyTaggedUnionTests.Request._m_ShutdownProxy._SerdeObj, Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown>.Instance { get; }
                = new Serde.Test.AdjacentlyTaggedUnionTests.Request._m_ShutdownProxy._SerdeObj();
        }
    }
}
