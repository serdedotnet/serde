
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record WithSkipped
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped.s_serdeInfo;

            void ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped>.Serialize(Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped value, ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_fieldCount = 4;
                if (value.Note is null) _l_fieldCount--;

                var _l_type = serializer.WriteType(_l_info, _l_fieldCount);
                _l_type.WriteI32(_l_info, 1, value.Computed);
                _l_type.WriteStringIfNotNull(_l_info, 2, value.Note);

                switch (value)
                {
                    case Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped.A c:
                        _l_type.WriteString(_l_info, 3, "A");
                        _l_type.WriteValue<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped.A, _m_AProxy>(_l_info, 4, c);
                        break;

                }
                _l_type.End(_l_info);
            }
            Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped IDeserialize<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped>.Deserialize(IDeserializer deserializer)
            {
                string? _l_incoming = default!;
                string? _l_note = default!;

                byte _r_assignedValid = 0;
                int _l_case = -1;
                Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped? _l_content = null;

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
                            _l_incoming = typeDeserialize.ReadValue<string?, Serde.NullableRefProxy.De<string, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 2:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 2, _l_serdeInfo);
                            _l_note = typeDeserialize.ReadValue<string?, Serde.NullableRefProxy.De<string, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 2;
                            break;
                        case 3:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 3, _l_serdeInfo);
                            _l_case = typeDeserialize.ReadString(_l_serdeInfo, _l_index_) switch
                            {
                                "A" => 0,

                                var _l_tag => throw Serde.DeserializeException.UnknownMember(_l_tag, _l_serdeInfo),
                            };
                            _r_assignedValid |= ((byte)1) << 3;
                            break;
                        case 4:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 4, _l_serdeInfo);
                            _l_content = _l_case switch
                            {
                                0 => typeDeserialize.ReadValue<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped.A, _m_AProxy>(_l_serdeInfo, _l_index_),

                                _ => throw new Serde.DeserializeException("Expected 't' before 'c' in type 'WithSkipped'."),
                            };
                            _r_assignedValid |= ((byte)1) << 4;
                            break;
                        case 1:
                        case Serde.ITypeDeserializer.IndexNotFound:
                            typeDeserialize.SkipValue(_l_serdeInfo, _l_index_);
                            break;
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                typeDeserialize.End(_l_serdeInfo);
                if ((_r_assignedValid & 0b1000) != 0b1000)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b1000, _l_serdeInfo);
                }
                _l_content ??= _l_case switch
                {

                    _ => throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b1000 | 0b10000, _l_serdeInfo),
                };
                return _l_content with { Incoming = _l_incoming, Note = _l_note };
            }
        }
    }
}
