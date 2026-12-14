
namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record WithSkipped
    {
        partial class _m_AProxy : Serde.ISerializeProvider<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped.A>
        {
            static global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped.A> global::Serde.ISerializeProvider<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped.A>.Instance { get; }
                = new Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped._m_AProxy._SerObj();
        }
    }
}
