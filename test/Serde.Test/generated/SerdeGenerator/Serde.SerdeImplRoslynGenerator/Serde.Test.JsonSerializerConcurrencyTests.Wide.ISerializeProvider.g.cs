
namespace Serde.Test;

partial class JsonSerializerConcurrencyTests
{
    partial record Wide : Serde.ISerializeProvider<Serde.Test.JsonSerializerConcurrencyTests.Wide>
    {
        static global::Serde.ISerialize<Serde.Test.JsonSerializerConcurrencyTests.Wide> global::Serde.ISerializeProvider<Serde.Test.JsonSerializerConcurrencyTests.Wide>.Instance { get; }
            = new Serde.Test.JsonSerializerConcurrencyTests.Wide._SerObj();
    }
}
