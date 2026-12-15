#if NET11_0_OR_GREATER
// Asynchronous deserialization for the built-in proxies. See IAsyncDeserialize<T> for why these
// avoid the 'async' keyword whenever the operation can complete synchronously.

using System;
using System.Threading.Tasks;

namespace Serde;

public sealed partial class BoolProxy : IAsyncDeserialize<bool>
{
    ValueTask<bool> IAsyncDeserialize<bool>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadBoolAsync();

    ValueTask<bool> IAsyncDeserialize<bool>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadBoolAsync(info, index);
}

public sealed partial class CharProxy : IAsyncDeserialize<char>
{
    ValueTask<char> IAsyncDeserialize<char>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadCharAsync();

    ValueTask<char> IAsyncDeserialize<char>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadCharAsync(info, index);
}

public sealed partial class U8Proxy : IAsyncDeserialize<byte>
{
    ValueTask<byte> IAsyncDeserialize<byte>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadU8Async();

    ValueTask<byte> IAsyncDeserialize<byte>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadU8Async(info, index);
}

public sealed partial class U16Proxy : IAsyncDeserialize<ushort>
{
    ValueTask<ushort> IAsyncDeserialize<ushort>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadU16Async();

    ValueTask<ushort> IAsyncDeserialize<ushort>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadU16Async(info, index);
}

public sealed partial class U32Proxy : IAsyncDeserialize<uint>
{
    ValueTask<uint> IAsyncDeserialize<uint>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadU32Async();

    ValueTask<uint> IAsyncDeserialize<uint>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadU32Async(info, index);
}

public sealed partial class U64Proxy : IAsyncDeserialize<ulong>
{
    ValueTask<ulong> IAsyncDeserialize<ulong>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadU64Async();

    ValueTask<ulong> IAsyncDeserialize<ulong>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadU64Async(info, index);
}

public sealed partial class U128Proxy : IAsyncDeserialize<UInt128>
{
    ValueTask<UInt128> IAsyncDeserialize<UInt128>.DeserializeAsync(
        IAsyncDeserializer deserializer
    ) => deserializer.ReadU128Async();

    ValueTask<UInt128> IAsyncDeserialize<UInt128>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadU128Async(info, index);
}

public sealed partial class I8Proxy : IAsyncDeserialize<sbyte>
{
    ValueTask<sbyte> IAsyncDeserialize<sbyte>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadI8Async();

    ValueTask<sbyte> IAsyncDeserialize<sbyte>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadI8Async(info, index);
}

public sealed partial class I16Proxy : IAsyncDeserialize<short>
{
    ValueTask<short> IAsyncDeserialize<short>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadI16Async();

    ValueTask<short> IAsyncDeserialize<short>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadI16Async(info, index);
}

public sealed partial class I32Proxy : IAsyncDeserialize<int>
{
    ValueTask<int> IAsyncDeserialize<int>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadI32Async();

    ValueTask<int> IAsyncDeserialize<int>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadI32Async(info, index);
}

public sealed partial class I64Proxy : IAsyncDeserialize<long>
{
    ValueTask<long> IAsyncDeserialize<long>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadI64Async();

    ValueTask<long> IAsyncDeserialize<long>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadI64Async(info, index);
}

public sealed partial class I128Proxy : IAsyncDeserialize<Int128>
{
    ValueTask<Int128> IAsyncDeserialize<Int128>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadI128Async();

    ValueTask<Int128> IAsyncDeserialize<Int128>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadI128Async(info, index);
}

public sealed partial class F16Proxy : IAsyncDeserialize<Half>
{
    ValueTask<Half> IAsyncDeserialize<Half>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadF16Async();

    ValueTask<Half> IAsyncDeserialize<Half>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadF16Async(info, index);
}

public sealed partial class F32Proxy : IAsyncDeserialize<float>
{
    ValueTask<float> IAsyncDeserialize<float>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadF32Async();

    ValueTask<float> IAsyncDeserialize<float>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadF32Async(info, index);
}

public sealed partial class F64Proxy : IAsyncDeserialize<double>
{
    ValueTask<double> IAsyncDeserialize<double>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadF64Async();

    ValueTask<double> IAsyncDeserialize<double>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadF64Async(info, index);
}

