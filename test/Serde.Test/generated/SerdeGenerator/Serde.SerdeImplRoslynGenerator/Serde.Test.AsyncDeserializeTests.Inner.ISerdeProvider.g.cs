
namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Inner : Serde.ISerdeProvider<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner._SerdeObj, Serde.Test.AsyncDeserializeTests.Inner>
    {
        static Serde.Test.AsyncDeserializeTests.Inner._SerdeObj global::Serde.ISerdeProvider<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner._SerdeObj, Serde.Test.AsyncDeserializeTests.Inner>.Instance { get; }
            = new Serde.Test.AsyncDeserializeTests.Inner._SerdeObj();
    }
}
