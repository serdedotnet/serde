#if NET11_0_OR_GREATER
using System;
using System.Buffers;
using System.Threading.Tasks;

namespace Serde.Json;

// The JSON deserializer currently reads from memory, so every operation completes synchronously.
// Each async member is a non-async wrapper that returns a completed ValueTask: see
// IAsyncDeserialize<T> for why that matters. When incremental reading from a stream is added, the
// wrappers gain a slow path that refills the buffer, and the fast path stays as it is.
partial class JsonDeserializer<TReader> : IAsyncDeserializer
{
    ValueTask<T?> IAsyncDeserializer.ReadNullableRefAsync<T>(IAsyncDeserialize<T> deserialize)
        where T : class
    {
        if (TryReadNull())
        {
            return new((T?)null);
        }
        return deserialize.DeserializeAsync(this)!;
    }

    ValueTask<bool> IAsyncDeserializer.TryReadNullAsync() => new(TryReadNull());

    ValueTask<bool> IAsyncDeserializer.ReadBoolAsync() => new(ReadBool());

    ValueTask<char> IAsyncDeserializer.ReadCharAsync() => new(ReadChar());

    ValueTask<byte> IAsyncDeserializer.ReadU8Async() => new(ReadU8());

    ValueTask<ushort> IAsyncDeserializer.ReadU16Async() => new(ReadU16());

    ValueTask<uint> IAsyncDeserializer.ReadU32Async() => new(ReadU32());

    ValueTask<ulong> IAsyncDeserializer.ReadU64Async() => new(ReadU64());

    ValueTask<UInt128> IAsyncDeserializer.ReadU128Async() => new(ReadU128());

    ValueTask<sbyte> IAsyncDeserializer.ReadI8Async() => new(ReadI8());

    ValueTask<short> IAsyncDeserializer.ReadI16Async() => new(ReadI16());

    ValueTask<int> IAsyncDeserializer.ReadI32Async() => new(ReadI32());

    ValueTask<long> IAsyncDeserializer.ReadI64Async() => new(ReadI64());

    ValueTask<Int128> IAsyncDeserializer.ReadI128Async() => new(ReadI128());

    ValueTask<Half> IAsyncDeserializer.ReadF16Async() => new(ReadF16());

    ValueTask<float> IAsyncDeserializer.ReadF32Async() => new(ReadF32());

    ValueTask<double> IAsyncDeserializer.ReadF64Async() => new(ReadF64());

    ValueTask<decimal> IAsyncDeserializer.ReadDecimalAsync() => new(ReadDecimal());

    ValueTask<string> IAsyncDeserializer.ReadStringAsync() => new(ReadString());

    ValueTask<DateTime> IAsyncDeserializer.ReadDateTimeAsync() => new(ReadDateTime());

    ValueTask<DateTimeOffset> IAsyncDeserializer.ReadDateTimeOffsetAsync() =>
        new(ReadDateTimeOffset());

    ValueTask<DateOnly> IAsyncDeserializer.ReadDateOnlyAsync() => new(ReadDateOnly());

    ValueTask<TimeOnly> IAsyncDeserializer.ReadTimeOnlyAsync() => new(ReadTimeOnly());

    ValueTask IAsyncDeserializer.ReadBytesAsync(IBufferWriter<byte> writer)
    {
        ReadBytes(writer);
        return default;
    }

    ValueTask<int> IAsyncDeserializer.ReadEnumAsync(ISerdeInfo info) => new(ReadEnum(info));

    ValueTask<IAsyncTypeDeserializer> IAsyncDeserializer.ReadTypeAsync(ISerdeInfo typeInfo) =>
        new((IAsyncTypeDeserializer)ReadType(typeInfo));

    partial class DeType : IAsyncTypeDeserializer
    {
        private ITypeDeserializer Sync => this;

        int? IAsyncTypeDeserializer.SizeOpt => null;

        ValueTask<int> IAsyncTypeDeserializer.TryReadIndexAsync(ISerdeInfo info) =>
            new(TryReadIndexWithName(info).Item1);

        ValueTask<(int, string? errorName)> IAsyncTypeDeserializer.TryReadIndexWithNameAsync(
            ISerdeInfo info
        ) => new(TryReadIndexWithName(info));

        ValueTask<IAsyncDeserializer> IAsyncTypeDeserializer.ReadFieldStartAsync(
            ISerdeInfo info,
            int index
        )
        {
            ReadColon();
            return new(_deserializer);
        }

        ValueTask IAsyncTypeDeserializer.ReadFieldEndAsync(
            ISerdeInfo info,
            int index,
            IAsyncDeserializer deserializer
        ) => default;

        ValueTask<T> IAsyncTypeDeserializer.ReadValueAsync<T>(
            ISerdeInfo info,
            int index,
            IAsyncDeserialize<T> deserialize
        )
        {
            ReadColon();
            return deserialize.DeserializeAsync(_deserializer);
        }