public sealed partial class DecimalProxy : IAsyncDeserialize<decimal>
{
    ValueTask<decimal> IAsyncDeserialize<decimal>.DeserializeAsync(
        IAsyncDeserializer deserializer
    ) => deserializer.ReadDecimalAsync();

    ValueTask<decimal> IAsyncDeserialize<decimal>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadDecimalAsync(info, index);
}

public sealed partial class StringProxy : IAsyncDeserialize<string>
{
    ValueTask<string> IAsyncDeserialize<string>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        deserializer.ReadStringAsync();

    ValueTask<string> IAsyncDeserialize<string>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadStringAsync(info, index);
}

public sealed partial class DateTimeProxy : IAsyncDeserialize<DateTime>
{
    ValueTask<DateTime> IAsyncDeserialize<DateTime>.DeserializeAsync(
        IAsyncDeserializer deserializer
    ) => deserializer.ReadDateTimeAsync();

    ValueTask<DateTime> IAsyncDeserialize<DateTime>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadDateTimeAsync(info, index);
}

public sealed partial class DateTimeOffsetProxy : IAsyncDeserialize<DateTimeOffset>
{
    ValueTask<DateTimeOffset> IAsyncDeserialize<DateTimeOffset>.DeserializeAsync(
        IAsyncDeserializer deserializer
    ) => deserializer.ReadDateTimeOffsetAsync();

    ValueTask<DateTimeOffset> IAsyncDeserialize<DateTimeOffset>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadDateTimeOffsetAsync(info, index);
}

public sealed partial class DateOnlyProxy : IAsyncDeserialize<DateOnly>
{
    ValueTask<DateOnly> IAsyncDeserialize<DateOnly>.DeserializeAsync(
        IAsyncDeserializer deserializer
    ) => deserializer.ReadDateOnlyAsync();

    ValueTask<DateOnly> IAsyncDeserialize<DateOnly>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadDateOnlyAsync(info, index);
}

public sealed partial class TimeOnlyProxy : IAsyncDeserialize<TimeOnly>
{
    ValueTask<TimeOnly> IAsyncDeserialize<TimeOnly>.DeserializeAsync(
        IAsyncDeserializer deserializer
    ) => deserializer.ReadTimeOnlyAsync();

    ValueTask<TimeOnly> IAsyncDeserialize<TimeOnly>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadTimeOnlyAsync(info, index);
}

public sealed partial class GuidProxy : IAsyncDeserialize<Guid>
{
    ValueTask<Guid> IAsyncDeserialize<Guid>.DeserializeAsync(IAsyncDeserializer deserializer) =>
        Parse(deserializer.ReadStringAsync());

    ValueTask<Guid> IAsyncDeserialize<Guid>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => Parse(deserializer.ReadStringAsync(info, index));

    private static ValueTask<Guid> Parse(ValueTask<string> stringTask)
    {
        if (stringTask.IsCompletedSuccessfully)
        {
            return new(Guid.Parse(stringTask.Result));
        }
        return AwaitAndParse(stringTask);

        static async ValueTask<Guid> AwaitAndParse(ValueTask<string> stringTask) =>
            Guid.Parse(await stringTask.ConfigureAwait(false));
    }
}

public sealed partial class ByteArrayProxy : IAsyncDeserialize<byte[]>
{
    ValueTask<byte[]> IAsyncDeserialize<byte[]>.DeserializeAsync(IAsyncDeserializer deserializer)
    {
        var (bufferWriter, owned) = BorrowBufferWriter();
        ValueTask readTask;
        try
        {
            readTask = deserializer.ReadBytesAsync(bufferWriter);
        }
        catch
        {
            if (owned)
            {
                ReturnBufferWriter(bufferWriter);
            }
            throw;
        }
        return CompleteRead(readTask, bufferWriter, owned);
    }

    ValueTask<byte[]> IAsyncDeserialize<byte[]>.DeserializeAsFieldAsync(
        IAsyncTypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    )
    {
        var (bufferWriter, owned) = BorrowBufferWriter();
        ValueTask readTask;
        try
        {
            readTask = deserializer.ReadBytesAsync(info, index, bufferWriter);
        }
        catch
        {
            if (owned)
            {
                ReturnBufferWriter(bufferWriter);
            }
            throw;
        }
        return CompleteRead(readTask, bufferWriter, owned);
    }

