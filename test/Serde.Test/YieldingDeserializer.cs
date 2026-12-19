#if NET11_0_OR_GREATER
// Test-only wrappers that force every async operation to complete asynchronously, so the slow
// paths in Serde's proxies and in generated code are exercised. The sync interfaces forward to
// the wrapped deserializer, so sync-only implementations (through the adapter) also work.
#nullable enable

using System;
using System.Buffers;
using System.Threading.Tasks;

namespace Serde.Test;

/// <summary>
/// Wraps the deserializer passed to <see cref="DeserializeAsync"/> in a
/// <see cref="YieldingDeserializer"/>.
/// </summary>
internal sealed class YieldingRoot<T>(IAsyncDeserialize<T> inner, YieldPolicy policy)
    : IAsyncDeserialize<T>
{
    public ISerdeInfo SerdeInfo => inner.SerdeInfo;

    public ValueTask<T> DeserializeAsync(IAsyncDeserializer deserializer) =>
        inner.DeserializeAsync(new YieldingDeserializer(deserializer, policy));
}

/// <summary>
/// Yields on every <c>period</c>-th operation, starting at <c>offset</c>. A period of 1 yields
/// on every operation. Mixing yielding and non-yielding operations reaches slow paths where one
/// step of a multi-step operation completes synchronously and a later one doesn't.
/// </summary>
internal sealed class YieldPolicy(int period, int offset)
{
    private int _count;

    public ValueTask MaybeYield() => (_count++ + offset) % period == 0 ? YieldAsync() : default;

    private static async ValueTask YieldAsync() => await Task.Yield();

    public override string ToString() => $"period {period}, offset {offset}";
}

