
namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record RequiredRequest
    {
        partial class _m_ValueProxy : Serde.ISerializeProvider<Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Value>
        {
            static global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Value> global::Serde.ISerializeProvider<Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Value>.Instance { get; }
                = new Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest._m_ValueProxy._SerObj();
        }
    }
}