    private ValueTask<byte[]> CompleteRead(ValueTask readTask, ArrayWriter bufferWriter, bool owned)
    {
        if (!readTask.IsCompletedSuccessfully)
        {
            return AwaitRead(readTask, bufferWriter, owned);
        }
        var result = bufferWriter.GetArray();
        if (owned)
        {
            ReturnBufferWriter(bufferWriter);
        }
        return new(result);
    }

    private async ValueTask<byte[]> AwaitRead(
        ValueTask readTask,
        ArrayWriter bufferWriter,
        bool owned
    )
    {
        try
        {
            await readTask.ConfigureAwait(false);
            return bufferWriter.GetArray();
        }
        finally
        {
            if (owned)
            {
                ReturnBufferWriter(bufferWriter);
            }
        }
    }
}

public static partial class NullableProxy
{
    public sealed partial class De<T, TProvider> : IAsyncDeserialize<T?>
    {
        private readonly IAsyncDeserialize<T> _asyncProxy =
            AsyncDeserializeProvider.GetAsyncDeserialize<T, TProvider>();

        ValueTask<T?> IAsyncDeserialize<T?>.DeserializeAsync(IAsyncDeserializer deserializer)
        {
            var nullTask = deserializer.TryReadNullAsync();
            if (!nullTask.IsCompletedSuccessfully)
            {
                return AwaitNull(nullTask, deserializer);
            }
            if (nullTask.Result)
            {
                return new((T?)null);
            }
            return ReadNotNull(deserializer);
        }

        ValueTask<T?> IAsyncDeserialize<T?>.DeserializeAsFieldAsync(
            IAsyncTypeDeserializer typeDeserializer,
            ISerdeInfo serdeInfo,
            int index
        )
        {
            var startTask = typeDeserializer.ReadFieldStartAsync(serdeInfo, index);
            if (!startTask.IsCompletedSuccessfully)
            {
                return AwaitAsField(typeDeserializer, serdeInfo, index, startTask);
            }
            var deserializer = startTask.Result;
            var valueTask = ((IAsyncDeserialize<T?>)this).DeserializeAsync(deserializer);
            if (!valueTask.IsCompletedSuccessfully)
            {
                return AwaitValueThenEnd(
                    typeDeserializer,
                    serdeInfo,
                    index,
                    deserializer,
                    valueTask
                );
            }
            var value = valueTask.Result;
            var endTask = typeDeserializer.ReadFieldEndAsync(serdeInfo, index, deserializer);
            if (!endTask.IsCompletedSuccessfully)
            {
                return AwaitEnd(endTask, value);
            }
            return new(value);
        }

        private ValueTask<T?> ReadNotNull(IAsyncDeserializer deserializer)
        {
            var valueTask = _asyncProxy.DeserializeAsync(deserializer);
            if (valueTask.IsCompletedSuccessfully)
            {
                return new(valueTask.Result);
            }
            return AwaitValue(valueTask);

            static async ValueTask<T?> AwaitValue(ValueTask<T> valueTask) =>
                await valueTask.ConfigureAwait(false);
        }

        private async ValueTask<T?> AwaitNull(
            ValueTask<bool> nullTask,
            IAsyncDeserializer deserializer
        )
        {
            if (await nullTask.ConfigureAwait(false))
            {
                return null;
            }
            return await _asyncProxy.DeserializeAsync(deserializer).ConfigureAwait(false);
        }

        private async ValueTask<T?> AwaitAsField(
            IAsyncTypeDeserializer typeDeserializer,
            ISerdeInfo serdeInfo,
            int index,
            ValueTask<IAsyncDeserializer> startTask
        )
        {
            var deserializer = await startTask.ConfigureAwait(false);
            var value = await ((IAsyncDeserialize<T?>)this)
                .DeserializeAsync(deserializer)
                .ConfigureAwait(false);
            await typeDeserializer
                .ReadFieldEndAsync(serdeInfo, index, deserializer)
                .ConfigureAwait(false);
            return value;
        }

        private static async ValueTask<T?> AwaitValueThenEnd(
            IAsyncTypeDeserializer typeDeserializer,
            ISerdeInfo serdeInfo,
            int index,
            IAsyncDeserializer deserializer,
            ValueTask<T?> valueTask
        )
        {
            var value = await valueTask.ConfigureAwait(false);
            await typeDeserializer
                .ReadFieldEndAsync(serdeInfo, index, deserializer)
                .ConfigureAwait(false);
            return value;
        }

