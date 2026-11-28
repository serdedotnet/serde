
namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record WithSkipped
    {
        partial class _m_AProxy : Serde.ISerdeProvider<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped._m_AProxy, Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped._m_AProxy._SerdeObj, Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped.A>
        {
            static Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped._m_AProxy._SerdeObj global::Serde.ISerdeProvider<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped._m_AProxy, Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped._m_AProxy._SerdeObj, Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped.A>.Instance { get; }
                = new Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped._m_AProxy._SerdeObj();
        }
    }
}
