
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class SerdeInfoTests
{
    partial record UnionBase
    {
        partial class _m_BProxy
        {
            sealed partial class _DeObj : Serde.IDeserialize<Serde.Test.SerdeInfoTests.UnionBase.B>, global::Serde.IAsyncDeserialize<Serde.Test.SerdeInfoTests.UnionBase.B>
            {
                global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.SerdeInfoTests.UnionBase._m_BProxy.s_serdeInfo;

                Serde.Test.SerdeInfoTests.UnionBase.B Serde.IDeserialize<Serde.Test.SerdeInfoTests.UnionBase.B>.Deserialize(IDeserializer deserializer)
                {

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
                    var newType = new Serde.Test.SerdeInfoTests.UnionBase.B() {
                    };

                    return newType;
                }
                [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
                async global::System.Threading.Tasks.ValueTask<Serde.Test.SerdeInfoTests.UnionBase.B> global::Serde.IAsyncDeserialize<Serde.Test.SerdeInfoTests.UnionBase.B>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
                {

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
                    var newType = new Serde.Test.SerdeInfoTests.UnionBase.B() {
                    };

                    return newType;
                }

            }
        }
    }
}
