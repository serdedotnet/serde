
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class JsonDeserializeTests
{
    partial class NullableFields
    {
        sealed partial class _DeObj : Serde.IDeserialize<Serde.Test.JsonDeserializeTests.NullableFields>, global::Serde.IAsyncDeserialize<Serde.Test.JsonDeserializeTests.NullableFields>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.JsonDeserializeTests.NullableFields.s_serdeInfo;

            Serde.Test.JsonDeserializeTests.NullableFields Serde.IDeserialize<Serde.Test.JsonDeserializeTests.NullableFields>.Deserialize(IDeserializer deserializer)
            {
                string? _l_s = null;
                System.Collections.Generic.Dictionary<string, string?> _l_dict = default!;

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
                            _l_s = typeDeserialize.ReadValue<string?, Serde.NullableRefProxy.De<string, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 1:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                            _l_dict = typeDeserialize.ReadValue<System.Collections.Generic.Dictionary<string, string?>, Serde.DictProxy.De<string, string?, global::Serde.StringProxy, Serde.NullableRefProxy.De<string, global::Serde.StringProxy>>>(_l_serdeInfo, _l_index_);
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
                if ((_r_assignedValid & 0b10) != 0b10)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b10, _l_serdeInfo);
                }
                var newType = new Serde.Test.JsonDeserializeTests.NullableFields() {
                    S = _l_s,
                    Dict = _l_dict,
                };

                return newType;
            }
            [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            async global::System.Threading.Tasks.ValueTask<Serde.Test.JsonDeserializeTests.NullableFields> global::Serde.IAsyncDeserialize<Serde.Test.JsonDeserializeTests.NullableFields>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
            {
                string? _l_s = null;
                System.Collections.Generic.Dictionary<string, string?> _l_dict = default!;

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
                            _l_s = await typeDeserialize.ReadValueAsync<string?, Serde.NullableRefProxy.De<string, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 1:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                            _l_dict = await typeDeserialize.ReadValueAsync<System.Collections.Generic.Dictionary<string, string?>, Serde.DictProxy.De<string, string?, global::Serde.StringProxy, Serde.NullableRefProxy.De<string, global::Serde.StringProxy>>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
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
                if ((_r_assignedValid & 0b10) != 0b10)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b10, _l_serdeInfo);
                }
                var newType = new Serde.Test.JsonDeserializeTests.NullableFields() {
                    S = _l_s,
                    Dict = _l_dict,
                };

                return newType;
            }

        }
    }
}