internal sealed class YieldingDeserializer(IAsyncDeserializer inner, YieldPolicy policy)
    : IAsyncDeserializer,
        IDeserializer
{
    private readonly IAsyncDeserializer _inner = inner;
    private readonly YieldPolicy _policy = policy;

    internal YieldPolicy Policy => _policy;

    internal IAsyncDeserializer Inner => _inner;

    private IDeserializer Sync => (IDeserializer)_inner;

    public async ValueTask<T?> ReadNullableRefAsync<T>(IAsyncDeserialize<T> deserialize)
        where T : class
    {
        await _policy.MaybeYield();
        if (await _inner.TryReadNullAsync())
        {
            return null;
        }
        return await deserialize.DeserializeAsync(this);
    }

    public async ValueTask<bool> TryReadNullAsync()
    {
        await _policy.MaybeYield();
        return await _inner.TryReadNullAsync();
    }

    public async ValueTask<bool> ReadBoolAsync()
    {
        await _policy.MaybeYield();
        return await _inner.ReadBoolAsync();
    }

    public async ValueTask<char> ReadCharAsync()
    {
        await _policy.MaybeYield();
        return await _inner.ReadCharAsync();
    }

    public async ValueTask<byte> ReadU8Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadU8Async();
    }

    public async ValueTask<ushort> ReadU16Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadU16Async();
    }

    public async ValueTask<uint> ReadU32Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadU32Async();
    }

    public async ValueTask<ulong> ReadU64Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadU64Async();
    }

    public async ValueTask<UInt128> ReadU128Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadU128Async();
    }

    public async ValueTask<sbyte> ReadI8Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadI8Async();
    }

    public async ValueTask<short> ReadI16Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadI16Async();
    }

    public async ValueTask<int> ReadI32Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadI32Async();
    }

    public async ValueTask<long> ReadI64Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadI64Async();
    }

    public async ValueTask<Int128> ReadI128Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadI128Async();
    }

    public async ValueTask<Half> ReadF16Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadF16Async();
    }

    public async ValueTask<float> ReadF32Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadF32Async();
    }

    public async ValueTask<double> ReadF64Async()
    {
        await _policy.MaybeYield();
        return await _inner.ReadF64Async();
    }

    public async ValueTask<decimal> ReadDecimalAsync()
    {
        await _policy.MaybeYield();
        return await _inner.ReadDecimalAsync();
    }

    public async ValueTask<string> ReadStringAsync()
    {
        await _policy.MaybeYield();
        return await _inner.ReadStringAsync();
    }

    public async ValueTask<DateTime> ReadDateTimeAsync()
    {
        await _policy.MaybeYield();
        return await _inner.ReadDateTimeAsync();
    }

    public async ValueTask<DateTimeOffset> ReadDateTimeOffsetAsync()
    {
        await _policy.MaybeYield();
        return await _inner.ReadDateTimeOffsetAsync();
    }

    public async ValueTask<DateOnly> ReadDateOnlyAsync()
    {
        await _policy.MaybeYield();
        return await _inner.ReadDateOnlyAsync();
    }

    public async ValueTask<TimeOnly> ReadTimeOnlyAsync()
    {
        await _policy.MaybeYield();
        return await _inner.ReadTimeOnlyAsync();
    }

    public async ValueTask ReadBytesAsync(IBufferWriter<byte> writer)
    {
        await _policy.MaybeYield();
        await _inner.ReadBytesAsync(writer);
    }

    public async ValueTask<int> ReadEnumAsync(ISerdeInfo info)
    {
        await _policy.MaybeYield();
        return await _inner.ReadEnumAsync(info);
    }

    public async ValueTask<IAsyncTypeDeserializer> ReadTypeAsync(ISerdeInfo typeInfo)
    {
        await _policy.MaybeYield();
        return new YieldingTypeDeserializer(await _inner.ReadTypeAsync(typeInfo), this);
    }

    T? IDeserializer.ReadNullableRef<T>(IDeserialize<T> deserialize)
        where T : class => Sync.ReadNullableRef(deserialize);

    bool IDeserializer.TryReadNull() => Sync.TryReadNull();

    bool IDeserializer.ReadBool() => Sync.ReadBool();

    char IDeserializer.ReadChar() => Sync.ReadChar();

    byte IDeserializer.ReadU8() => Sync.ReadU8();

    ushort IDeserializer.ReadU16() => Sync.ReadU16();

    uint IDeserializer.ReadU32() => Sync.ReadU32();

    ulong IDeserializer.ReadU64() => Sync.ReadU64();

    UInt128 IDeserializer.ReadU128() => Sync.ReadU128();

    sbyte IDeserializer.ReadI8() => Sync.ReadI8();

    short IDeserializer.ReadI16() => Sync.ReadI16();

    int IDeserializer.ReadI32() => Sync.ReadI32();

    long IDeserializer.ReadI64() => Sync.ReadI64();

    Int128 IDeserializer.ReadI128() => Sync.ReadI128();

    Half IDeserializer.ReadF16() => Sync.ReadF16();

    float IDeserializer.ReadF32() => Sync.ReadF32();

    double IDeserializer.ReadF64() => Sync.ReadF64();

    decimal IDeserializer.ReadDecimal() => Sync.ReadDecimal();

    string IDeserializer.ReadString() => Sync.ReadString();

    DateTime IDeserializer.ReadDateTime() => Sync.ReadDateTime();

    DateTimeOffset IDeserializer.ReadDateTimeOffset() => Sync.ReadDateTimeOffset();

    DateOnly IDeserializer.ReadDateOnly() => Sync.ReadDateOnly();

    TimeOnly IDeserializer.ReadTimeOnly() => Sync.ReadTimeOnly();

    void IDeserializer.ReadBytes(IBufferWriter<byte> writer) => Sync.ReadBytes(writer);

    int IDeserializer.ReadEnum(ISerdeInfo info) => Sync.ReadEnum(info);

    ITypeDeserializer IDeserializer.ReadType(ISerdeInfo typeInfo) => Sync.ReadType(typeInfo);

    void IDisposable.Dispose() { }
}

