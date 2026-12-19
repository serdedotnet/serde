
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record WithSkipped
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped>, global::Serde.IAsyncDeserialize<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped>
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

                _m_AdjacentPayload0? _l_adjacentPayload0 = null;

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
                            switch (_l_case)
                            {
                                case 0:
                                    _l_adjacentPayload0 = typeDeserialize.ReadValue<_m_AdjacentPayload0>(_l_serdeInfo, _l_index_, _m_AdjacentPayloadDeserializer0.Instance);
                                    break;

                                default:
                                    throw new Serde.DeserializeException("Expected 't' before 'c' in type 'WithSkipped'.");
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
                if ((_r_assignedValid & 0b10000) == 0 && (_l_case == 0))
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b1000 | 0b10000, _l_serdeInfo);
                }
                switch (_l_case)
                {
                    case 0:
                    {

                        var newType = new Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped.A(_l_adjacentPayload0.GetValueOrDefault()._f0) {
                            Incoming = _l_incoming,
                            Note = _l_note,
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

            private sealed class _m_AdjacentPayloadAsyncDeserializer0 : global::Serde.IAsyncDeserialize<_m_AdjacentPayload0>
            {
                internal static readonly _m_AdjacentPayloadAsyncDeserializer0 Instance = new();

                public ISerdeInfo SerdeInfo => s_adjacentUnion.CaseInfos[0];

                [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
                public async global::System.Threading.Tasks.ValueTask<_m_AdjacentPayload0> DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
                {
                    int _l_x = default!;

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
                                _l_x = await typeDeserialize.ReadI32Async(_l_serdeInfo, _l_index_).ConfigureAwait(false);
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
                    return new _m_AdjacentPayload0(_l_x);
                }
            }

            [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            async global::System.Threading.Tasks.ValueTask<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped> global::Serde.IAsyncDeserialize<Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
            {
                string? _l_incoming = default!;
                string? _l_note = default!;

                _m_AdjacentPayload0? _l_adjacentPayload0 = null;

                int _l_case = -1;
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
                            _l_incoming = await typeDeserialize.ReadValueAsync<string?, Serde.NullableRefProxy.De<string, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 2:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 2, _l_serdeInfo);
                            _l_note = await typeDeserialize.ReadValueAsync<string?, Serde.NullableRefProxy.De<string, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((byte)1) << 2;
                            break;
                        case 3:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 3, _l_serdeInfo);
                            _l_case = (await typeDeserialize.ReadStringAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false)) switch
                            {
                                "A" => 0,

                                var _l_tag => throw Serde.DeserializeException.UnknownMember(_l_tag, _l_serdeInfo),
                            };
                            _r_assignedValid |= ((byte)1) << 3;
                            break;
                        case 4:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 4, _l_serdeInfo);
                            switch (_l_case)
                            {
                                case 0:
                                    _l_adjacentPayload0 = await typeDeserialize.ReadValueAsync<_m_AdjacentPayload0>(_l_serdeInfo, _l_index_, _m_AdjacentPayloadAsyncDeserializer0.Instance).ConfigureAwait(false);
                                    break;

                                default:
                                    throw new Serde.DeserializeException("Expected 't' before 'c' in type 'WithSkipped'.");
                            };
                            _r_assignedValid |= ((byte)1) << 4;
                            break;
                        case 1:
                        case Serde.ITypeDeserializer.IndexNotFound:
                            await typeDeserialize.SkipValueAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            break;
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                await typeDeserialize.EndAsync(_l_serdeInfo).ConfigureAwait(false);
                if ((_r_assignedValid & 0b1000) != 0b1000)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b1000, _l_serdeInfo);
                }
                if ((_r_assignedValid & 0b10000) == 0 && (_l_case == 0))
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b1000 | 0b10000, _l_serdeInfo);
                }
                switch (_l_case)
                {
                    case 0:
                    {

                        var newType = new Serde.Test.AdjacentlyTaggedUnionTests.WithSkipped.A(_l_adjacentPayload0.GetValueOrDefault()._f0) {
                            Incoming = _l_incoming,
                            Note = _l_note,
                        };

                        return newType;
                    }

                    default:
                        throw new InvalidOperationException($"Unexpected case: {_l_case}");
                }
            }

        }
    }
}
