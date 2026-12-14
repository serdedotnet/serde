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

            _m_AdjacentPayload0? _l_adjacentPayload0 = null;
            _m_AdjacentPayload1? _l_adjacentPayload1 = null;

            int _l_case = -1;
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
                        switch (_l_case)
                        {
                            case 0:
                                _l_adjacentPayload0 = typeDeserialize.ReadValue<_m_AdjacentPayload0>(_l_serdeInfo, _l_index_, _m_AdjacentPayloadDeserializer0.Instance);
                                break;
                            case 1:
                                _l_adjacentPayload1 = typeDeserialize.ReadValue<_m_AdjacentPayload1>(_l_serdeInfo, _l_index_, _m_AdjacentPayloadDeserializer1.Instance);
                                break;

                            default:
                                throw new Serde.DeserializeException("Expected 'method' before 'params' in type 'Base'.");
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
            if ((_r_assignedValid & 0b1000) == 0 && (_l_case == 0))
            {
                throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b100 | 0b1000, _l_serdeInfo);
            }
            switch (_l_case)
            {
                case 0:
                {

                    var newType = new Some.Nested.Namespace.Base.A(_l_adjacentPayload0.GetValueOrDefault()._f0) {
                        Jsonrpc = _l_jsonrpc,
                        Id = _l_id,
                    };

                    return newType;
                }
                case 1:
                {

                    var newType = new Some.Nested.Namespace.Base.B() {
                        Jsonrpc = _l_jsonrpc,
                        Id = _l_id,
                    };

                    return newType;
                }

                default:
                    throw new InvalidOperationException($"Unexpected case: {_l_case}");
            }
        }

        private readonly struct _m_AdjacentPayload0
        {
            internal readonly int _f0;

            internal _m_AdjacentPayload0(int p0) { this._f0 = p0;
             }
        }

        private sealed class _m_AdjacentPayloadDeserializer0 : IDeserialize<_m_AdjacentPayload0>
        {
            internal static readonly _m_AdjacentPayloadDeserializer0 Instance = new();

            public ISerdeInfo SerdeInfo => s_adjacentUnion.CaseInfos[0];

            public _m_AdjacentPayload0 Deserialize(IDeserializer deserializer)
            {
                int _l_x = default!;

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
                            _l_x = typeDeserialize.ReadI32(_l_serdeInfo, _l_index_);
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
                return new _m_AdjacentPayload0(_l_x);
            }
        }
        private readonly struct _m_AdjacentPayload1
        {


        }

        private sealed class _m_AdjacentPayloadDeserializer1 : IDeserialize<_m_AdjacentPayload1>
        {
            internal static readonly _m_AdjacentPayloadDeserializer1 Instance = new();

            public ISerdeInfo SerdeInfo => s_adjacentUnion.CaseInfos[1];

            public _m_AdjacentPayload1 Deserialize(IDeserializer deserializer)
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
                return new _m_AdjacentPayload1();
            }
        }

    }
}