internal sealed class YieldingTypeDeserializer(
    IAsyncTypeDeserializer inner,
    YieldingDeserializer parent
) : IAsyncTypeDeserializer, ITypeDeserializer
{
    private readonly IAsyncTypeDeserializer _inner = inner;
    private readonly YieldPolicy _policy = parent.Policy;

    private ITypeDeserializer Sync => (ITypeDeserializer)_inner;

    public int? SizeOpt => _inner.SizeOpt;

    public async ValueTask<int> TryReadIndexAsync(ISerdeInfo info)
    {
        await _policy.MaybeYield();
        return await _inner.TryReadIndexAsync(info);
    }

    public async ValueTask<(int, string? errorName)> TryReadIndexWithNameAsync(ISerdeInfo info)
    {
        await _policy.MaybeYield();
        return await _inner.TryReadIndexWithNameAsync(info);
    }

    public async ValueTask<IAsyncDeserializer> ReadFieldStartAsync(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        await _inner.ReadFieldStartAsync(info, index);
        return parent;
    }

    public async ValueTask ReadFieldEndAsync(
        ISerdeInfo info,
        int index,
        IAsyncDeserializer deserializer
    )
    {
        await _policy.MaybeYield();
        await _inner.ReadFieldEndAsync(info, index, parent.Inner);
    }

    public async ValueTask<T> ReadValueAsync<T>(
        ISerdeInfo info,
        int index,
        IAsyncDeserialize<T> deserialize
    )
        where T : class?
    {
        var deserializer = await ReadFieldStartAsync(info, index);
        var value = await deserialize.DeserializeAsync(deserializer);
        await ReadFieldEndAsync(info, index, deserializer);
        return value;
    }

    public async ValueTask SkipValueAsync(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        await _inner.SkipValueAsync(info, index);
    }

    public async ValueTask<bool> ReadBoolAsync(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadBoolAsync(info, index);
    }

    public async ValueTask<char> ReadCharAsync(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadCharAsync(info, index);
    }

    public async ValueTask<byte> ReadU8Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadU8Async(info, index);
    }

    public async ValueTask<ushort> ReadU16Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadU16Async(info, index);
    }

    public async ValueTask<uint> ReadU32Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadU32Async(info, index);
    }

    public async ValueTask<ulong> ReadU64Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadU64Async(info, index);
    }

    public async ValueTask<UInt128> ReadU128Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadU128Async(info, index);
    }

    public async ValueTask<sbyte> ReadI8Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadI8Async(info, index);
    }

    public async ValueTask<short> ReadI16Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadI16Async(info, index);
    }

    public async ValueTask<int> ReadI32Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadI32Async(info, index);
    }

    public async ValueTask<long> ReadI64Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadI64Async(info, index);
    }

    public async ValueTask<Int128> ReadI128Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadI128Async(info, index);
    }

    public async ValueTask<Half> ReadF16Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadF16Async(info, index);
    }

    public async ValueTask<float> ReadF32Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadF32Async(info, index);
    }

    public async ValueTask<double> ReadF64Async(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadF64Async(info, index);
    }

    public async ValueTask<decimal> ReadDecimalAsync(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadDecimalAsync(info, index);
    }

    public async ValueTask<string> ReadStringAsync(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadStringAsync(info, index);
    }

    public async ValueTask<DateTime> ReadDateTimeAsync(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadDateTimeAsync(info, index);
    }

    public async ValueTask<DateTimeOffset> ReadDateTimeOffsetAsync(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadDateTimeOffsetAsync(info, index);
    }

    public async ValueTask<DateOnly> ReadDateOnlyAsync(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadDateOnlyAsync(info, index);
    }

    public async ValueTask<TimeOnly> ReadTimeOnlyAsync(ISerdeInfo info, int index)
    {
        await _policy.MaybeYield();
        return await _inner.ReadTimeOnlyAsync(info, index);
    }

    public async ValueTask ReadBytesAsync(ISerdeInfo info, int index, IBufferWriter<byte> writer)
    {
        await _policy.MaybeYield();
        await _inner.ReadBytesAsync(info, index, writer);
    }

    public async ValueTask<int> ReadEnumAsync(ISerdeInfo typeInfo, int index, ISerdeInfo fieldInfo)
    {
        await _policy.MaybeYield();
        return await _inner.ReadEnumAsync(typeInfo, index, fieldInfo);
    }

    public async ValueTask EndAsync(ISerdeInfo info)
    {
        await _policy.MaybeYield();
        await _inner.EndAsync(info);
    }

    int ITypeDeserializer.TryReadIndex(ISerdeInfo info) => Sync.TryReadIndex(info);

    (int, string? errorName) ITypeDeserializer.TryReadIndexWithName(ISerdeInfo info) =>
        Sync.TryReadIndexWithName(info);

    IDeserializer ITypeDeserializer.ReadFieldStart(ISerdeInfo info, int index) =>
        Sync.ReadFieldStart(info, index);

    void ITypeDeserializer.ReadFieldEnd(ISerdeInfo info, int index, IDeserializer deserializer) =>
        Sync.ReadFieldEnd(info, index, deserializer);

    T ITypeDeserializer.ReadValue<T>(ISerdeInfo info, int index, IDeserialize<T> deserialize) =>
        Sync.ReadValue(info, index, deserialize);

    void ITypeDeserializer.SkipValue(ISerdeInfo info, int index) => Sync.SkipValue(info, index);

    bool ITypeDeserializer.ReadBool(ISerdeInfo info, int index) => Sync.ReadBool(info, index);

    char ITypeDeserializer.ReadChar(ISerdeInfo info, int index) => Sync.ReadChar(info, index);

    byte ITypeDeserializer.ReadU8(ISerdeInfo info, int index) => Sync.ReadU8(info, index);

    ushort ITypeDeserializer.ReadU16(ISerdeInfo info, int index) => Sync.ReadU16(info, index);

    uint ITypeDeserializer.ReadU32(ISerdeInfo info, int index) => Sync.ReadU32(info, index);

    ulong ITypeDeserializer.ReadU64(ISerdeInfo info, int index) => Sync.ReadU64(info, index);

    UInt128 ITypeDeserializer.ReadU128(ISerdeInfo info, int index) => Sync.ReadU128(info, index);

    sbyte ITypeDeserializer.ReadI8(ISerdeInfo info, int index) => Sync.ReadI8(info, index);

    short ITypeDeserializer.ReadI16(ISerdeInfo info, int index) => Sync.ReadI16(info, index);

    int ITypeDeserializer.ReadI32(ISerdeInfo info, int index) => Sync.ReadI32(info, index);

    long ITypeDeserializer.ReadI64(ISerdeInfo info, int index) => Sync.ReadI64(info, index);

    Int128 ITypeDeserializer.ReadI128(ISerdeInfo info, int index) => Sync.ReadI128(info, index);

    Half ITypeDeserializer.ReadF16(ISerdeInfo info, int index) => Sync.ReadF16(info, index);

    float ITypeDeserializer.ReadF32(ISerdeInfo info, int index) => Sync.ReadF32(info, index);

    double ITypeDeserializer.ReadF64(ISerdeInfo info, int index) => Sync.ReadF64(info, index);

    decimal ITypeDeserializer.ReadDecimal(ISerdeInfo info, int index) =>
        Sync.ReadDecimal(info, index);

    string ITypeDeserializer.ReadString(ISerdeInfo info, int index) => Sync.ReadString(info, index);

    DateTime ITypeDeserializer.ReadDateTime(ISerdeInfo info, int index) =>
        Sync.ReadDateTime(info, index);

    DateTimeOffset ITypeDeserializer.ReadDateTimeOffset(ISerdeInfo info, int index) =>
        Sync.ReadDateTimeOffset(info, index);

    DateOnly ITypeDeserializer.ReadDateOnly(ISerdeInfo info, int index) =>
        Sync.ReadDateOnly(info, index);

    TimeOnly ITypeDeserializer.ReadTimeOnly(ISerdeInfo info, int index) =>
        Sync.ReadTimeOnly(info, index);

    void ITypeDeserializer.ReadBytes(ISerdeInfo info, int index, IBufferWriter<byte> writer) =>
        Sync.ReadBytes(info, index, writer);

    int ITypeDeserializer.ReadEnum(ISerdeInfo typeInfo, int index, ISerdeInfo fieldInfo) =>
        Sync.ReadEnum(typeInfo, index, fieldInfo);

    void ITypeDeserializer.End(ISerdeInfo info) => Sync.End(info);
}
#endif
