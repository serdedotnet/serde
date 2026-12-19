
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Shape
    {
        partial class _m_CircleProxy
        {
            sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.AsyncDeserializeTests.Shape.Circle>, global::Serde.IAsyncDeserialize<Serde.Test.AsyncDeserializeTests.Shape.Circle>
            {
                global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AsyncDeserializeTests.Shape._m_CircleProxy.s_serdeInfo;

                void global::Serde.ISerialize<Serde.Test.AsyncDeserializeTests.Shape.Circle>.Serialize(Serde.Test.AsyncDeserializeTests.Shape.Circle value, global::Serde.ISerializer serializer)
                {
                    var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                    var _l_type = serializer.WriteType(_l_info, 1);
                    _l_type.WriteF64(_l_info, 0, value.Radius);
                    _l_type.End(_l_info);
                }
                Serde.Test.AsyncDeserializeTests.Shape.Circle Serde.IDeserialize<Serde.Test.AsyncDeserializeTests.Shape.Circle>.Deserialize(IDeserializer deserializer)
                {
                    double _l_radius = default!;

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
                                _l_radius = typeDeserialize.ReadF64(_l_serdeInfo, _l_index_);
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
                    if ((_r_assignedValid & 0b1) != 0b1)
                    {
                        throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b1, _l_serdeInfo);
                    }
                    var newType = new Serde.Test.AsyncDeserializeTests.Shape.Circle(_l_radius) {
                    };

                    return newType;
                }
                [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
                async global::System.Threading.Tasks.ValueTask<Serde.Test.AsyncDeserializeTests.Shape.Circle> global::Serde.IAsyncDeserialize<Serde.Test.AsyncDeserializeTests.Shape.Circle>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
                {
                    double _l_radius = default!;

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
                                _l_radius = await typeDeserialize.ReadF64Async(_l_serdeInfo, _l_index_).ConfigureAwait(false);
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
                    if ((_r_assignedValid & 0b1) != 0b1)
                    {
                        throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b1, _l_serdeInfo);
                    }
                    var newType = new Serde.Test.AsyncDeserializeTests.Shape.Circle(_l_radius) {
                    };

                    return newType;
                }

            }
        }
    }
}
