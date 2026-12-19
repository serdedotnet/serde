
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class NullableValueTypeTests
{
    partial record Outer
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.NullableValueTypeTests.Outer>, global::Serde.IAsyncDeserialize<Serde.Test.NullableValueTypeTests.Outer>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.NullableValueTypeTests.Outer.s_serdeInfo;

            void global::Serde.ISerialize<Serde.Test.NullableValueTypeTests.Outer>.Serialize(Serde.Test.NullableValueTypeTests.Outer value, global::Serde.ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_type = serializer.WriteType(_l_info, 2);
                _l_type.WriteValue<Serde.Test.NullableValueTypeTests.OmitByDefault, Serde.Test.NullableValueTypeTests.OmitByDefault>(_l_info, 0, value.Inner);
                _l_type.WriteI32(_l_info, 1, value.Trailing);
                _l_type.End(_l_info);
            }
            Serde.Test.NullableValueTypeTests.Outer Serde.IDeserialize<Serde.Test.NullableValueTypeTests.Outer>.Deserialize(IDeserializer deserializer)
            {
                Serde.Test.NullableValueTypeTests.OmitByDefault _l_inner = default!;
                int _l_trailing = default!;

                byte _r_assignedValid = 0;

                var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
                var typeDeserialize = deserializer.ReadType(_l_serdeInfo);
                while (true)
                {
                    var (_l_index_, _) = typeDeserialize.TryReadIndexWithName(_l_serdeInfo);
                    if (_l_index_ == Serde.ITypeDeserializer.EndOfType)
                    {
                        break;
                    }

                    switch (_l_index_)
                    {
                        case 0:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 0, _l_serdeInfo);
                            _l_inner = typeDeserialize.ReadValue<Serde.Test.NullableValueTypeTests.OmitByDefault, Serde.Test.NullableValueTypeTests.OmitByDefault>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 1:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                            _l_trailing = typeDeserialize.ReadI32(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 1;
                            break;
                        case Serde.ITypeDeserializer.IndexNotFound:
                            typeDeserialize.SkipValue(_l_serdeInfo, _l_index_);
                            break;
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                typeDeserialize.End(_l_serdeInfo);
                if ((_r_assignedValid & 0b11) != 0b11)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b11, _l_serdeInfo);
                }
                var newType = new Serde.Test.NullableValueTypeTests.Outer() {
                    Inner = _l_inner,
                    Trailing = _l_trailing,
                };

                return newType;
            }
            [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            async global::System.Threading.Tasks.ValueTask<Serde.Test.NullableValueTypeTests.Outer> global::Serde.IAsyncDeserialize<Serde.Test.NullableValueTypeTests.Outer>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
            {
                Serde.Test.NullableValueTypeTests.OmitByDefault _l_inner = default!;
                int _l_trailing = default!;

                byte _r_assignedValid = 0;

                var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
                var typeDeserialize = await deserializer.ReadTypeAsync(_l_serdeInfo).ConfigureAwait(false);
                while (true)
                {
                    var _l_index_ = await typeDeserialize.TryReadIndexAsync(_l_serdeInfo).ConfigureAwait(false);
                    if (_l_index_ == Serde.ITypeDeserializer.EndOfType)
                    {
                        break;
                    }

                    switch (_l_index_)
                    {
                        case 0:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 0, _l_serdeInfo);
                            _l_inner = await typeDeserialize.ReadValueAsync<Serde.Test.NullableValueTypeTests.OmitByDefault, Serde.Test.NullableValueTypeTests.OmitByDefault>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 1:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                            _l_trailing = await typeDeserialize.ReadI32Async(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((byte)1) << 1;
                            break;
                        case Serde.ITypeDeserializer.IndexNotFound:
                            await typeDeserialize.SkipValueAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            break;
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                await typeDeserialize.EndAsync(_l_serdeInfo).ConfigureAwait(false);
                if ((_r_assignedValid & 0b11) != 0b11)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b11, _l_serdeInfo);
                }
                var newType = new Serde.Test.NullableValueTypeTests.Outer() {
                    Inner = _l_inner,
                    Trailing = _l_trailing,
                };

                return newType;
            }

        }
    }
}
