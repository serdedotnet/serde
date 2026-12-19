
namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Shape
    {
        partial class _m_SquareProxy : Serde.ISerdeProvider<Serde.Test.AsyncDeserializeTests.Shape._m_SquareProxy, Serde.Test.AsyncDeserializeTests.Shape._m_SquareProxy._SerdeObj, Serde.Test.AsyncDeserializeTests.Shape.Square>
        {
            static Serde.Test.AsyncDeserializeTests.Shape._m_SquareProxy._SerdeObj global::Serde.ISerdeProvider<Serde.Test.AsyncDeserializeTests.Shape._m_SquareProxy, Serde.Test.AsyncDeserializeTests.Shape._m_SquareProxy._SerdeObj, Serde.Test.AsyncDeserializeTests.Shape.Square>.Instance { get; }
                = new Serde.Test.AsyncDeserializeTests.Shape._m_SquareProxy._SerdeObj();
        }
    }
}
