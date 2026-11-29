
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_InitializeProxy
        {
            sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize>
            {
                global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AdjacentlyTaggedUnionTests.Request._m_InitializeProxy.s_serdeInfo;

                void global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize>.Serialize(Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize value, global::Serde.ISerializer serializer)
                {
                    var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                    var _l_fieldCount = 2;
                    if (value.RootUri is null) _l_fieldCount--;
                    var _l_type = serializer.WriteType(_l_info, _l_fieldCount);
                    _l_type.WriteI32(_l_info, 0, value.ProcessId);
                    _l_type.WriteStringIfNotNull(_l_info, 1, value.RootUri);
                    _l_type.End(_l_info);
                }
                Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize Serde.IDeserialize<Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize>.Deserialize(IDeserializer deserializer)
                {
                    int _l_processid = default!;
                    string? _l_rooturi = default!;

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
                                _l_processid = typeDeserialize.ReadI32(_l_serdeInfo, _l_index_);
                                _r_assignedValid |= ((byte)1) << 0;
                                break;
                            case 1:
                                Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                                _l_rooturi = typeDeserialize.ReadValue<string?, Serde.NullableRefProxy.De<string, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_);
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
                    if ((_r_assignedValid & 0b1) != 0b1)
                    {
                        throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b1, _l_serdeInfo);
                    }
                    var newType = new Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize(_l_processid, _l_rooturi) {
                    };

                    return newType;
                }
            }
        }
    }
}
