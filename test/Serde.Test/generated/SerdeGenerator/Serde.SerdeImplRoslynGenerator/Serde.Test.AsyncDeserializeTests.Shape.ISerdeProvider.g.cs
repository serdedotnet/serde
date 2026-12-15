
namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Shape : Serde.ISerdeProvider<Serde.Test.AsyncDeserializeTests.Shape, Serde.Test.AsyncDeserializeTests.Shape._SerdeObj, Serde.Test.AsyncDeserializeTests.Shape>
    {
        static Serde.Test.AsyncDeserializeTests.Shape._SerdeObj global::Serde.ISerdeProvider<Serde.Test.AsyncDeserializeTests.Shape, Serde.Test.AsyncDeserializeTests.Shape._SerdeObj, Serde.Test.AsyncDeserializeTests.Shape>.Instance { get; }
            = new Serde.Test.AsyncDeserializeTests.Shape._SerdeObj();
    }
}
