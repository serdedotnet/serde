
namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_InitializeProxy : Serde.ISerializeProvider<Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize>
        {
            static global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize> global::Serde.ISerializeProvider<Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize>.Instance { get; }
                = new Serde.Test.AdjacentlyTaggedUnionTests.Request._m_InitializeProxy._SerObj();
        }
    }
}
