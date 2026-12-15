
#nullable enable

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Shape
    {
        private static global::Serde.ISerdeInfo s_serdeInfo { get; } = Serde.SerdeInfo.MakeUnion(
            "Shape",
            typeof(Serde.Test.AsyncDeserializeTests.Shape).GetCustomAttributesData(),
            System.Collections.Immutable.ImmutableArray.Create<global::Serde.ISerdeInfo>(
                global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsyncDeserializeTests.Shape.Circle, _m_CircleProxy>(),
                global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsyncDeserializeTests.Shape.Square, _m_SquareProxy>()
            )
        );

        [global::Serde.GenerateSerde]
        private sealed partial class _m_CircleProxy {}
        [global::Serde.GenerateSerde]
        private sealed partial class _m_SquareProxy {}

    }
}
