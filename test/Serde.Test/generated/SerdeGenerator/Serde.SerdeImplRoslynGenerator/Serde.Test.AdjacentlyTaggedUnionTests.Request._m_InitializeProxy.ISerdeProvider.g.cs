
namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_InitializeProxy : Serde.ISerdeProvider<Serde.Test.AdjacentlyTaggedUnionTests.Request._m_InitializeProxy, Serde.Test.AdjacentlyTaggedUnionTests.Request._m_InitializeProxy._SerdeObj, Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize>
        {
            static Serde.Test.AdjacentlyTaggedUnionTests.Request._m_InitializeProxy._SerdeObj global::Serde.ISerdeProvider<Serde.Test.AdjacentlyTaggedUnionTests.Request._m_InitializeProxy, Serde.Test.AdjacentlyTaggedUnionTests.Request._m_InitializeProxy._SerdeObj, Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize>.Instance { get; }
                = new Serde.Test.AdjacentlyTaggedUnionTests.Request._m_InitializeProxy._SerdeObj();
        }
    }
}
