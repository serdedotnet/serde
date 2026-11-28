//HintName: Some.Nested.Namespace.Base.ISerde.g.cs

#nullable enable

using System;
using Serde;

namespace Some.Nested.Namespace;

partial record Base
{
    sealed partial class _SerdeObj : global::Serde.ISerde<Some.Nested.Namespace.Base>
    {
        global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Some.Nested.Namespace.Base.s_serdeInfo;

        void ISerialize<Some.Nested.Namespace.Base>.Serialize(Some.Nested.Namespace.Base value, ISerializer serializer)
        {
            var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
            var _l_fieldCount = 4;
            if (value.Id is null) _l_fieldCount--;
            if (value is Some.Nested.Namespace.Base.B) _l_fieldCount--;

            var _l_type = serializer.WriteType(_l_info, _l_fieldCount);
            _l_type.WriteString(_l_info, 0, value.Jsonrpc);
            _l_type.WriteValueIfNotNull<int, Serde.NullableProxy.Ser<int, global::Serde.I32Proxy>>(_l_info, 1, value.Id);

            switch (value)
            {
                case Some.Nested.Namespace.Base.A c:
                    _l_type.WriteString(_l_info, 2, "A");
                    _l_type.WriteValue<Some.Nested.Namespace.Base.A, _m_AProxy>(_l_info, 3, c);
                    break;
                case Some.Nested.Namespace.Base.B:
                    _l_type.WriteString(_l_info, 2, "B");
                    break;

            }
            _l_type.End(_l_info);
        }
        Some.Nested.Namespace.Base IDeserialize<Some.Nested.Namespace.Base>.Deserialize(IDeserializer deserializer)
        {
            string _l_jsonrpc = "2.0";
            int? _l_id = default!;

            byte _r_assignedValid = 0;
            int _l_case = -1;
            Some.Nested.Namespace.Base? _l_content = null;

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
                        _l_jsonrpc = typeDeserialize.ReadString(_l_serdeInfo, _l_index_);
                        _r_assignedValid |= ((byte)1) << 0;
                        break;
                    case 1:
                        Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                        _l_id = typeDeserialize.ReadValue<int?, Serde.NullableProxy.De<int, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_);
                        _r_assignedValid |= ((byte)1) << 1;
                        break;
                    case 2:
                        Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 2, _l_serdeInfo);
                        _l_case = typeDeserialize.ReadString(_l_serdeInfo, _l_index_) switch
                        {
                            "A" => 0,
                            "B" => 1,

                            var _l_tag => throw Serde.DeserializeException.UnknownMember(_l_tag, _l_serdeInfo),
                        };
                        _r_assignedValid |= ((byte)1) << 2;
                        break;
                    case 3:
                        Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 3, _l_serdeInfo);
                        _l_content = _l_case switch
                        {
                            0 => typeDeserialize.ReadValue<Some.Nested.Namespace.Base.A, _m_AProxy>(_l_serdeInfo, _l_index_),
                            1 => typeDeserialize.ReadValue<Some.Nested.Namespace.Base.B, _m_BProxy>(_l_serdeInfo, _l_index_),

                            _ => throw new Serde.DeserializeException("Expected 'method' before 'params' in type 'Base'."),
                        };
                        _r_assignedValid |= ((byte)1) << 3;
                        break;
                    case Serde.ITypeDeserializer.IndexNotFound:
                        typeDeserialize.SkipValue(_l_serdeInfo, _l_index_);
                        break;
                    default:
                        throw new InvalidOperationException("Unexpected index: " + _l_index_);
                }
            }
            typeDeserialize.End(_l_serdeInfo);
            if ((_r_assignedValid & 0b100) != 0b100)
            {
                throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b100, _l_serdeInfo);
            }
            _l_content ??= _l_case switch
            {
                1 => new Some.Nested.Namespace.Base.B(),

                _ => throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b100 | 0b1000, _l_serdeInfo),
            };
            return _l_content with { Jsonrpc = _l_jsonrpc, Id = _l_id };
        }
    }
}
