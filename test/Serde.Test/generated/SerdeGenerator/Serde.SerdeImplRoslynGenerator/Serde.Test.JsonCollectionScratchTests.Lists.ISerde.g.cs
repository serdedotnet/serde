
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class JsonCollectionScratchTests
{
    partial record Lists
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.JsonCollectionScratchTests.Lists>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.JsonCollectionScratchTests.Lists.s_serdeInfo;

            void global::Serde.ISerialize<Serde.Test.JsonCollectionScratchTests.Lists>.Serialize(Serde.Test.JsonCollectionScratchTests.Lists value, global::Serde.ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_type = serializer.WriteType(_l_info, 3);
                _l_type.WriteValue<int[], Serde.ArrayProxy.Ser<int, global::Serde.I32Proxy>>(_l_info, 0, value.Array);
                _l_type.WriteValue<System.Collections.Generic.List<string>, Serde.ListProxy.Ser<string, global::Serde.StringProxy>>(_l_info, 1, value.List);
                _l_type.WriteValue<System.Collections.Immutable.ImmutableArray<int>, Serde.ImmutableArrayProxy.Ser<int, global::Serde.I32Proxy>>(_l_info, 2, value.Immutable);
                _l_type.End(_l_info);
            }
            Serde.Test.JsonCollectionScratchTests.Lists Serde.IDeserialize<Serde.Test.JsonCollectionScratchTests.Lists>.Deserialize(IDeserializer deserializer)
            {
                int[] _l_array = default!;
                System.Collections.Generic.List<string> _l_list = default!;
                System.Collections.Immutable.ImmutableArray<int> _l_immutable = default!;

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
                            _l_array = typeDeserialize.ReadValue<int[], Serde.ArrayProxy.De<int, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 1:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                            _l_list = typeDeserialize.ReadValue<System.Collections.Generic.List<string>, Serde.ListProxy.De<string, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 1;
                            break;
                        case 2:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 2, _l_serdeInfo);
                            _l_immutable = typeDeserialize.ReadValue<System.Collections.Immutable.ImmutableArray<int>, Serde.ImmutableArrayProxy.De<int, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 2;
                            break;
                        case Serde.ITypeDeserializer.IndexNotFound:
                            typeDeserialize.SkipValue(_l_serdeInfo, _l_index_);
                            break;
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                typeDeserialize.End(_l_serdeInfo);
                if ((_r_assignedValid & 0b111) != 0b111)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b111, _l_serdeInfo);
                }
                var newType = new Serde.Test.JsonCollectionScratchTests.Lists(_l_array, _l_list, _l_immutable) {
                };

                return newType;
            }
        }
    }
}
