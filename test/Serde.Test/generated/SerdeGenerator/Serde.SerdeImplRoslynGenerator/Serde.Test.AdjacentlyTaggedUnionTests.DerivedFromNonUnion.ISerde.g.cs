
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record DerivedFromNonUnion
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion>, global::Serde.IAsyncDeserialize<Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion.s_serdeInfo;

            void global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion>.Serialize(Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion value, global::Serde.ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_type = serializer.WriteType(_l_info, 2);
                _l_type.WriteI32(_l_info, 0, value.B);
                _l_type.WriteI32(_l_info, 1, value.A);
                _l_type.End(_l_info);
            }
            Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion Serde.IDeserialize<Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion>.Deserialize(IDeserializer deserializer)
            {
                int _l_b = default!;
                int _l_a = default!;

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
                            _l_b = typeDeserialize.ReadI32(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 1:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                            _l_a = typeDeserialize.ReadI32(_l_serdeInfo, _l_index_);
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
                var newType = new Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion() {
                    B = _l_b,
                    A = _l_a,
                };

                return newType;
            }
            [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            async global::System.Threading.Tasks.ValueTask<Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion> global::Serde.IAsyncDeserialize<Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
            {
                int _l_b = default!;
                int _l_a = default!;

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
                            _l_b = await typeDeserialize.ReadI32Async(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 1:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                            _l_a = await typeDeserialize.ReadI32Async(_l_serdeInfo, _l_index_).ConfigureAwait(false);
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
                var newType = new Serde.Test.AdjacentlyTaggedUnionTests.DerivedFromNonUnion() {
                    B = _l_b,
                    A = _l_a,
                };

                return newType;
            }

        }
    }
}
