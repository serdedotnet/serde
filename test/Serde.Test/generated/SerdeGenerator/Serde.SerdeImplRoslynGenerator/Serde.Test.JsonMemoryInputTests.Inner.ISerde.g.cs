
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class JsonMemoryInputTests
{
    partial record Inner
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.JsonMemoryInputTests.Inner>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.JsonMemoryInputTests.Inner.s_serdeInfo;

            void global::Serde.ISerialize<Serde.Test.JsonMemoryInputTests.Inner>.Serialize(Serde.Test.JsonMemoryInputTests.Inner value, global::Serde.ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_type = serializer.WriteType(_l_info, 2);
                _l_type.WriteF64(_l_info, 0, value.Score);
                _l_type.WriteBool(_l_info, 1, value.Flag);
                _l_type.End(_l_info);
            }
            Serde.Test.JsonMemoryInputTests.Inner Serde.IDeserialize<Serde.Test.JsonMemoryInputTests.Inner>.Deserialize(IDeserializer deserializer)
            {
                double _l_score = default!;
                bool _l_flag = default!;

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
                            _l_score = typeDeserialize.ReadF64(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((byte)1) << 0;
                            break;
                        case 1:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                            _l_flag = typeDeserialize.ReadBool(_l_serdeInfo, _l_index_);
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
                var newType = new Serde.Test.JsonMemoryInputTests.Inner(_l_score, _l_flag) {
                };

                return newType;
            }
        }
    }
}
