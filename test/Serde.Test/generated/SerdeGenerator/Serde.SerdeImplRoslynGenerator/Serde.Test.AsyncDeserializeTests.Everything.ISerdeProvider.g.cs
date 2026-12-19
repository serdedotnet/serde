
namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Everything : Serde.ISerdeProvider<Serde.Test.AsyncDeserializeTests.Everything, Serde.Test.AsyncDeserializeTests.Everything._SerdeObj, Serde.Test.AsyncDeserializeTests.Everything>
    {
        static Serde.Test.AsyncDeserializeTests.Everything._SerdeObj global::Serde.ISerdeProvider<Serde.Test.AsyncDeserializeTests.Everything, Serde.Test.AsyncDeserializeTests.Everything._SerdeObj, Serde.Test.AsyncDeserializeTests.Everything>.Instance { get; }
            = new Serde.Test.AsyncDeserializeTests.Everything._SerdeObj();
    }
}
