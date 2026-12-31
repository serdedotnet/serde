using System;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Serde.Json;
using Xunit;

namespace Serde.Test;

/// <summary>
/// JSON arrays don't carry a length, so arrays, lists and immutable arrays are read into a
/// per-thread scratch buffer that is reused between calls. These cover the ways that reuse could
/// go wrong.
/// </summary>
public sealed partial class JsonCollectionScratchTests
{
    [GenerateSerde]
    public partial record Leaf(string Name);

    [GenerateSerde]
    public partial record Lists(
        int[] Array,
        System.Collections.Generic.List<string> List,
        ImmutableArray<int> Immutable
    );

    /// <summary>
    /// Reads each element as an array of ints and returns its sum, so that reading an int[] with
    /// this proxy nests one int collection inside another.
    /// </summary>
    private sealed class SumOfArrayProxy : IDeserialize<int>, IDeserializeProvider<int>
    {
        public static IDeserialize<int> Instance { get; } = new SumOfArrayProxy();

        public ISerdeInfo SerdeInfo => ArrayProxy.De<int, I32Proxy>.Instance.SerdeInfo;

        public int Deserialize(IDeserializer deserializer) =>
            ArrayProxy.De<int, I32Proxy>.Instance.Deserialize(deserializer).Sum();
    }

    [Fact]
    public void NestedCollectionsOfTheSameElementType()
    {
        // Leave an int buffer cached on this thread, so the outer read below takes it.
        JsonSerializer.Deserialize<int[], ArrayProxy.De<int, I32Proxy>>("[0]");

        // While the outer int[] is being read, each inner one needs a buffer of its own.
        var sums = JsonSerializer.Deserialize<int[], ArrayProxy.De<int, SumOfArrayProxy>>(
            "[[1,2],[],[3,4,5],[" + string.Join(",", Enumerable.Repeat(1, 40)) + "]]"
        );

        Assert.Equal([3, 0, 12, 40], sums);
    }

    [Fact]
    public void ResultsDoNotShareTheBuffer()
    {
        var first = JsonSerializer.Deserialize<int[], ArrayProxy.De<int, I32Proxy>>("[1,2,3]");
        var second = JsonSerializer.Deserialize<int[], ArrayProxy.De<int, I32Proxy>>("[4,5]");

        Assert.Equal([1, 2, 3], first);
        Assert.Equal([4, 5], second);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(16)]
    [InlineData(17)]
    [InlineData(20_000)] // Larger than the buffer that is kept between calls.
    public void ArraysOfEverySize(int length)
    {
        var expected = Enumerable.Range(0, length).ToArray();
        var json = "[" + string.Join(",", expected) + "]";

        // Twice, so the second read reuses whatever the first one left cached.
        for (int i = 0; i < 2; i++)
        {
            var actual = JsonSerializer.Deserialize<int[], ArrayProxy.De<int, I32Proxy>>(json);
            Assert.Equal(expected, actual);
            Assert.Equal(length, actual.Length);
        }
    }

    [Fact]
    public void ListsAndImmutableArraysAreExactlySized()
    {
        var json = """{"array":[1,2,3],"list":["x","y","z","w","v"],"immutable":[7,8]}""";
        var lists = JsonSerializer.Deserialize<Lists>(json);

        Assert.Equal([1, 2, 3], lists.Array);
        Assert.Equal(["x", "y", "z", "w", "v"], lists.List);
        Assert.Equal(5, lists.List.Capacity);
        Assert.Equal([7, 8], lists.Immutable);
    }

    [Fact]
    public void BufferDoesNotKeepElementsAlive()
    {
        var weak = ReadAndDrop();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        Assert.False(weak.TryGetTarget(out _));

        static WeakReference<Leaf> ReadAndDrop()
        {
            var leaves = JsonSerializer.Deserialize<Leaf[], ArrayProxy.De<Leaf, Leaf>>(
                """[{"name":"only"}]"""
            );
            return new WeakReference<Leaf>(leaves[0]);
        }
    }

    [Fact]
    public void FailureMidArrayLeavesTheNextReadIntact()
    {
        Assert.ThrowsAny<Exception>(() =>
            JsonSerializer.Deserialize<int[], ArrayProxy.De<int, I32Proxy>>("[1,2,\"x\"]")
        );
        Assert.Equal(
            [9, 8],
            JsonSerializer.Deserialize<int[], ArrayProxy.De<int, I32Proxy>>("[9,8]")
        );
    }
}
