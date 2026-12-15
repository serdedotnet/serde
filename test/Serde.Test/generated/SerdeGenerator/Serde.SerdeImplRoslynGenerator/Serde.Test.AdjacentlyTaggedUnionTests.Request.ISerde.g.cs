
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.AdjacentlyTaggedUnionTests.Request>, global::Serde.IAsyncDeserialize<Serde.Test.AdjacentlyTaggedUnionTests.Request>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AdjacentlyTaggedUnionTests.Request.s_serdeInfo;

            void ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.Request>.Serialize(Serde.Test.AdjacentlyTaggedUnionTests.Request value, ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_fieldCount = 4;
                if (value.Id is null) _l_fieldCount--;
                if (value is Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown) _l_fieldCount--;
                var _l_type = serializer.WriteType(_l_info, _l_fieldCount);

                _l_type.WriteString(_l_info, 0, value.Jsonrpc);
                _l_type.WriteValueIfNotNull<int, Serde.NullableProxy.Ser<int, global::Serde.I32Proxy>>(_l_info, 1, value.Id);

                switch (value)
                {
                    case Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize c:
                        _l_type.WriteString(_l_info, 2, "initialize");
                        _l_type.WriteValue<Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize, _m_InitializeProxy>(_l_info, 3, c);
                        break;
                    case Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover c:
                        _l_type.WriteString(_l_info, 2, "textDocument/hover");
                        _l_type.WriteValue<Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover, _m_HoverProxy>(_l_info, 3, c);
                        break;
                    case Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown:
                        _l_type.WriteString(_l_info, 2, "shutdown");
                        break;

                }
                _l_type.End(_l_info);
            }
            Serde.Test.AdjacentlyTaggedUnionTests.Request IDeserialize<Serde.Test.AdjacentlyTaggedUnionTests.Request>.Deserialize(IDeserializer deserializer)
            {
                string _l_jsonrpc = "2.0";
                int? _l_id = default!;

                _m_AdjacentPayload0? _l_adjacentPayload0 = null;
                _m_AdjacentPayload1? _l_adjacentPayload1 = null;
                _m_AdjacentPayload2? _l_adjacentPayload2 = null;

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

                            _l_jsonrpc = typeDeserialize.ReadString(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 1:

                            _l_id = typeDeserialize.ReadValue<int?, Serde.NullableProxy.De<int, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 1;
                            break;
                        case 2:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 2, _l_serdeInfo);
                            _l_case = typeDeserialize.ReadString(_l_serdeInfo, _l_index_) switch
                            {
                                "initialize" => 0,
                                "textDocument/hover" => 1,
                                "shutdown" => 2,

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
                                case 2:
                                    _l_adjacentPayload2 = typeDeserialize.ReadValue<_m_AdjacentPayload2>(_l_serdeInfo, _l_index_, _m_AdjacentPayloadDeserializer2.Instance);
                                    break;

                                default:
                                    throw new Serde.DeserializeException("Expected 'method' before 'params' in type 'Request'.");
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
                if ((_r_assignedValid & 0b1000) == 0 && (_l_case == 0 || _l_case == 1))
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b100 | 0b1000, _l_serdeInfo);
                }
                switch (_l_case)
                {
                    case 0:
                    {

                        var newType = new Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize(_l_adjacentPayload0.GetValueOrDefault()._f0, _l_adjacentPayload0.GetValueOrDefault()._f1) {
                            Jsonrpc = _l_jsonrpc,
                            Id = _l_id,
                        };

                        return newType;
                    }
                    case 1:
                    {

                        var newType = new Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover(_l_adjacentPayload1.GetValueOrDefault()._f0, _l_adjacentPayload1.GetValueOrDefault()._f1) {
                            Jsonrpc = _l_jsonrpc,
                            Id = _l_id,
                        };

                        return newType;
                    }
                    case 2:
                    {

                        var newType = new Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown() {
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
                internal readonly string? _f1;

                internal _m_AdjacentPayload0(int p0, string? p1) { this._f0 = p0;
                this._f1 = p1;
                 }
            }

            private sealed class _m_AdjacentPayloadDeserializer0 : IDeserialize<_m_AdjacentPayload0>
            {
                internal static readonly _m_AdjacentPayloadDeserializer0 Instance = new();

                public ISerdeInfo SerdeInfo => s_adjacentUnion.CaseInfos[0];

                public _m_AdjacentPayload0 Deserialize(IDeserializer deserializer)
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
                    return new _m_AdjacentPayload0(_l_processid, _l_rooturi);
                }
            }

            private sealed class _m_AdjacentPayloadAsyncDeserializer0 : global::Serde.IAsyncDeserialize<_m_AdjacentPayload0>
            {
                internal static readonly _m_AdjacentPayloadAsyncDeserializer0 Instance = new();

                public ISerdeInfo SerdeInfo => s_adjacentUnion.CaseInfos[0];

                [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
                public async global::System.Threading.Tasks.ValueTask<_m_AdjacentPayload0> DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
                {
                    int _l_processid = default!;
                    string? _l_rooturi = default!;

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
                                _l_processid = await typeDeserialize.ReadI32Async(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                                _r_assignedValid |= ((byte)1) << 0;
                                break;
                            case 1:
                                Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                                _l_rooturi = await typeDeserialize.ReadValueAsync<string?, Serde.NullableRefProxy.De<string, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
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
                    if ((_r_assignedValid & 0b1) != 0b1)
                    {
                        throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b1, _l_serdeInfo);
                    }
                    return new _m_AdjacentPayload0(_l_processid, _l_rooturi);
                }
            }
            private readonly struct _m_AdjacentPayload1
            {
                internal readonly string _f0;
                internal readonly int _f1;

                internal _m_AdjacentPayload1(string p0, int p1) { this._f0 = p0;
                this._f1 = p1;
                 }
            }

            private sealed class _m_AdjacentPayloadDeserializer1 : IDeserialize<_m_AdjacentPayload1>
            {
                internal static readonly _m_AdjacentPayloadDeserializer1 Instance = new();

                public ISerdeInfo SerdeInfo => s_adjacentUnion.CaseInfos[1];

                public _m_AdjacentPayload1 Deserialize(IDeserializer deserializer)
                {
                    string _l_uri = default!;
                    int _l_line = default!;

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
                                _l_uri = typeDeserialize.ReadString(_l_serdeInfo, _l_index_);
                                _r_assignedValid |= ((byte)1) << 0;
                                break;
                            case 1:
                                Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                                _l_line = typeDeserialize.ReadI32(_l_serdeInfo, _l_index_);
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
                    return new _m_AdjacentPayload1(_l_uri, _l_line);
                }
            }

            private sealed class _m_AdjacentPayloadAsyncDeserializer1 : global::Serde.IAsyncDeserialize<_m_AdjacentPayload1>
            {
                internal static readonly _m_AdjacentPayloadAsyncDeserializer1 Instance = new();

                public ISerdeInfo SerdeInfo => s_adjacentUnion.CaseInfos[1];

                [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
                public async global::System.Threading.Tasks.ValueTask<_m_AdjacentPayload1> DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
                {
                    string _l_uri = default!;
                    int _l_line = default!;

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
                                _l_uri = await typeDeserialize.ReadStringAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                                _r_assignedValid |= ((byte)1) << 0;
                                break;
                            case 1:
                                Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                                _l_line = await typeDeserialize.ReadI32Async(_l_serdeInfo, _l_index_).ConfigureAwait(false);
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
                    return new _m_AdjacentPayload1(_l_uri, _l_line);
                }
            }
            private readonly struct _m_AdjacentPayload2
            {


            }

            private sealed class _m_AdjacentPayloadDeserializer2 : IDeserialize<_m_AdjacentPayload2>
            {
                internal static readonly _m_AdjacentPayloadDeserializer2 Instance = new();

                public ISerdeInfo SerdeInfo => s_adjacentUnion.CaseInfos[2];

                public _m_AdjacentPayload2 Deserialize(IDeserializer deserializer)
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
                    return new _m_AdjacentPayload2();
                }
            }

            private sealed class _m_AdjacentPayloadAsyncDeserializer2 : global::Serde.IAsyncDeserialize<_m_AdjacentPayload2>
            {
                internal static readonly _m_AdjacentPayloadAsyncDeserializer2 Instance = new();

                public ISerdeInfo SerdeInfo => s_adjacentUnion.CaseInfos[2];

                [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
                public async global::System.Threading.Tasks.ValueTask<_m_AdjacentPayload2> DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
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
                    return new _m_AdjacentPayload2();
                }
            }

            [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            async global::System.Threading.Tasks.ValueTask<Serde.Test.AdjacentlyTaggedUnionTests.Request> global::Serde.IAsyncDeserialize<Serde.Test.AdjacentlyTaggedUnionTests.Request>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
            {
                string _l_jsonrpc = "2.0";
                int? _l_id = default!;

                _m_AdjacentPayload0? _l_adjacentPayload0 = null;
                _m_AdjacentPayload1? _l_adjacentPayload1 = null;
                _m_AdjacentPayload2? _l_adjacentPayload2 = null;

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

                            _l_jsonrpc = await typeDeserialize.ReadStringAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 1:

                            _l_id = await typeDeserialize.ReadValueAsync<int?, Serde.NullableProxy.De<int, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((byte)1) << 1;
                            break;
                        case 2:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 2, _l_serdeInfo);
                            _l_case = (await typeDeserialize.ReadStringAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false)) switch
                            {
                                "initialize" => 0,
                                "textDocument/hover" => 1,
                                "shutdown" => 2,

                                var _l_tag => throw Serde.DeserializeException.UnknownMember(_l_tag, _l_serdeInfo),
                            };
                            _r_assignedValid |= ((byte)1) << 2;
                            break;
                        case 3:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 3, _l_serdeInfo);
                            switch (_l_case)
                            {
                                case 0:
                                    _l_adjacentPayload0 = await typeDeserialize.ReadValueAsync<_m_AdjacentPayload0>(_l_serdeInfo, _l_index_, _m_AdjacentPayloadAsyncDeserializer0.Instance).ConfigureAwait(false);
                                    break;
                                case 1:
                                    _l_adjacentPayload1 = await typeDeserialize.ReadValueAsync<_m_AdjacentPayload1>(_l_serdeInfo, _l_index_, _m_AdjacentPayloadAsyncDeserializer1.Instance).ConfigureAwait(false);
                                    break;
                                case 2:
                                    _l_adjacentPayload2 = await typeDeserialize.ReadValueAsync<_m_AdjacentPayload2>(_l_serdeInfo, _l_index_, _m_AdjacentPayloadAsyncDeserializer2.Instance).ConfigureAwait(false);
                                    break;

                                default:
                                    throw new Serde.DeserializeException("Expected 'method' before 'params' in type 'Request'.");
                            };
                            _r_assignedValid |= ((byte)1) << 3;
                            break;
                        case Serde.ITypeDeserializer.IndexNotFound:
                            await typeDeserialize.SkipValueAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            break;
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                await typeDeserialize.EndAsync(_l_serdeInfo).ConfigureAwait(false);
                if ((_r_assignedValid & 0b100) != 0b100)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b100, _l_serdeInfo);
                }
                if ((_r_assignedValid & 0b1000) == 0 && (_l_case == 0 || _l_case == 1))
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b100 | 0b1000, _l_serdeInfo);
                }
                switch (_l_case)
                {
                    case 0:
                    {

                        var newType = new Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize(_l_adjacentPayload0.GetValueOrDefault()._f0, _l_adjacentPayload0.GetValueOrDefault()._f1) {
                            Jsonrpc = _l_jsonrpc,
                            Id = _l_id,
                        };

                        return newType;
                    }
                    case 1:
                    {

                        var newType = new Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover(_l_adjacentPayload1.GetValueOrDefault()._f0, _l_adjacentPayload1.GetValueOrDefault()._f1) {
                            Jsonrpc = _l_jsonrpc,
                            Id = _l_id,
                        };

                        return newType;
                    }
                    case 2:
                    {

                        var newType = new Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown() {
                            Jsonrpc = _l_jsonrpc,
                            Id = _l_id,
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
