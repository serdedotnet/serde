
namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record RequiredRequest
    {
        partial class _m_EmptyProxy : Serde.ISerializeProvider<Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Empty>
        {
            static global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Empty> global::Serde.ISerializeProvider<Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Empty>.Instance { get; }
                = new Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest._m_EmptyProxy._SerObj();
        }
    }
}