        ValueTask IAsyncTypeDeserializer.SkipValueAsync(ISerdeInfo info, int index)
        {
            Sync.SkipValue(info, index);
            return default;
        }

        ValueTask<bool> IAsyncTypeDeserializer.ReadBoolAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadBool(info, index));

        ValueTask<char> IAsyncTypeDeserializer.ReadCharAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadChar(info, index));

        ValueTask<byte> IAsyncTypeDeserializer.ReadU8Async(ISerdeInfo info, int index) =>
            new(Sync.ReadU8(info, index));

        ValueTask<ushort> IAsyncTypeDeserializer.ReadU16Async(ISerdeInfo info, int index) =>
            new(Sync.ReadU16(info, index));

        ValueTask<uint> IAsyncTypeDeserializer.ReadU32Async(ISerdeInfo info, int index) =>
            new(Sync.ReadU32(info, index));

        ValueTask<ulong> IAsyncTypeDeserializer.ReadU64Async(ISerdeInfo info, int index) =>
            new(Sync.ReadU64(info, index));

        ValueTask<UInt128> IAsyncTypeDeserializer.ReadU128Async(ISerdeInfo info, int index) =>
            new(Sync.ReadU128(info, index));

        ValueTask<sbyte> IAsyncTypeDeserializer.ReadI8Async(ISerdeInfo info, int index) =>
            new(Sync.ReadI8(info, index));

        ValueTask<short> IAsyncTypeDeserializer.ReadI16Async(ISerdeInfo info, int index) =>
            new(Sync.ReadI16(info, index));

        ValueTask<int> IAsyncTypeDeserializer.ReadI32Async(ISerdeInfo info, int index) =>
            new(Sync.ReadI32(info, index));

        ValueTask<long> IAsyncTypeDeserializer.ReadI64Async(ISerdeInfo info, int index) =>
            new(Sync.ReadI64(info, index));

        ValueTask<Int128> IAsyncTypeDeserializer.ReadI128Async(ISerdeInfo info, int index) =>
            new(Sync.ReadI128(info, index));

        ValueTask<Half> IAsyncTypeDeserializer.ReadF16Async(ISerdeInfo info, int index) =>
            new(Sync.ReadF16(info, index));

        ValueTask<float> IAsyncTypeDeserializer.ReadF32Async(ISerdeInfo info, int index) =>
            new(Sync.ReadF32(info, index));

        ValueTask<double> IAsyncTypeDeserializer.ReadF64Async(ISerdeInfo info, int index) =>
            new(Sync.ReadF64(info, index));

        ValueTask<decimal> IAsyncTypeDeserializer.ReadDecimalAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadDecimal(info, index));

        ValueTask<string> IAsyncTypeDeserializer.ReadStringAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadString(info, index));

        ValueTask<DateTime> IAsyncTypeDeserializer.ReadDateTimeAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadDateTime(info, index));

        ValueTask<DateTimeOffset> IAsyncTypeDeserializer.ReadDateTimeOffsetAsync(
            ISerdeInfo info,
            int index
        ) => new(Sync.ReadDateTimeOffset(info, index));

        ValueTask<DateOnly> IAsyncTypeDeserializer.ReadDateOnlyAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadDateOnly(info, index));

        ValueTask<TimeOnly> IAsyncTypeDeserializer.ReadTimeOnlyAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadTimeOnly(info, index));

        ValueTask IAsyncTypeDeserializer.ReadBytesAsync(
            ISerdeInfo info,
            int index,
            IBufferWriter<byte> writer
        )
        {
            Sync.ReadBytes(info, index, writer);
            return default;
        }

        ValueTask<int> IAsyncTypeDeserializer.ReadEnumAsync(
            ISerdeInfo typeInfo,
            int index,
            ISerdeInfo fieldInfo
        ) => new(Sync.ReadEnum(typeInfo, index, fieldInfo));

        ValueTask IAsyncTypeDeserializer.EndAsync(ISerdeInfo info)
        {
            Sync.End(info);
            return default;
        }
    }

    partial class DeCollection : IAsyncTypeDeserializer
    {
        private ITypeDeserializer Sync => this;

        int? IAsyncTypeDeserializer.SizeOpt => SizeOpt;

        ValueTask<int> IAsyncTypeDeserializer.TryReadIndexAsync(ISerdeInfo info) =>
            new(TryReadIndex(info));

        ValueTask<(int, string? errorName)> IAsyncTypeDeserializer.TryReadIndexWithNameAsync(
            ISerdeInfo info
        ) => new(TryReadIndexWithName(info));

        ValueTask<IAsyncDeserializer> IAsyncTypeDeserializer.ReadFieldStartAsync(
            ISerdeInfo info,
            int index
        ) => new(_deserializer);

        ValueTask IAsyncTypeDeserializer.ReadFieldEndAsync(
            ISerdeInfo info,
            int index,
            IAsyncDeserializer deserializer
        )
        {
            _index++;
            return default;
        }

        ValueTask<T> IAsyncTypeDeserializer.ReadValueAsync<T>(
            ISerdeInfo info,
            int index,
            IAsyncDeserialize<T> deserialize
        )
        {
            // The sync version increments after reading. Nothing reads _index while the nested
            // value is being deserialized, so incrementing first is equivalent, and it lets the
            // nested ValueTask be returned directly instead of awaited.
            _index++;
            return deserialize.DeserializeAsync(_deserializer);
        }

        ValueTask IAsyncTypeDeserializer.SkipValueAsync(ISerdeInfo info, int index)
        {
            SkipValue(info, index);
            return default;
        }

        ValueTask<bool> IAsyncTypeDeserializer.ReadBoolAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadBool(info, index));

        ValueTask<char> IAsyncTypeDeserializer.ReadCharAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadChar(info, index));

        ValueTask<byte> IAsyncTypeDeserializer.ReadU8Async(ISerdeInfo info, int index) =>
            new(Sync.ReadU8(info, index));

        ValueTask<ushort> IAsyncTypeDeserializer.ReadU16Async(ISerdeInfo info, int index) =>
            new(Sync.ReadU16(info, index));

        ValueTask<uint> IAsyncTypeDeserializer.ReadU32Async(ISerdeInfo info, int index) =>
            new(Sync.ReadU32(info, index));

        ValueTask<ulong> IAsyncTypeDeserializer.ReadU64Async(ISerdeInfo info, int index) =>
            new(Sync.ReadU64(info, index));

        ValueTask<UInt128> IAsyncTypeDeserializer.ReadU128Async(ISerdeInfo info, int index) =>
            new(Sync.ReadU128(info, index));

        ValueTask<sbyte> IAsyncTypeDeserializer.ReadI8Async(ISerdeInfo info, int index) =>
            new(Sync.ReadI8(info, index));

        ValueTask<short> IAsyncTypeDeserializer.ReadI16Async(ISerdeInfo info, int index) =>
            new(Sync.ReadI16(info, index));

        ValueTask<int> IAsyncTypeDeserializer.ReadI32Async(ISerdeInfo info, int index) =>
            new(Sync.ReadI32(info, index));

        ValueTask<long> IAsyncTypeDeserializer.ReadI64Async(ISerdeInfo info, int index) =>
            new(Sync.ReadI64(info, index));

        ValueTask<Int128> IAsyncTypeDeserializer.ReadI128Async(ISerdeInfo info, int index) =>
            new(Sync.ReadI128(info, index));

        ValueTask<Half> IAsyncTypeDeserializer.ReadF16Async(ISerdeInfo info, int index) =>
            new(Sync.ReadF16(info, index));

        ValueTask<float> IAsyncTypeDeserializer.ReadF32Async(ISerdeInfo info, int index) =>
            new(Sync.ReadF32(info, index));

        ValueTask<double> IAsyncTypeDeserializer.ReadF64Async(ISerdeInfo info, int index) =>
            new(Sync.ReadF64(info, index));

        ValueTask<decimal> IAsyncTypeDeserializer.ReadDecimalAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadDecimal(info, index));

        ValueTask<string> IAsyncTypeDeserializer.ReadStringAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadString(info, index));

        ValueTask<DateTime> IAsyncTypeDeserializer.ReadDateTimeAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadDateTime(info, index));

        ValueTask<DateTimeOffset> IAsyncTypeDeserializer.ReadDateTimeOffsetAsync(
            ISerdeInfo info,
            int index
        ) => new(Sync.ReadDateTimeOffset(info, index));

        ValueTask<DateOnly> IAsyncTypeDeserializer.ReadDateOnlyAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadDateOnly(info, index));

        ValueTask<TimeOnly> IAsyncTypeDeserializer.ReadTimeOnlyAsync(ISerdeInfo info, int index) =>
            new(Sync.ReadTimeOnly(info, index));

        ValueTask IAsyncTypeDeserializer.ReadBytesAsync(
            ISerdeInfo info,
            int index,
            IBufferWriter<byte> writer
        )
        {
            Sync.ReadBytes(info, index, writer);
            return default;
        }

        ValueTask<int> IAsyncTypeDeserializer.ReadEnumAsync(
            ISerdeInfo typeInfo,
            int index,
            ISerdeInfo fieldInfo
        ) => new(Sync.ReadEnum(typeInfo, index, fieldInfo));

        ValueTask IAsyncTypeDeserializer.EndAsync(ISerdeInfo info)
        {
            End(info);
            return default;
        }
    }
}
#endif
