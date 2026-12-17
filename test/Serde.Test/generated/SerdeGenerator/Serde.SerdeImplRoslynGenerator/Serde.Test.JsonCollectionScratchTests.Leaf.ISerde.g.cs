
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class JsonCollectionScratchTests
{
    partial record Leaf
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.JsonCollectionScratchTests.Leaf>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.JsonCollectionScratchTests.Leaf.s_serdeInfo;

            void global::Serde.ISerialize<Serde.Test.JsonCollectionScratchTests.Leaf>.Serialize(Serde.Test.JsonCollectionScratchTests.Leaf value, global::Serde.ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_type = serializer.WriteType(_l_info, 1);
                _l_type.WriteString(_l_info, 0, value.Name);
                _l_type.End(_l_info);
            }
            Serde.Test.JsonCollectionScratchTests.Leaf Serde.IDeserialize<Serde.Test.JsonCollectionScratchTests.Leaf>.Deserialize(IDeserializer deserializer)
            {
                string _l_name = default!;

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
                            _l_name = typeDeserialize.ReadString(_l_serdeInfo, _l_index_);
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
                var newType = new Serde.Test.JsonCollectionScratchTests.Leaf(_l_name) {
                };

                return newType;
            }
        }
    }
}
