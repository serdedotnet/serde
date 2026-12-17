
namespace Serde.Test;

partial class JsonMemoryInputTests
{
    partial record Sample : Serde.ISerdeProvider<Serde.Test.JsonMemoryInputTests.Sample, Serde.Test.JsonMemoryInputTests.Sample._SerdeObj, Serde.Test.JsonMemoryInputTests.Sample>
    {
        static Serde.Test.JsonMemoryInputTests.Sample._SerdeObj global::Serde.ISerdeProvider<Serde.Test.JsonMemoryInputTests.Sample, Serde.Test.JsonMemoryInputTests.Sample._SerdeObj, Serde.Test.JsonMemoryInputTests.Sample>.Instance { get; }
            = new Serde.Test.JsonMemoryInputTests.Sample._SerdeObj();
    }
}
