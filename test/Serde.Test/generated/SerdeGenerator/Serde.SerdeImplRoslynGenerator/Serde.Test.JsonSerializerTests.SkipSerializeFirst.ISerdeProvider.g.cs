
namespace Serde.Test;

partial class JsonSerializerTests
{
    partial record SkipSerializeFirst : Serde.ISerdeProvider<Serde.Test.JsonSerializerTests.SkipSerializeFirst, Serde.Test.JsonSerializerTests.SkipSerializeFirst._SerdeObj, Serde.Test.JsonSerializerTests.SkipSerializeFirst>
    {
        static Serde.Test.JsonSerializerTests.SkipSerializeFirst._SerdeObj global::Serde.ISerdeProvider<Serde.Test.JsonSerializerTests.SkipSerializeFirst, Serde.Test.JsonSerializerTests.SkipSerializeFirst._SerdeObj, Serde.Test.JsonSerializerTests.SkipSerializeFirst>.Instance { get; }
            = new Serde.Test.JsonSerializerTests.SkipSerializeFirst._SerdeObj();
    }
}
