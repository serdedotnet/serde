#if NET11_0_OR_GREATER
using System;
using System.Buffers;
using System.Threading.Tasks;

namespace Serde;

/// <summary>
/// The asynchronous counterpart of <see cref="IDeserializer"/>. Members have the same meaning as
/// their synchronous equivalents.
/// </summary>
/// <remarks>
/// Implementations are expected to complete synchronously whenever the data is already available,
/// and to return a completed <see cref="ValueTask{T}"/> without using the <c>async</c> keyword in
/// that case. See <see cref="IAsyncDeserialize{T}"/> for why.
/// </remarks>
public interface IAsyncDeserializer
{
    ValueTask<T?> ReadNullableRefAsync<T>(IAsyncDeserialize<T> deserialize)
        where T : class;

    ValueTask<bool> TryReadNullAsync();

    ValueTask<bool> ReadBoolAsync();
    ValueTask<char> ReadCharAsync();
    ValueTask<byte> ReadU8Async();
    ValueTask<ushort> ReadU16Async();
    ValueTask<uint> ReadU32Async();
    ValueTask<ulong> ReadU64Async();
    ValueTask<UInt128> ReadU128Async();
    ValueTask<sbyte> ReadI8Async();
    ValueTask<short> ReadI16Async();
    ValueTask<int> ReadI32Async();
    ValueTask<long> ReadI64Async();
    ValueTask<Int128> ReadI128Async();

    async ValueTask<Half> ReadF16Async()
    {
        // Default implementation: read as float and narrow
        return (Half)await ReadF32Async().ConfigureAwait(false);
    }

    ValueTask<float> ReadF32Async();
    ValueTask<double> ReadF64Async();
    ValueTask<decimal> ReadDecimalAsync();
    ValueTask<string> ReadStringAsync();
    ValueTask<DateTime> ReadDateTimeAsync();
    ValueTask<DateTimeOffset> ReadDateTimeOffsetAsync();

    async ValueTask<DateOnly> ReadDateOnlyAsync()
    {
        // Default implementation: parse ISO 8601 date string
        var s = await ReadStringAsync().ConfigureAwait(false);
        return DateOnly.Parse(s);
    }

    async ValueTask<TimeOnly> ReadTimeOnlyAsync()
    {
        // Default implementation: parse ISO 8601 time string
        var s = await ReadStringAsync().ConfigureAwait(false);
        return TimeOnly.Parse(s);
    }

    ValueTask ReadBytesAsync(IBufferWriter<byte> writer);

    /// <inheritdoc cref="IDeserializer.ReadEnum(ISerdeInfo)" />
    ValueTask<int> ReadEnumAsync(ISerdeInfo info);

    ValueTask<IAsyncTypeDeserializer> ReadTypeAsync(ISerdeInfo typeInfo);
}

/// <summary>
/// The asynchronous counterpart of <see cref="ITypeDeserializer"/>. Members have the same meaning
/// as their synchronous equivalents, and the same sentinel values (<see
/// cref="ITypeDeserializer.EndOfType"/> and <see cref="ITypeDeserializer.IndexNotFound"/>) are
/// used.
/// </summary>
public interface IAsyncTypeDeserializer
{
    /// <inheritdoc cref="ITypeDeserializer.SizeOpt" />
    int? SizeOpt { get; }

    /// <inheritdoc cref="ITypeDeserializer.TryReadIndex(ISerdeInfo)" />
    ValueTask<int> TryReadIndexAsync(ISerdeInfo info);

    /// <inheritdoc cref="ITypeDeserializer.TryReadIndexWithName(ISerdeInfo)" />
    ValueTask<(int, string? errorName)> TryReadIndexWithNameAsync(ISerdeInfo info);

    ValueTask<IAsyncDeserializer> ReadFieldStartAsync(ISerdeInfo info, int index);
    ValueTask ReadFieldEndAsync(ISerdeInfo info, int index, IAsyncDeserializer deserializer);

    /// <summary>
    /// Read a value of type T using the provided deserializer.
    /// </summary>
    /// <remarks>
    /// This method only accepts reference types to avoid code size explosion in AOT. For value types,
    /// use <see cref="IAsyncTypeDeserializerExt.ReadValueAsync{T}(IAsyncTypeDeserializer, ISerdeInfo, int, IAsyncDeserialize{T})" /> or
    /// <see cref="IAsyncTypeDeserializerExt.ReadValueAsync{T, TProvider}(IAsyncTypeDeserializer, ISerdeInfo, int)" />.
    /// </remarks>
    ValueTask<T> ReadValueAsync<T>(ISerdeInfo info, int index, IAsyncDeserialize<T> deserialize)
        where T : class?;

