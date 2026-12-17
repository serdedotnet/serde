
namespace Serde.Test;

partial class JsonMemoryInputTests
{
    partial record Inner : Serde.ISerdeProvider<Serde.Test.JsonMemoryInputTests.Inner, Serde.Test.JsonMemoryInputTests.Inner._SerdeObj, Serde.Test.JsonMemoryInputTests.Inner>
    {
        static Serde.Test.JsonMemoryInputTests.Inner._SerdeObj global::Serde.ISerdeProvider<Serde.Test.JsonMemoryInputTests.Inner, Serde.Test.JsonMemoryInputTests.Inner._SerdeObj, Serde.Test.JsonMemoryInputTests.Inner>.Instance { get; }
            = new Serde.Test.JsonMemoryInputTests.Inner._SerdeObj();
    }
}
