#if NET11_0_OR_GREATER
using System;
using System.Buffers;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Serde.Json
{
    partial class JsonSerializer
    {
        /// <summary>
        /// Deserialize a value from a stream of UTF-8 JSON.
        /// </summary>
        /// <remarks>
        /// The stream is currently read to the end before deserialization starts. The async
        /// deserialization path itself is used, so types with async implementations exercise it.
        /// </remarks>
        public static ValueTask<T> DeserializeAsync<T>(
            Stream utf8Json,
            CancellationToken cancellationToken = default
        )
            where T : IDeserializeProvider<T> =>
            DeserializeAsync(
                utf8Json,
                AsyncDeserializeProvider.GetAsyncDeserialize<T>(),
                cancellationToken
            );

        /// <inheritdoc cref="DeserializeAsync{T}(Stream, CancellationToken)" />
        public static ValueTask<T> DeserializeAsync<T, TProvider>(
            Stream utf8Json,
            CancellationToken cancellationToken = default
        )
            where TProvider : IDeserializeProvider<T> =>
            DeserializeAsync(
                utf8Json,
                AsyncDeserializeProvider.GetAsyncDeserialize<T, TProvider>(),
                cancellationToken
            );

        /// <inheritdoc cref="DeserializeAsync{T}(Stream, CancellationToken)" />
        public static ValueTask<T> DeserializeAsync<T>(
            Stream utf8Json,
            IAsyncDeserialize<T> deserialize,
            CancellationToken cancellationToken = default
        )
        {
            ArgumentNullException.ThrowIfNull(utf8Json);
            ArgumentNullException.ThrowIfNull(deserialize);
            cancellationToken.ThrowIfCancellationRequested();

            // Fast path: the bytes are already in memory, so use them without copying.
            if (utf8Json is MemoryStream memoryStream && memoryStream.TryGetBuffer(out var segment))
            {
                var position = (int)memoryStream.Position;
                var length = (int)memoryStream.Length;
                memoryStream.Position = length;
                return DeserializeBuffered(
                    segment.AsMemory(position, Math.Max(0, length - position)),
                    deserialize
                );
            }
            return ReadAndDeserializeAsync(utf8Json, deserialize, cancellationToken);
        }

        private static async ValueTask<T> ReadAndDeserializeAsync<T>(
            Stream utf8Json,
            IAsyncDeserialize<T> deserialize,
            CancellationToken cancellationToken
        )
        {
            var (bytes, rented) = await ReadToEndAsync(utf8Json, cancellationToken)
                .ConfigureAwait(false);
            try
            {
                return await DeserializeBuffered(bytes, deserialize).ConfigureAwait(false);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rented);
            }
        }

        private static ValueTask<T> DeserializeBuffered<T>(
            ReadOnlyMemory<byte> utf8Json,
            IAsyncDeserialize<T> deserialize
        )
        {
            CheckUtf8(utf8Json.Span, nameof(utf8Json));
            // Tail-call a single runtime-async method. A non-async method whose async calls are all
            // in tail position is bridged to an async caller for free, whereas calling the
            // runtime-async generated code from here directly would go through a thunk.
            return DeserializeAndFinish(deserialize, JsonDeserializer.FromUtf8_Unsafe(utf8Json));

            static async ValueTask<T> DeserializeAndFinish(
                IAsyncDeserialize<T> deserialize,
                JsonDeserializer<IO.MemoryReader> deserializer
            )
            {
                using (deserializer)
                {
                    var result = await deserialize
                        .DeserializeAsync(deserializer)
                        .ConfigureAwait(false);
                    deserializer.Eof();
                    return result;
                }
            }
        }

        /// <summary>
        /// Reads the rest of <paramref name="stream"/> into a rented array, which the caller must
        /// return.
        /// </summary>
        private static async ValueTask<(ReadOnlyMemory<byte> Bytes, byte[] Rented)> ReadToEndAsync(
            Stream stream,
            CancellationToken cancellationToken
        )
        {
            var initialSize = 16 * 1024;
            if (stream.CanSeek)
            {
                var remaining = stream.Length - stream.Position;
                if (remaining > 0 && remaining < Array.MaxLength)
                {
                    initialSize = (int)remaining + 1;
                }
            }

            var buffer = ArrayPool<byte>.Shared.Rent(initialSize);
            var written = 0;
            try
            {
                while (true)
                {
                    if (written == buffer.Length)
                    {
                        var larger = ArrayPool<byte>.Shared.Rent(checked(buffer.Length * 2));
                        buffer.AsSpan(0, written).CopyTo(larger);
                        ArrayPool<byte>.Shared.Return(buffer);
                        buffer = larger;
                    }
                    var read = await stream
                        .ReadAsync(buffer.AsMemory(written), cancellationToken)
                        .ConfigureAwait(false);
                    if (read == 0)
                    {
                        return (buffer.AsMemory(0, written), buffer);
                    }
                    written += read;
                }
            }
            catch
            {
                ArrayPool<byte>.Shared.Return(buffer);
                throw;
            }
        }
    }
}
#endif
