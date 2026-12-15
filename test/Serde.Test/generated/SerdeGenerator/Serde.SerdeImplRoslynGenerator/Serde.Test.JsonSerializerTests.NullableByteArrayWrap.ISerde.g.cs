
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class JsonSerializerTests
{
    partial record NullableByteArrayWrap
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.JsonSerializerTests.NullableByteArrayWrap>, global::Serde.IAsyncDeserialize<Serde.Test.JsonSerializerTests.NullableByteArrayWrap>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.JsonSerializerTests.NullableByteArrayWrap.s_serdeInfo;

            void global::Serde.ISerialize<Serde.Test.JsonSerializerTests.NullableByteArrayWrap>.Serialize(Serde.Test.JsonSerializerTests.NullableByteArrayWrap value, global::Serde.ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_fieldCount = 1;
                if (value.Bytes is null) _l_fieldCount--;
                var _l_type = serializer.WriteType(_l_info, _l_fieldCount);
                _l_type.WriteValueIfNotNull<byte[], Serde.NullableRefProxy.Ser<byte[], global::Serde.ByteArrayProxy>>(_l_info, 0, value.Bytes);
                _l_type.End(_l_info);
            }
            Serde.Test.JsonSerializerTests.NullableByteArrayWrap Serde.IDeserialize<Serde.Test.JsonSerializerTests.NullableByteArrayWrap>.Deserialize(IDeserializer deserializer)
            {
                byte[]? _l_bytes = default!;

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
                            _l_bytes = typeDeserialize.ReadValue<byte[]?, Serde.NullableRefProxy.De<byte[], global::Serde.ByteArrayProxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case Serde.ITypeDeserializer.IndexNotFound:
                            typeDeserialize.SkipValue(_l_serdeInfo, _l_index_);
                            break;
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                typeDeserialize.End(_l_serdeInfo);
                if ((_r_assignedValid & 0b0) != 0b0)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b0, _l_serdeInfo);
                }
                var newType = new Serde.Test.JsonSerializerTests.NullableByteArrayWrap() {
                    Bytes = _l_bytes,
                };

                return newType;
            }
            [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            async global::System.Threading.Tasks.ValueTask<Serde.Test.JsonSerializerTests.NullableByteArrayWrap> global::Serde.IAsyncDeserialize<Serde.Test.JsonSerializerTests.NullableByteArrayWrap>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
            {
                byte[]? _l_bytes = default!;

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
                            _l_bytes = await typeDeserialize.ReadValueAsync<byte[]?, Serde.NullableRefProxy.De<byte[], global::Serde.ByteArrayProxy>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case Serde.ITypeDeserializer.IndexNotFound:
                            await typeDeserialize.SkipValueAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            break;
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                await typeDeserialize.EndAsync(_l_serdeInfo).ConfigureAwait(false);
                if ((_r_assignedValid & 0b0) != 0b0)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b0, _l_serdeInfo);
                }
                var newType = new Serde.Test.JsonSerializerTests.NullableByteArrayWrap() {
                    Bytes = _l_bytes,
                };

                return newType;
            }

        }
    }
}
