
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Strict
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.AsyncDeserializeTests.Strict>, global::Serde.IAsyncDeserialize<Serde.Test.AsyncDeserializeTests.Strict>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AsyncDeserializeTests.Strict.s_serdeInfo;

            void global::Serde.ISerialize<Serde.Test.AsyncDeserializeTests.Strict>.Serialize(Serde.Test.AsyncDeserializeTests.Strict value, global::Serde.ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_type = serializer.WriteType(_l_info, 1);
                _l_type.WriteI32(_l_info, 0, value.A);
                _l_type.End(_l_info);
            }
            Serde.Test.AsyncDeserializeTests.Strict Serde.IDeserialize<Serde.Test.AsyncDeserializeTests.Strict>.Deserialize(IDeserializer deserializer)
            {
                int _l_a = default!;

                byte _r_assignedValid = 0;

                var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
                var typeDeserialize = deserializer.ReadType(_l_serdeInfo);
                while (true)
                {
                    var (_l_index_, _l_errorName) = typeDeserialize.TryReadIndexWithName(_l_serdeInfo);
                    if (_l_index_ == Serde.ITypeDeserializer.EndOfType)
                    {
                        break;
                    }

                    switch (_l_index_)
                    {
                        case 0:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 0, _l_serdeInfo);
                            _l_a = typeDeserialize.ReadI32(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case Serde.ITypeDeserializer.IndexNotFound:
                            throw Serde.DeserializeException.UnknownMember(_l_errorName!, _l_serdeInfo);
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                typeDeserialize.End(_l_serdeInfo);
                if ((_r_assignedValid & 0b1) != 0b1)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b1, _l_serdeInfo);
                }
                var newType = new Serde.Test.AsyncDeserializeTests.Strict(_l_a) {
                };

                return newType;
            }
            [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            async global::System.Threading.Tasks.ValueTask<Serde.Test.AsyncDeserializeTests.Strict> global::Serde.IAsyncDeserialize<Serde.Test.AsyncDeserializeTests.Strict>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
            {
                int _l_a = default!;

                byte _r_assignedValid = 0;

                var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
                var typeDeserialize = await deserializer.ReadTypeAsync(_l_serdeInfo).ConfigureAwait(false);
                while (true)
                {
                    var (_l_index_, _l_errorName) = await typeDeserialize.TryReadIndexWithNameAsync(_l_serdeInfo).ConfigureAwait(false);
                    if (_l_index_ == Serde.ITypeDeserializer.EndOfType)
                    {
                        break;
                    }

                    switch (_l_index_)
                    {
                        case 0:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 0, _l_serdeInfo);
                            _l_a = await typeDeserialize.ReadI32Async(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case Serde.ITypeDeserializer.IndexNotFound:
                            throw Serde.DeserializeException.UnknownMember(_l_errorName!, _l_serdeInfo);
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                await typeDeserialize.EndAsync(_l_serdeInfo).ConfigureAwait(false);
                if ((_r_assignedValid & 0b1) != 0b1)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b1, _l_serdeInfo);
                }
                var newType = new Serde.Test.AsyncDeserializeTests.Strict(_l_a) {
                };

                return newType;
            }

        }
    }
}