        private static async ValueTask<T?> AwaitEnd(ValueTask endTask, T? value)
        {
            await endTask.ConfigureAwait(false);
            return value;
        }
    }
}

public static partial class NullableRefProxy
{
    public sealed partial class De<T, TProvider> : IAsyncDeserialize<T?>
    {
        private readonly IAsyncDeserialize<T> _asyncDe =
            AsyncDeserializeProvider.GetAsyncDeserialize<T, TProvider>();

        ValueTask<T?> IAsyncDeserialize<T?>.DeserializeAsync(IAsyncDeserializer deserializer) =>
            deserializer.ReadNullableRefAsync(_asyncDe);
    }
}

public abstract partial class DeListBase<TSelf, T, TList, TFixBuilder, TVarBuilder, TProvider>
    : IAsyncDeserialize<TList>
{
    private readonly IAsyncDeserialize<T> _asyncDe = AsyncDeserializeProvider.GetAsyncDeserialize<
        T,
        TProvider
    >();

    // One async frame per collection. Elements complete synchronously on the fast path, so
    // awaiting them only costs a completion check.
    async ValueTask<TList> IAsyncDeserialize<TList>.DeserializeAsync(
        IAsyncDeserializer deserializer
    )
    {
        var info = SerdeInfo;
        var deCollection = await deserializer.ReadTypeAsync(info).ConfigureAwait(false);
        if (deCollection.SizeOpt is int size)
        {
            var builder = GetFixBuilder(size);
            for (int i = 0; i < size; i++)
            {
                FixAdd(
                    builder,
                    await _asyncDe
                        .DeserializeAsFieldAsync(deCollection, info, i)
                        .ConfigureAwait(false)
                );
            }
            await deCollection.EndAsync(info).ConfigureAwait(false);
            return FromFix(builder);
        }
        else
        {
            var builder = GetVarBuilder();
            int index;
            while (true)
            {
                index = await deCollection.TryReadIndexAsync(info).ConfigureAwait(false);
                if (index == ITypeDeserializer.EndOfType)
                {
                    break;
                }

                VarAdd(
                    builder,
                    await _asyncDe
                        .DeserializeAsFieldAsync(deCollection, info, index)
                        .ConfigureAwait(false)
                );
            }
            await deCollection.EndAsync(info).ConfigureAwait(false);
            return FromVar(builder);
        }
    }
}

public abstract partial class DeDictBase<
    TSelf,
    TKey,
    TValue,
    TDict,
    TBuilder,
    TKProvider,
    TVProvider
> : IAsyncDeserialize<TDict>
{
    private readonly IAsyncDeserialize<TKey> _asyncKeyDe =
        AsyncDeserializeProvider.GetAsyncDeserialize<TKey, TKProvider>();
    private readonly IAsyncDeserialize<TValue> _asyncValueDe =
        AsyncDeserializeProvider.GetAsyncDeserialize<TValue, TVProvider>();

    async ValueTask<TDict> IAsyncDeserialize<TDict>.DeserializeAsync(
        IAsyncDeserializer deserializer
    )
    {
        var typeInfo = SerdeInfo;
        var deCollection = await deserializer.ReadTypeAsync(typeInfo).ConfigureAwait(false);
        var sizeOpt = deCollection.SizeOpt;
        TBuilder builder = GetBuilder(sizeOpt);
        int index;
        while (true)
        {
            index = await deCollection.TryReadIndexAsync(typeInfo).ConfigureAwait(false);
            if (index == ITypeDeserializer.EndOfType)
            {
                break;
            }

            var key = await _asyncKeyDe
                .DeserializeAsFieldAsync(deCollection, typeInfo, index)
                .ConfigureAwait(false);
            index = await deCollection.TryReadIndexAsync(typeInfo).ConfigureAwait(false);
            if (index == ITypeDeserializer.EndOfType)
            {
                throw new DeserializeException("Expected value, but reached end of collection.");
            }
            var value = await _asyncValueDe
                .DeserializeAsFieldAsync(deCollection, typeInfo, index)
                .ConfigureAwait(false);
            Add(builder, key, value);
        }
        if (sizeOpt is int size && size != builder.Count)
        {
            throw new DeserializeException($"Expected {size} items, found {builder.Count}");
        }
        await deCollection.EndAsync(typeInfo).ConfigureAwait(false);
        return Create(builder);
    }
}
#endif
