
namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Shape
    {
        partial class _m_CircleProxy : Serde.ISerdeProvider<Serde.Test.AsyncDeserializeTests.Shape._m_CircleProxy, Serde.Test.AsyncDeserializeTests.Shape._m_CircleProxy._SerdeObj, Serde.Test.AsyncDeserializeTests.Shape.Circle>
        {
            static Serde.Test.AsyncDeserializeTests.Shape._m_CircleProxy._SerdeObj global::Serde.ISerdeProvider<Serde.Test.AsyncDeserializeTests.Shape._m_CircleProxy, Serde.Test.AsyncDeserializeTests.Shape._m_CircleProxy._SerdeObj, Serde.Test.AsyncDeserializeTests.Shape.Circle>.Instance { get; }
                = new Serde.Test.AsyncDeserializeTests.Shape._m_CircleProxy._SerdeObj();
        }
    }
}
