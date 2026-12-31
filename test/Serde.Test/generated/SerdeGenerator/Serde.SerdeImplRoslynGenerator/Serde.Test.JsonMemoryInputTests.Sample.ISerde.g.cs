
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class JsonMemoryInputTests
{
    partial record Sample
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.JsonMemoryInputTests.Sample>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.JsonMemoryInputTests.Sample.s_serdeInfo;

            void global::Serde.ISerialize<Serde.Test.JsonMemoryInputTests.Sample>.Serialize(Serde.Test.JsonMemoryInputTests.Sample value, global::Serde.ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_type = serializer.WriteType(_l_info, 5);
                _l_type.WriteI32(_l_info, 0, value.Id);
                _l_type.WriteString(_l_info, 1, value.Name);
                _l_type.WriteString(_l_info, 2, value.Escaped);
                _l_type.WriteValue<System.Collections.Generic.List<int>, Serde.ListProxy.Ser<int, global::Serde.I32Proxy>>(_l_info, 3, value.Values);
                _l_type.WriteValue<Serde.Test.JsonMemoryInputTests.Inner, Serde.Test.JsonMemoryInputTests.Inner>(_l_info, 4, value.Nested);
                _l_type.End(_l_info);
            }
            Serde.Test.JsonMemoryInputTests.Sample Serde.IDeserialize<Serde.Test.JsonMemoryInputTests.Sample>.Deserialize(IDeserializer deserializer)
            {
                int _l_id = default!;
                string _l_name = default!;
                string _l_escaped = default!;
                System.Collections.Generic.List<int> _l_values = default!;
                Serde.Test.JsonMemoryInputTests.Inner _l_nested = default!;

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
                            _l_id = typeDeserialize.ReadI32(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 1:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                            _l_name = typeDeserialize.ReadString(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 1;
                            break;
                        case 2:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 2, _l_serdeInfo);
                            _l_escaped = typeDeserialize.ReadString(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 2;
                            break;
                        case 3:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 3, _l_serdeInfo);
                            _l_values = typeDeserialize.ReadValue<System.Collections.Generic.List<int>, Serde.ListProxy.De<int, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 3;
                            break;
                        case 4:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 4, _l_serdeInfo);
                            _l_nested = typeDeserialize.ReadValue<Serde.Test.JsonMemoryInputTests.Inner, Serde.Test.JsonMemoryInputTests.Inner>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 4;
                            break;
                        case Serde.ITypeDeserializer.IndexNotFound:
                            typeDeserialize.SkipValue(_l_serdeInfo, _l_index_);
                            break;
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                typeDeserialize.End(_l_serdeInfo);
                if ((_r_assignedValid & 0b11111) != 0b11111)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b11111, _l_serdeInfo);
                }
                var newType = new Serde.Test.JsonMemoryInputTests.Sample(_l_id, _l_name, _l_escaped, _l_values, _l_nested) {
                };

                return newType;
            }
        }
    }
}
