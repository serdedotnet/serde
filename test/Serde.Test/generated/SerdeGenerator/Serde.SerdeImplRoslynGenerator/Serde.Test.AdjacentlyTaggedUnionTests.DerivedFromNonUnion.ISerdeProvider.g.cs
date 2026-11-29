
namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record DerivedFromNonUnion : Serde.ISerdeProvider<Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion, Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion._SerdeObj, Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion>
    {
        static Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion._SerdeObj global::Serde.ISerdeProvider<Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion, Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion._SerdeObj, Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion>.Instance { get; }
            = new Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion._SerdeObj();
    }
}
