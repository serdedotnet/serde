
namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_ShutdownProxy : Serde.ISerializeProvider<Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown>
        {
            static global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown> global::Serde.ISerializeProvider<Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown>.Instance { get; }
                = new Serde.Test.AdjacentlyTaggedUnionTests.Request._m_ShutdownProxy._SerObj();
        }
    }
}
