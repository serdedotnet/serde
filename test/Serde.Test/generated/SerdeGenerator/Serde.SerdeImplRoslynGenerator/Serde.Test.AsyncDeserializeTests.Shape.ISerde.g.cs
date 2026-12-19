
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Shape
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.AsyncDeserializeTests.Shape>, global::Serde.IAsyncDeserialize<Serde.Test.AsyncDeserializeTests.Shape>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AsyncDeserializeTests.Shape.s_serdeInfo;

            void ISerialize<Serde.Test.AsyncDeserializeTests.Shape>.Serialize(Serde.Test.AsyncDeserializeTests.Shape value, ISerializer serializer)
            {
                var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_type = serializer.WriteType(_l_serdeInfo, 1);
                switch (value)
                {
                    case Serde.Test.AsyncDeserializeTests.Shape.Circle c:
                        _l_type.WriteValue<Serde.Test.AsyncDeserializeTests.Shape.Circle, _m_CircleProxy>(_l_serdeInfo, 0, c);
                        break;
                    case Serde.Test.AsyncDeserializeTests.Shape.Square c:
                        _l_type.WriteValue<Serde.Test.AsyncDeserializeTests.Shape.Square, _m_SquareProxy>(_l_serdeInfo, 1, c);
                        break;

                }
                _l_type.End(_l_serdeInfo);
            }Serde.Test.AsyncDeserializeTests.Shape IDeserialize<Serde.Test.AsyncDeserializeTests.Shape>.Deserialize(IDeserializer deserializer)
            {
                var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
                var de = deserializer.ReadType(_l_serdeInfo);
                var (index, errorName) = de.TryReadIndexWithName(_l_serdeInfo);
                if (index == ITypeDeserializer.IndexNotFound)
                {
                    throw Serde.DeserializeException.UnknownMember(errorName!, _l_serdeInfo);
                }
                Serde.Test.AsyncDeserializeTests.Shape _l_result = index switch {
                    0 => de.ReadValue<Serde.Test.AsyncDeserializeTests.Shape.Circle, _m_CircleProxy>(_l_serdeInfo, 0),
                    1 => de.ReadValue<Serde.Test.AsyncDeserializeTests.Shape.Square, _m_SquareProxy>(_l_serdeInfo, 1),

                    _ => throw new InvalidOperationException($"Unexpected index: {index}")
                };
                index = de.TryReadIndex(_l_serdeInfo);
                if (index != ITypeDeserializer.EndOfType)
                {
                    throw Serde.DeserializeException.ExpectedEndOfType(index);
                }
                de.End(_l_serdeInfo);
                return _l_result;
            }
            [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            async global::System.Threading.Tasks.ValueTask<Serde.Test.AsyncDeserializeTests.Shape> global::Serde.IAsyncDeserialize<Serde.Test.AsyncDeserializeTests.Shape>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
            {
                var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
                var de = await deserializer.ReadTypeAsync(_l_serdeInfo).ConfigureAwait(false);
                var (index, errorName) = await de.TryReadIndexWithNameAsync(_l_serdeInfo).ConfigureAwait(false);
                if (index == ITypeDeserializer.IndexNotFound)
                {
                    throw Serde.DeserializeException.UnknownMember(errorName!, _l_serdeInfo);
                }
                Serde.Test.AsyncDeserializeTests.Shape _l_result = index switch {
                    0 => await de.ReadValueAsync<Serde.Test.AsyncDeserializeTests.Shape.Circle, _m_CircleProxy>(_l_serdeInfo, 0).ConfigureAwait(false),
                    1 => await de.ReadValueAsync<Serde.Test.AsyncDeserializeTests.Shape.Square, _m_SquareProxy>(_l_serdeInfo, 1).ConfigureAwait(false),

                    _ => throw new InvalidOperationException($"Unexpected index: {index}")
                };
                index = await de.TryReadIndexAsync(_l_serdeInfo).ConfigureAwait(false);
                if (index != ITypeDeserializer.EndOfType)
                {
                    throw Serde.DeserializeException.ExpectedEndOfType(index);
                }
                await de.EndAsync(_l_serdeInfo).ConfigureAwait(false);
                return _l_result;
            }

        }
    }
}
