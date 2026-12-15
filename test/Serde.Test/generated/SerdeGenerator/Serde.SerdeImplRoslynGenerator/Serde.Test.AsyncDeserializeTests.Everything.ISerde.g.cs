
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Everything
    {
        sealed partial class _SerdeObj : global::Serde.ISerde<Serde.Test.AsyncDeserializeTests.Everything>, global::Serde.IAsyncDeserialize<Serde.Test.AsyncDeserializeTests.Everything>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AsyncDeserializeTests.Everything.s_serdeInfo;

            void global::Serde.ISerialize<Serde.Test.AsyncDeserializeTests.Everything>.Serialize(Serde.Test.AsyncDeserializeTests.Everything value, global::Serde.ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_fieldCount = 29;
                if (value.MaybeInt is null) _l_fieldCount--;
                if (value.MissingInt is null) _l_fieldCount--;
                if (value.MaybeInner is null) _l_fieldCount--;
                if (value.MaybeString is null) _l_fieldCount--;
                if (value.MaybeStruct is null) _l_fieldCount--;
                var _l_type = serializer.WriteType(_l_info, _l_fieldCount);
                _l_type.WriteValue<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>(_l_info, 0, value.Nested);
                _l_type.WriteValue<Serde.Test.AsyncDeserializeTests.InnerStruct, Serde.Test.AsyncDeserializeTests.InnerStruct>(_l_info, 1, value.Struct);
                _l_type.WriteValue<System.Collections.Generic.List<Serde.Test.AsyncDeserializeTests.Inner>, Serde.ListProxy.Ser<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>>(_l_info, 2, value.Items);
                _l_type.WriteValue<Serde.Test.AsyncDeserializeTests.Inner[], Serde.ArrayProxy.Ser<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>>(_l_info, 3, value.ItemArray);
                _l_type.WriteValue<System.Collections.Generic.Dictionary<string, int>, Serde.DictProxy.Ser<string, int, global::Serde.StringProxy, global::Serde.I32Proxy>>(_l_info, 4, value.Counts);
                _l_type.WriteValue<System.Collections.Generic.Dictionary<string, Serde.Test.AsyncDeserializeTests.Inner>, Serde.DictProxy.Ser<string, Serde.Test.AsyncDeserializeTests.Inner, global::Serde.StringProxy, Serde.Test.AsyncDeserializeTests.Inner>>(_l_info, 5, value.ByName);
                _l_type.WriteValue<System.Collections.Immutable.ImmutableArray<int>, Serde.ImmutableArrayProxy.Ser<int, global::Serde.I32Proxy>>(_l_info, 6, value.Imm);
                _l_type.WriteValue<int[][], Serde.ArrayProxy.Ser<int[], Serde.ArrayProxy.Ser<int, global::Serde.I32Proxy>>>(_l_info, 7, value.Jagged);
                _l_type.WriteValueIfNotNull<int, Serde.NullableProxy.Ser<int, global::Serde.I32Proxy>>(_l_info, 8, value.MaybeInt);
                _l_type.WriteValueIfNotNull<int, Serde.NullableProxy.Ser<int, global::Serde.I32Proxy>>(_l_info, 9, value.MissingInt);
                _l_type.WriteValueIfNotNull<Serde.Test.AsyncDeserializeTests.Inner, Serde.NullableRefProxy.Ser<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>>(_l_info, 10, value.MaybeInner);
                _l_type.WriteStringIfNotNull(_l_info, 11, value.MaybeString);
                _l_type.WriteValueIfNotNull<Serde.Test.AsyncDeserializeTests.InnerStruct, Serde.NullableProxy.Ser<Serde.Test.AsyncDeserializeTests.InnerStruct, Serde.Test.AsyncDeserializeTests.InnerStruct>>(_l_info, 12, value.MaybeStruct);
                _l_type.WriteValue<Serde.Test.AsyncDeserializeTests.Color, Serde.Test.AsyncDeserializeTests.ColorProxy>(_l_info, 13, value.Color);
                _l_type.WriteValue<Serde.Test.AsyncDeserializeTests.Priority, Serde.Test.AsyncDeserializeTests.PriorityProxy>(_l_info, 14, value.Priority);
                _l_type.WriteValue<Serde.Test.AsyncDeserializeTests.Shape, Serde.Test.AsyncDeserializeTests.Shape>(_l_info, 15, value.Shape);
                _l_type.WriteValue<(int, string), Serde.TupleProxy.Ser<int, string, global::Serde.I32Proxy, global::Serde.StringProxy>>(_l_info, 16, value.Pair);
                _l_type.WriteValue<byte[], global::Serde.ByteArrayProxy>(_l_info, 17, value.Bytes);
                _l_type.WriteGuid(_l_info, 18, value.Id);
                _l_type.WriteDateTimeOffset(_l_info, 19, value.When);
                _l_type.WriteDateOnly(_l_info, 20, value.Day);
                _l_type.WriteTimeOnly(_l_info, 21, value.Time);
                _l_type.WriteDecimal(_l_info, 22, value.Price);
                _l_type.WriteF16(_l_info, 23, value.Small);
                _l_type.WriteU128(_l_info, 24, value.Big);
                _l_type.WriteChar(_l_info, 25, value.Letter);
                _l_type.WriteValue<Serde.Test.AsTests.StringId, Serde.Test.AsTests.StringId>(_l_info, 26, value.StringId);
                _l_type.WriteValue<Serde.Test.AsTests.PointWrapper, Serde.Test.AsTests.PointWrapper>(_l_info, 27, value.Point);
                _l_type.WriteValue<Serde.Test.AsTests.TupleWrapper, Serde.Test.AsTests.TupleWrapper>(_l_info, 28, value.TupleWrapper);
                _l_type.End(_l_info);
            }
            Serde.Test.AsyncDeserializeTests.Everything Serde.IDeserialize<Serde.Test.AsyncDeserializeTests.Everything>.Deserialize(IDeserializer deserializer)
            {
                Serde.Test.AsyncDeserializeTests.Inner _l_nested = default!;
                Serde.Test.AsyncDeserializeTests.InnerStruct _l_struct = default!;
                System.Collections.Generic.List<Serde.Test.AsyncDeserializeTests.Inner> _l_items = default!;
                Serde.Test.AsyncDeserializeTests.Inner[] _l_itemarray = default!;
                System.Collections.Generic.Dictionary<string, int> _l_counts = default!;
                System.Collections.Generic.Dictionary<string, Serde.Test.AsyncDeserializeTests.Inner> _l_byname = default!;
                System.Collections.Immutable.ImmutableArray<int> _l_imm = default!;
                int[][] _l_jagged = default!;
                int? _l_maybeint = default!;
                int? _l_missingint = default!;
                Serde.Test.AsyncDeserializeTests.Inner? _l_maybeinner = default!;
                string? _l_maybestring = default!;
                Serde.Test.AsyncDeserializeTests.InnerStruct? _l_maybestruct = default!;
                Serde.Test.AsyncDeserializeTests.Color _l_color = default!;
                Serde.Test.AsyncDeserializeTests.Priority _l_priority = default!;
                Serde.Test.AsyncDeserializeTests.Shape _l_shape = default!;
                (int, string) _l_pair = default!;
                byte[] _l_bytes = default!;
                System.Guid _l_id = default!;
                System.DateTimeOffset _l_when = default!;
                System.DateOnly _l_day = default!;
                System.TimeOnly _l_time = default!;
                decimal _l_price = default!;
                System.Half _l_small = default!;
                System.UInt128 _l_big = default!;
                char _l_letter = default!;
                Serde.Test.AsTests.StringId _l_stringid = default!;
                Serde.Test.AsTests.PointWrapper _l_point = default!;
                Serde.Test.AsTests.TupleWrapper _l_tuplewrapper = default!;

                uint _r_assignedValid = 0;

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
                            _l_nested = typeDeserialize.ReadValue<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 0;
                            break;
                        case 1:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                            _l_struct = typeDeserialize.ReadValue<Serde.Test.AsyncDeserializeTests.InnerStruct, Serde.Test.AsyncDeserializeTests.InnerStruct>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 1;
                            break;
                        case 2:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 2, _l_serdeInfo);
                            _l_items = typeDeserialize.ReadValue<System.Collections.Generic.List<Serde.Test.AsyncDeserializeTests.Inner>, Serde.ListProxy.De<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 2;
                            break;
                        case 3:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 3, _l_serdeInfo);
                            _l_itemarray = typeDeserialize.ReadValue<Serde.Test.AsyncDeserializeTests.Inner[], Serde.ArrayProxy.De<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 3;
                            break;
                        case 4:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 4, _l_serdeInfo);
                            _l_counts = typeDeserialize.ReadValue<System.Collections.Generic.Dictionary<string, int>, Serde.DictProxy.De<string, int, global::Serde.StringProxy, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 4;
                            break;
                        case 5:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 5, _l_serdeInfo);
                            _l_byname = typeDeserialize.ReadValue<System.Collections.Generic.Dictionary<string, Serde.Test.AsyncDeserializeTests.Inner>, Serde.DictProxy.De<string, Serde.Test.AsyncDeserializeTests.Inner, global::Serde.StringProxy, Serde.Test.AsyncDeserializeTests.Inner>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 5;
                            break;
                        case 6:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 6, _l_serdeInfo);
                            _l_imm = typeDeserialize.ReadValue<System.Collections.Immutable.ImmutableArray<int>, Serde.ImmutableArrayProxy.De<int, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 6;
                            break;
                        case 7:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 7, _l_serdeInfo);
                            _l_jagged = typeDeserialize.ReadValue<int[][], Serde.ArrayProxy.De<int[], Serde.ArrayProxy.De<int, global::Serde.I32Proxy>>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 7;
                            break;
                        case 8:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 8, _l_serdeInfo);
                            _l_maybeint = typeDeserialize.ReadValue<int?, Serde.NullableProxy.De<int, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 8;
                            break;
                        case 9:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 9, _l_serdeInfo);
                            _l_missingint = typeDeserialize.ReadValue<int?, Serde.NullableProxy.De<int, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 9;
                            break;
                        case 10:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 10, _l_serdeInfo);
                            _l_maybeinner = typeDeserialize.ReadValue<Serde.Test.AsyncDeserializeTests.Inner?, Serde.NullableRefProxy.De<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 10;
                            break;
                        case 11:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 11, _l_serdeInfo);
                            _l_maybestring = typeDeserialize.ReadValue<string?, Serde.NullableRefProxy.De<string, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 11;
                            break;
                        case 12:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 12, _l_serdeInfo);
                            _l_maybestruct = typeDeserialize.ReadValue<Serde.Test.AsyncDeserializeTests.InnerStruct?, Serde.NullableProxy.De<Serde.Test.AsyncDeserializeTests.InnerStruct, Serde.Test.AsyncDeserializeTests.InnerStruct>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 12;
                            break;
                        case 13:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 13, _l_serdeInfo);
                            _l_color = typeDeserialize.ReadValue<Serde.Test.AsyncDeserializeTests.Color, Serde.Test.AsyncDeserializeTests.ColorProxy>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 13;
                            break;
                        case 14:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 14, _l_serdeInfo);
                            _l_priority = typeDeserialize.ReadValue<Serde.Test.AsyncDeserializeTests.Priority, Serde.Test.AsyncDeserializeTests.PriorityProxy>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 14;
                            break;
                        case 15:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 15, _l_serdeInfo);
                            _l_shape = typeDeserialize.ReadValue<Serde.Test.AsyncDeserializeTests.Shape, Serde.Test.AsyncDeserializeTests.Shape>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 15;
                            break;
                        case 16:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 16, _l_serdeInfo);
                            _l_pair = typeDeserialize.ReadValue<(int, string), Serde.TupleProxy.De<int, string, global::Serde.I32Proxy, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 16;
                            break;
                        case 17:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 17, _l_serdeInfo);
                            _l_bytes = typeDeserialize.ReadValue<byte[], global::Serde.ByteArrayProxy>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 17;
                            break;
                        case 18:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 18, _l_serdeInfo);
                            _l_id = typeDeserialize.ReadGuid(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 18;
                            break;
                        case 19:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 19, _l_serdeInfo);
                            _l_when = typeDeserialize.ReadDateTimeOffset(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 19;
                            break;
                        case 20:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 20, _l_serdeInfo);
                            _l_day = typeDeserialize.ReadDateOnly(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 20;
                            break;
                        case 21:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 21, _l_serdeInfo);
                            _l_time = typeDeserialize.ReadTimeOnly(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 21;
                            break;
                        case 22:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 22, _l_serdeInfo);
                            _l_price = typeDeserialize.ReadDecimal(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 22;
                            break;
                        case 23:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 23, _l_serdeInfo);
                            _l_small = typeDeserialize.ReadF16(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 23;
                            break;
                        case 24:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 24, _l_serdeInfo);
                            _l_big = typeDeserialize.ReadU128(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 24;
                            break;
                        case 25:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 25, _l_serdeInfo);
                            _l_letter = typeDeserialize.ReadChar(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 25;
                            break;
                        case 26:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 26, _l_serdeInfo);
                            _l_stringid = typeDeserialize.ReadValue<Serde.Test.AsTests.StringId, Serde.Test.AsTests.StringId>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 26;
                            break;
                        case 27:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 27, _l_serdeInfo);
                            _l_point = typeDeserialize.ReadValue<Serde.Test.AsTests.PointWrapper, Serde.Test.AsTests.PointWrapper>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 27;
                            break;
                        case 28:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 28, _l_serdeInfo);
                            _l_tuplewrapper = typeDeserialize.ReadValue<Serde.Test.AsTests.TupleWrapper, Serde.Test.AsTests.TupleWrapper>(_l_serdeInfo, _l_index_);
                            _r_assignedValid |= ((uint)1) << 28;
                            break;
                        case Serde.ITypeDeserializer.IndexNotFound:
                            typeDeserialize.SkipValue(_l_serdeInfo, _l_index_);
                            break;
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                typeDeserialize.End(_l_serdeInfo);
                if ((_r_assignedValid & 0b11111111111111110000011111111) != 0b11111111111111110000011111111)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b11111111111111110000011111111, _l_serdeInfo);
                }
                var newType = new Serde.Test.AsyncDeserializeTests.Everything() {
                    Nested = _l_nested,
                    Struct = _l_struct,
                    Items = _l_items,
                    ItemArray = _l_itemarray,
                    Counts = _l_counts,
                    ByName = _l_byname,
                    Imm = _l_imm,
                    Jagged = _l_jagged,
                    MaybeInt = _l_maybeint,
                    MissingInt = _l_missingint,
                    MaybeInner = _l_maybeinner,
                    MaybeString = _l_maybestring,
                    MaybeStruct = _l_maybestruct,
                    Color = _l_color,
                    Priority = _l_priority,
                    Shape = _l_shape,
                    Pair = _l_pair,
                    Bytes = _l_bytes,
                    Id = _l_id,
                    When = _l_when,
                    Day = _l_day,
                    Time = _l_time,
                    Price = _l_price,
                    Small = _l_small,
                    Big = _l_big,
                    Letter = _l_letter,
                    StringId = _l_stringid,
                    Point = _l_point,
                    TupleWrapper = _l_tuplewrapper,
                };

                return newType;
            }
            [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            async global::System.Threading.Tasks.ValueTask<Serde.Test.AsyncDeserializeTests.Everything> global::Serde.IAsyncDeserialize<Serde.Test.AsyncDeserializeTests.Everything>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
            {
                Serde.Test.AsyncDeserializeTests.Inner _l_nested = default!;
                Serde.Test.AsyncDeserializeTests.InnerStruct _l_struct = default!;
                System.Collections.Generic.List<Serde.Test.AsyncDeserializeTests.Inner> _l_items = default!;
                Serde.Test.AsyncDeserializeTests.Inner[] _l_itemarray = default!;
                System.Collections.Generic.Dictionary<string, int> _l_counts = default!;
                System.Collections.Generic.Dictionary<string, Serde.Test.AsyncDeserializeTests.Inner> _l_byname = default!;
                System.Collections.Immutable.ImmutableArray<int> _l_imm = default!;
                int[][] _l_jagged = default!;
                int? _l_maybeint = default!;
                int? _l_missingint = default!;
                Serde.Test.AsyncDeserializeTests.Inner? _l_maybeinner = default!;
                string? _l_maybestring = default!;
                Serde.Test.AsyncDeserializeTests.InnerStruct? _l_maybestruct = default!;
                Serde.Test.AsyncDeserializeTests.Color _l_color = default!;
                Serde.Test.AsyncDeserializeTests.Priority _l_priority = default!;
                Serde.Test.AsyncDeserializeTests.Shape _l_shape = default!;
                (int, string) _l_pair = default!;
                byte[] _l_bytes = default!;
                System.Guid _l_id = default!;
                System.DateTimeOffset _l_when = default!;
                System.DateOnly _l_day = default!;
                System.TimeOnly _l_time = default!;
                decimal _l_price = default!;
                System.Half _l_small = default!;
                System.UInt128 _l_big = default!;
                char _l_letter = default!;
                Serde.Test.AsTests.StringId _l_stringid = default!;
                Serde.Test.AsTests.PointWrapper _l_point = default!;
                Serde.Test.AsTests.TupleWrapper _l_tuplewrapper = default!;

                uint _r_assignedValid = 0;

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
                            _l_nested = await typeDeserialize.ReadValueAsync<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 0;
                            break;
                        case 1:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 1, _l_serdeInfo);
                            _l_struct = await typeDeserialize.ReadValueAsync<Serde.Test.AsyncDeserializeTests.InnerStruct, Serde.Test.AsyncDeserializeTests.InnerStruct>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 1;
                            break;
                        case 2:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 2, _l_serdeInfo);
                            _l_items = await typeDeserialize.ReadValueAsync<System.Collections.Generic.List<Serde.Test.AsyncDeserializeTests.Inner>, Serde.ListProxy.De<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 2;
                            break;
                        case 3:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 3, _l_serdeInfo);
                            _l_itemarray = await typeDeserialize.ReadValueAsync<Serde.Test.AsyncDeserializeTests.Inner[], Serde.ArrayProxy.De<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 3;
                            break;
                        case 4:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 4, _l_serdeInfo);
                            _l_counts = await typeDeserialize.ReadValueAsync<System.Collections.Generic.Dictionary<string, int>, Serde.DictProxy.De<string, int, global::Serde.StringProxy, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 4;
                            break;
                        case 5:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 5, _l_serdeInfo);
                            _l_byname = await typeDeserialize.ReadValueAsync<System.Collections.Generic.Dictionary<string, Serde.Test.AsyncDeserializeTests.Inner>, Serde.DictProxy.De<string, Serde.Test.AsyncDeserializeTests.Inner, global::Serde.StringProxy, Serde.Test.AsyncDeserializeTests.Inner>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 5;
                            break;
                        case 6:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 6, _l_serdeInfo);
                            _l_imm = await typeDeserialize.ReadValueAsync<System.Collections.Immutable.ImmutableArray<int>, Serde.ImmutableArrayProxy.De<int, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 6;
                            break;
                        case 7:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 7, _l_serdeInfo);
                            _l_jagged = await typeDeserialize.ReadValueAsync<int[][], Serde.ArrayProxy.De<int[], Serde.ArrayProxy.De<int, global::Serde.I32Proxy>>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 7;
                            break;
                        case 8:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 8, _l_serdeInfo);
                            _l_maybeint = await typeDeserialize.ReadValueAsync<int?, Serde.NullableProxy.De<int, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 8;
                            break;
                        case 9:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 9, _l_serdeInfo);
                            _l_missingint = await typeDeserialize.ReadValueAsync<int?, Serde.NullableProxy.De<int, global::Serde.I32Proxy>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 9;
                            break;
                        case 10:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 10, _l_serdeInfo);
                            _l_maybeinner = await typeDeserialize.ReadValueAsync<Serde.Test.AsyncDeserializeTests.Inner?, Serde.NullableRefProxy.De<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 10;
                            break;
                        case 11:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 11, _l_serdeInfo);
                            _l_maybestring = await typeDeserialize.ReadValueAsync<string?, Serde.NullableRefProxy.De<string, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 11;
                            break;
                        case 12:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 12, _l_serdeInfo);
                            _l_maybestruct = await typeDeserialize.ReadValueAsync<Serde.Test.AsyncDeserializeTests.InnerStruct?, Serde.NullableProxy.De<Serde.Test.AsyncDeserializeTests.InnerStruct, Serde.Test.AsyncDeserializeTests.InnerStruct>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 12;
                            break;
                        case 13:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 13, _l_serdeInfo);
                            _l_color = await typeDeserialize.ReadValueAsync<Serde.Test.AsyncDeserializeTests.Color, Serde.Test.AsyncDeserializeTests.ColorProxy>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 13;
                            break;
                        case 14:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 14, _l_serdeInfo);
                            _l_priority = await typeDeserialize.ReadValueAsync<Serde.Test.AsyncDeserializeTests.Priority, Serde.Test.AsyncDeserializeTests.PriorityProxy>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 14;
                            break;
                        case 15:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 15, _l_serdeInfo);
                            _l_shape = await typeDeserialize.ReadValueAsync<Serde.Test.AsyncDeserializeTests.Shape, Serde.Test.AsyncDeserializeTests.Shape>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 15;
                            break;
                        case 16:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 16, _l_serdeInfo);
                            _l_pair = await typeDeserialize.ReadValueAsync<(int, string), Serde.TupleProxy.De<int, string, global::Serde.I32Proxy, global::Serde.StringProxy>>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 16;
                            break;
                        case 17:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 17, _l_serdeInfo);
                            _l_bytes = await typeDeserialize.ReadValueAsync<byte[], global::Serde.ByteArrayProxy>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 17;
                            break;
                        case 18:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 18, _l_serdeInfo);
                            _l_id = await typeDeserialize.ReadGuidAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 18;
                            break;
                        case 19:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 19, _l_serdeInfo);
                            _l_when = await typeDeserialize.ReadDateTimeOffsetAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 19;
                            break;
                        case 20:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 20, _l_serdeInfo);
                            _l_day = await typeDeserialize.ReadDateOnlyAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 20;
                            break;
                        case 21:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 21, _l_serdeInfo);
                            _l_time = await typeDeserialize.ReadTimeOnlyAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 21;
                            break;
                        case 22:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 22, _l_serdeInfo);
                            _l_price = await typeDeserialize.ReadDecimalAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 22;
                            break;
                        case 23:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 23, _l_serdeInfo);
                            _l_small = await typeDeserialize.ReadF16Async(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 23;
                            break;
                        case 24:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 24, _l_serdeInfo);
                            _l_big = await typeDeserialize.ReadU128Async(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 24;
                            break;
                        case 25:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 25, _l_serdeInfo);
                            _l_letter = await typeDeserialize.ReadCharAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 25;
                            break;
                        case 26:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 26, _l_serdeInfo);
                            _l_stringid = await typeDeserialize.ReadValueAsync<Serde.Test.AsTests.StringId, Serde.Test.AsTests.StringId>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 26;
                            break;
                        case 27:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 27, _l_serdeInfo);
                            _l_point = await typeDeserialize.ReadValueAsync<Serde.Test.AsTests.PointWrapper, Serde.Test.AsTests.PointWrapper>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 27;
                            break;
                        case 28:
                            Serde.DeserializeException.ThrowIfDuplicate(_r_assignedValid, 28, _l_serdeInfo);
                            _l_tuplewrapper = await typeDeserialize.ReadValueAsync<Serde.Test.AsTests.TupleWrapper, Serde.Test.AsTests.TupleWrapper>(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            _r_assignedValid |= ((uint)1) << 28;
                            break;
                        case Serde.ITypeDeserializer.IndexNotFound:
                            await typeDeserialize.SkipValueAsync(_l_serdeInfo, _l_index_).ConfigureAwait(false);
                            break;
                        default:
                            throw new InvalidOperationException("Unexpected index: " + _l_index_);
                    }
                }
                await typeDeserialize.EndAsync(_l_serdeInfo).ConfigureAwait(false);
                if ((_r_assignedValid & 0b11111111111111110000011111111) != 0b11111111111111110000011111111)
                {
                    throw Serde.DeserializeException.UnassignedMember(_r_assignedValid, 0b11111111111111110000011111111, _l_serdeInfo);
                }
                var newType = new Serde.Test.AsyncDeserializeTests.Everything() {
                    Nested = _l_nested,
                    Struct = _l_struct,
                    Items = _l_items,
                    ItemArray = _l_itemarray,
                    Counts = _l_counts,
                    ByName = _l_byname,
                    Imm = _l_imm,
                    Jagged = _l_jagged,
                    MaybeInt = _l_maybeint,
                    MissingInt = _l_missingint,
                    MaybeInner = _l_maybeinner,
                    MaybeString = _l_maybestring,
                    MaybeStruct = _l_maybestruct,
                    Color = _l_color,
                    Priority = _l_priority,
                    Shape = _l_shape,
                    Pair = _l_pair,
                    Bytes = _l_bytes,
                    Id = _l_id,
                    When = _l_when,
                    Day = _l_day,
                    Time = _l_time,
                    Price = _l_price,
                    Small = _l_small,
                    Big = _l_big,
                    Letter = _l_letter,
                    StringId = _l_stringid,
                    Point = _l_point,
                    TupleWrapper = _l_tuplewrapper,
                };

                return newType;
            }

        }
    }
}