    ValueTask SkipValueAsync(ISerdeInfo info, int index);
    ValueTask<bool> ReadBoolAsync(ISerdeInfo info, int index);
    ValueTask<char> ReadCharAsync(ISerdeInfo info, int index);
    ValueTask<byte> ReadU8Async(ISerdeInfo info, int index);
    ValueTask<ushort> ReadU16Async(ISerdeInfo info, int index);
    ValueTask<uint> ReadU32Async(ISerdeInfo info, int index);
    ValueTask<ulong> ReadU64Async(ISerdeInfo info, int index);
    ValueTask<UInt128> ReadU128Async(ISerdeInfo info, int index);
    ValueTask<sbyte> ReadI8Async(ISerdeInfo info, int index);
    ValueTask<short> ReadI16Async(ISerdeInfo info, int index);
    ValueTask<int> ReadI32Async(ISerdeInfo info, int index);
    ValueTask<long> ReadI64Async(ISerdeInfo info, int index);
    ValueTask<Int128> ReadI128Async(ISerdeInfo info, int index);

    async ValueTask<Half> ReadF16Async(ISerdeInfo info, int index)
    {
        // Default implementation: read as float and narrow
        return (Half)await ReadF32Async(info, index).ConfigureAwait(false);
    }

    ValueTask<float> ReadF32Async(ISerdeInfo info, int index);
    ValueTask<double> ReadF64Async(ISerdeInfo info, int index);
    ValueTask<decimal> ReadDecimalAsync(ISerdeInfo info, int index);
    ValueTask<string> ReadStringAsync(ISerdeInfo info, int index);
    ValueTask<DateTime> ReadDateTimeAsync(ISerdeInfo info, int index);
    ValueTask<DateTimeOffset> ReadDateTimeOffsetAsync(ISerdeInfo info, int index);

    async ValueTask<DateOnly> ReadDateOnlyAsync(ISerdeInfo info, int index)
    {
        // Default implementation: parse ISO 8601 date string
        var s = await ReadStringAsync(info, index).ConfigureAwait(false);
        return DateOnly.Parse(s);
    }

    async ValueTask<TimeOnly> ReadTimeOnlyAsync(ISerdeInfo info, int index)
    {
        // Default implementation: parse ISO 8601 time string
        var s = await ReadStringAsync(info, index).ConfigureAwait(false);
        return TimeOnly.Parse(s);
    }

    ValueTask ReadBytesAsync(ISerdeInfo info, int index, IBufferWriter<byte> writer);
    ValueTask<int> ReadEnumAsync(ISerdeInfo typeInfo, int index, ISerdeInfo fieldInfo);

    /// <inheritdoc cref="ITypeDeserializer.End(ISerdeInfo)" />
    ValueTask EndAsync(ISerdeInfo info) => default;

    // Non-virtual members
    public sealed ValueTask<T> ReadValueAsync<T, TProvider>(ISerdeInfo info, int index)
        where T : class?
        where TProvider : IDeserializeProvider<T>
    {
        return ReadValueAsync(
            info,
            index,
            AsyncDeserializeProvider.GetAsyncDeserialize<T, TProvider>()
        );
    }
}

public static class IAsyncDeserializerExt
{
    public static ValueTask<T> ReadValueAsync<T, TProvider>(this IAsyncDeserializer deserializer)
        where TProvider : IDeserializeProvider<T> =>
        AsyncDeserializeProvider.GetAsyncDeserialize<T, TProvider>().DeserializeAsync(deserializer);

    public static ValueTask<T> ReadValueAsync<T>(this IAsyncDeserializer deserializer)
        where T : IDeserializeProvider<T> => deserializer.ReadValueAsync<T, T>();
}

public static class IAsyncTypeDeserializerExt
{
    public static ValueTask<T> ReadValueAsync<T>(
        this IAsyncTypeDeserializer @this,
        ISerdeInfo info,
        int index,
        IAsyncDeserialize<T> deserialize
    ) => deserialize.DeserializeAsFieldAsync(@this, info, index);

    public static ValueTask<T> ReadValueAsync<T, TProvider>(
        this IAsyncTypeDeserializer @this,
        ISerdeInfo info,
        int index
    )
        where TProvider : IDeserializeProvider<T> =>
        AsyncDeserializeProvider
            .GetAsyncDeserialize<T, TProvider>()
            .DeserializeAsFieldAsync(@this, info, index);

    public static ValueTask<Guid> ReadGuidAsync(
        this IAsyncTypeDeserializer @this,
        ISerdeInfo info,
        int index
    ) => ((IAsyncDeserialize<Guid>)GuidProxy.Instance).DeserializeAsFieldAsync(@this, info, index);
}
#endif
