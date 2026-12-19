#if NET11_0_OR_GREATER
using System;
using System.Threading.Tasks;

namespace Serde;

/// <summary>
/// The asynchronous counterpart of <see cref="IDeserialize{T}"/>. Types generated with
/// <see cref="GenerateDeserialize"/> or <see cref="GenerateSerde"/> implement both interfaces on
/// the same object, so an <see cref="IDeserializeProvider{T}"/> is all that's needed to find an
/// asynchronous implementation. Use <see cref="AsyncDeserializeProvider"/> to retrieve one.
/// </summary>
/// <remarks>
/// Implementations should avoid the <c>async</c> keyword when the work can complete synchronously.
/// Every <c>async</c> method pays a fixed cost on entry and exit, even when it never suspends, so
/// the preferred shape is a non-async method that returns a completed <see cref="ValueTask{T}"/>
/// on the fast path, and calls an <c>async</c> method only on the slow path.
/// </remarks>
public interface IAsyncDeserialize<T> : ISerdeInfoProvider
{
    ValueTask<T> DeserializeAsync(IAsyncDeserializer deserializer);

    ValueTask<T> DeserializeAsFieldAsync(
        IAsyncTypeDeserializer typeDeserializer,
        ISerdeInfo serdeInfo,
        int index
    )
    {
        // Fast path: when every step completes synchronously, no async state machine is needed.
        var startTask = typeDeserializer.ReadFieldStartAsync(serdeInfo, index);
        if (!startTask.IsCompletedSuccessfully)
        {
            return AwaitFieldStart(this, typeDeserializer, serdeInfo, index, startTask);
        }
        var deserializer = startTask.Result;
        var valueTask = DeserializeAsync(deserializer);
        if (!valueTask.IsCompletedSuccessfully)
        {
            return AwaitValue(typeDeserializer, serdeInfo, index, deserializer, valueTask);
        }
        var value = valueTask.Result;
        var endTask = typeDeserializer.ReadFieldEndAsync(serdeInfo, index, deserializer);
        if (!endTask.IsCompletedSuccessfully)
        {
            return AwaitFieldEnd(endTask, value);
        }
        return new ValueTask<T>(value);

        static async ValueTask<T> AwaitFieldStart(
            IAsyncDeserialize<T> self,
            IAsyncTypeDeserializer typeDeserializer,
            ISerdeInfo serdeInfo,
            int index,
            ValueTask<IAsyncDeserializer> startTask
        )
        {
            var deserializer = await startTask.ConfigureAwait(false);
            var value = await self.DeserializeAsync(deserializer).ConfigureAwait(false);
            await typeDeserializer
                .ReadFieldEndAsync(serdeInfo, index, deserializer)
                .ConfigureAwait(false);
            return value;
        }

        static async ValueTask<T> AwaitValue(
            IAsyncTypeDeserializer typeDeserializer,
            ISerdeInfo serdeInfo,
            int index,
            IAsyncDeserializer deserializer,
            ValueTask<T> valueTask
        )
        {
            var value = await valueTask.ConfigureAwait(false);
            await typeDeserializer
                .ReadFieldEndAsync(serdeInfo, index, deserializer)
                .ConfigureAwait(false);
            return value;
        }

        static async ValueTask<T> AwaitFieldEnd(ValueTask endTask, T value)
        {
            await endTask.ConfigureAwait(false);
            return value;
        }
    }
}

/// <summary>
/// Retrieves an <see cref="IAsyncDeserialize{T}"/> for a type through its
/// <see cref="IDeserializeProvider{T}"/>.
/// </summary>
public static class AsyncDeserializeProvider
{
    /// <summary>
    /// Returns the asynchronous implementation provided by <typeparamref name="TProvider"/>. If the
    /// provider only implements <see cref="IDeserialize{T}"/>, the result runs the synchronous
    /// implementation against the synchronous view of the deserializer.
    /// </summary>
    public static IAsyncDeserialize<T> GetAsyncDeserialize<T, TProvider>()
        where TProvider : IDeserializeProvider<T> => Cache<T, TProvider>.Instance;

    /// <inheritdoc cref="GetAsyncDeserialize{T, TProvider}" />
    public static IAsyncDeserialize<T> GetAsyncDeserialize<T>()
        where T : IDeserializeProvider<T> => Cache<T, T>.Instance;

    /// <summary>
    /// Returns <paramref name="deserialize"/> if it implements <see cref="IAsyncDeserialize{T}"/>.
    /// Otherwise, returns an adapter that runs the synchronous implementation against the
    /// synchronous view of the deserializer.
    /// </summary>
    public static IAsyncDeserialize<T> AsAsync<T>(IDeserialize<T> deserialize) =>
        deserialize as IAsyncDeserialize<T> ?? new SyncDeserializeAdapter<T>(deserialize);

    private static class Cache<T, TProvider>
        where TProvider : IDeserializeProvider<T>
    {
        public static readonly IAsyncDeserialize<T> Instance = AsAsync(TProvider.Instance);
    }
}

/// <summary>
/// Runs a synchronous <see cref="IDeserialize{T}"/> as an <see cref="IAsyncDeserialize{T}"/>. This
/// requires the deserializer to also implement the synchronous interfaces, which every
/// deserializer in Serde does.
/// </summary>
internal sealed class SyncDeserializeAdapter<T>(IDeserialize<T> underlying) : IAsyncDeserialize<T>
{
    public ISerdeInfo SerdeInfo => underlying.SerdeInfo;

    public ValueTask<T> DeserializeAsync(IAsyncDeserializer deserializer) =>
        new(underlying.Deserialize(AsSync(deserializer)));

    public ValueTask<T> DeserializeAsFieldAsync(
        IAsyncTypeDeserializer typeDeserializer,
        ISerdeInfo serdeInfo,
        int index
    ) => new(underlying.DeserializeAsField(AsSync(typeDeserializer), serdeInfo, index));

    private static IDeserializer AsSync(IAsyncDeserializer deserializer) =>
        deserializer as IDeserializer
        ?? throw new NotSupportedException(
            $"'{typeof(T)}' only has a synchronous deserialization implementation, and "
                + $"'{deserializer.GetType()}' does not implement {nameof(IDeserializer)}."
        );

    private static ITypeDeserializer AsSync(IAsyncTypeDeserializer typeDeserializer) =>
        typeDeserializer as ITypeDeserializer
        ?? throw new NotSupportedException(
            $"'{typeof(T)}' only has a synchronous deserialization implementation, and "
                + $"'{typeDeserializer.GetType()}' does not implement {nameof(ITypeDeserializer)}."
        );
}
#endif
