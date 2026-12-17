using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text;
using Serde.Json;
using Xunit;

namespace Serde.Test;

/// <summary>
/// Deserializing from <see cref="ReadOnlyMemory{T}"/> inputs that don't start at the beginning of
/// an array, or that aren't backed by an array at all.
/// </summary>
public sealed partial class JsonMemoryInputTests
{
    [GenerateSerde]
    public partial record Sample(
        int Id,
        string Name,
        string Escaped,
        List<int> Values,
        Inner Nested
    );

    [GenerateSerde]
    public partial record Inner(double Score, bool Flag);

    // The escapes exercise the escape decoder, which reads by absolute position.
    private const string Json = """
        {"id":-12,"name":"plain","escaped":"a\"b\\c\u00e9d","values":[1,22,333],"nested":{"score":1.5,"flag":true}}
        """;

    private static readonly Sample Expected = new(
        -12,
        "plain",
        "a\"b\\céd",
        [1, 22, 333],
        new Inner(1.5, true)
    );

    private static void AssertExpected(Sample actual)
    {
        Assert.Equal(Expected with { Values = actual.Values }, actual);
        Assert.Equal(Expected.Values, actual.Values);
    }

    [Fact]
    public void SliceOfLargerArray()
    {
        // Garbage on both sides: reading before the start or past the end would fail.
        var bytes = Encoding.UTF8.GetBytes("garbage[" + Json + "]garbage");
        var start = "garbage[".Length;
        var memory = bytes.AsMemory(start, Encoding.UTF8.GetByteCount(Json));
        AssertExpected(
            JsonSerializer.Deserialize(memory, DeserializeProvider.GetDeserialize<Sample>())
        );
    }

    [Fact]
    public void TrailingDataInsideSliceIsRejected()
    {
        var bytes = Encoding.UTF8.GetBytes("xx" + Json + " 1xx");
        var memory = bytes.AsMemory(2, bytes.Length - 4);
        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize(memory, DeserializeProvider.GetDeserialize<Sample>())
        );
    }

    [Fact]
    public void MemoryManagerBacked()
    {
        using var manager = new ArrayMemoryManager(Encoding.UTF8.GetBytes(Json));
        AssertExpected(
            JsonSerializer.Deserialize(manager.Memory, DeserializeProvider.GetDeserialize<Sample>())
        );
    }

    /// <summary>
    /// A memory manager, so the memory isn't recognized as array-backed.
    /// </summary>
    private sealed class ArrayMemoryManager(byte[] array) : MemoryManager<byte>
    {
        public override Span<byte> GetSpan() => array;

        public override MemoryHandle Pin(int elementIndex = 0) => throw new NotSupportedException();

        public override void Unpin() { }

        protected override void Dispose(bool disposing) { }
    }
}
