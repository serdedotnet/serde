
namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial struct InnerStruct : Serde.ISerdeProvider<Serde.Test.AsyncDeserializeTests.InnerStruct, Serde.Test.AsyncDeserializeTests.InnerStruct._SerdeObj, Serde.Test.AsyncDeserializeTests.InnerStruct>
    {
        static Serde.Test.AsyncDeserializeTests.InnerStruct._SerdeObj global::Serde.ISerdeProvider<Serde.Test.AsyncDeserializeTests.InnerStruct, Serde.Test.AsyncDeserializeTests.InnerStruct._SerdeObj, Serde.Test.AsyncDeserializeTests.InnerStruct>.Instance { get; }
            = new Serde.Test.AsyncDeserializeTests.InnerStruct._SerdeObj();
    }
}
