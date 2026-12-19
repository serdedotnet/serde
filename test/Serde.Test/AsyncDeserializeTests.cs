#if NET11_0_OR_GREATER
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Serde.Json;
using Xunit;

namespace Serde.Test;

public sealed partial class AsyncDeserializeTests
{
    private static MemoryStream Utf8Stream(string json) => new(Encoding.UTF8.GetBytes(json));

    /// <summary>
    /// Deserializes <paramref name="json"/> through the sync and async paths and checks that
    /// they agree, by serializing both results.
    /// </summary>
    private static async Task<T> AssertAsyncMatchesSync<T>(string json)
        where T : ISerializeProvider<T>, IDeserializeProvider<T>
    {
        var expected = JsonSerializer.Deserialize<T>(json);
        var actual = await JsonSerializer.DeserializeAsync<T>(Utf8Stream(json));
        Assert.Equal(JsonSerializer.Serialize(expected), JsonSerializer.Serialize(actual));
        return actual;
    }

    [GenerateSerde]
    public partial record Inner(int A, string B);

    [GenerateSerde]
    public partial struct InnerStruct
    {
        public int X;
    }

    [GenerateSerde]
    public enum Color
    {
        Red,
        Green,
        Blue,
    }

    [GenerateSerde(AsUnderlying = true)]
    public enum Priority
    {
        Low = 1,
        High = 10,
    }

    [GenerateSerde]
    public abstract partial record Shape
    {
        private Shape() { }

        public sealed record Circle(double Radius) : Shape;

        public sealed record Square(double Side) : Shape;
    }

    /// <summary>
    /// Covers every kind of member the generator handles: primitives, nested classes and structs,
    /// collections, dictionaries, nullables, enums (by name and by value), unions, tuples (which
    /// go through the sync adapter), and As= conversions.
    /// </summary>
    [GenerateSerde]
    public sealed partial record Everything
    {
        public required Inner Nested { get; init; }
        public required InnerStruct Struct { get; init; }
        public required List<Inner> Items { get; init; }
        public required Inner[] ItemArray { get; init; }
        public required Dictionary<string, int> Counts { get; init; }
        public required Dictionary<string, Inner> ByName { get; init; }
        public required ImmutableArray<int> Imm { get; init; }
        public required int[][] Jagged { get; init; }
        public int? MaybeInt { get; init; }
        public int? MissingInt { get; init; }
        public Inner? MaybeInner { get; init; }
        public string? MaybeString { get; init; }
        public InnerStruct? MaybeStruct { get; init; }
        public required Color Color { get; init; }
        public required Priority Priority { get; init; }
        public required Shape Shape { get; init; }
        public required (int, string) Pair { get; init; }
        public required byte[] Bytes { get; init; }
        public required Guid Id { get; init; }
        public required DateTimeOffset When { get; init; }
        public required DateOnly Day { get; init; }
        public required TimeOnly Time { get; init; }
        public required decimal Price { get; init; }
        public required Half Small { get; init; }
        public required UInt128 Big { get; init; }
        public required char Letter { get; init; }
        public required AsTests.StringId StringId { get; init; }
        public required AsTests.PointWrapper Point { get; init; }
        public required AsTests.TupleWrapper TupleWrapper { get; init; }
    }

    private const string EverythingJson = """
        {
          "nested": { "a": 1, "b": "one" },
          "struct": { "x": 2 },
          "items": [ { "a": 3, "b": "three" }, { "a": 4, "b": "four" } ],
          "itemArray": [ { "a": 5, "b": "five" } ],
          "counts": { "x": 1, "y": 2 },
          "byName": { "first": { "a": 6, "b": "six" } },
          "imm": [ 7, 8, 9 ],
          "jagged": [ [ 1 ], [ 2, 3 ], [] ],
          "maybeInt": 10,
          "missingInt": null,
          "maybeInner": null,
          "maybeString": "present",
          "maybeStruct": { "x": 11 },
          "color": "green",
          "priority": 10,
          "shape": { "Circle": { "radius": 1.5 } },
          "pair": [ 12, "twelve" ],
          "bytes": "AQID",
          "id": "6f9619ff-8b86-d011-b42d-00cf4fc964ff",
          "when": "2024-02-03T04:05:06+01:00",
          "day": "2024-02-03",
          "time": "04:05:06",
          "price": 12.5,
          "small": 0.5,
          "big": 340282366920938463463374607431768211455,
          "letter": "z",
          "stringId": "sid",
          "point": { "x": 13, "y": 14 },
          "tupleWrapper": [ 15, "fifteen" ]
        }
        """;

    [Fact]
    public async Task EverythingMatchesSync()
    {
        var result = await AssertAsyncMatchesSync<Everything>(EverythingJson);
        // Spot-check a few values so a shared bug in both paths doesn't go unnoticed.
        Assert.Equal(new Inner(1, "one"), result.Nested);
        Assert.Equal(4, result.Items[1].A);
        Assert.Equal(new Inner(6, "six"), result.ByName["first"]);
        Assert.Null(result.MissingInt);
        Assert.Equal(11, result.MaybeStruct?.X);
        Assert.Equal(Color.Green, result.Color);
        Assert.Equal(Priority.High, result.Priority);
        Assert.Equal(new Shape.Circle(1.5), result.Shape);
        Assert.Equal((12, "twelve"), result.Pair);
        Assert.Equal(new byte[] { 1, 2, 3 }, result.Bytes);
        Assert.Equal(UInt128.MaxValue, result.Big);
        Assert.Equal(new AsTests.TupleWrapper(15, "fifteen"), result.TupleWrapper);
    }

    [Fact]
    public async Task AllInOneSample()
    {
        var actual = await JsonSerializer.DeserializeAsync<AllInOne>(
            Utf8Stream(AllInOne.SampleSerialized)
        );
        Assert.Equal(AllInOne.Sample, actual);
    }

    [Fact]
    public async Task UnionCases()
    {
        Assert.Equal(
            new Shape.Square(2),
            await AssertAsyncMatchesSync<Shape>("""{"Square":{"side":2}}""")
        );
        await Assert.ThrowsAsync<DeserializeException>(async () =>
            await JsonSerializer.DeserializeAsync<Shape>(Utf8Stream("""{"Triangle":{}}"""))
        );
    }

    [Fact]
    public void GeneratedTypesImplementAsyncDirectly()
    {
        // Generated deserializers implement IAsyncDeserialize on the same object, so no adapter
        // is involved.
        Assert.Same(
            DeserializeProvider.GetDeserialize<Everything>(),
            AsyncDeserializeProvider.GetAsyncDeserialize<Everything>()
        );
        Assert.Same(
            DeserializeProvider.GetDeserialize<Shape>(),
            AsyncDeserializeProvider.GetAsyncDeserialize<Shape>()
        );
        Assert.Same(
            DeserializeProvider.GetDeserialize<Color, ColorProxy>(),
            AsyncDeserializeProvider.GetAsyncDeserialize<Color, ColorProxy>()
        );
        Assert.Same(
            DeserializeProvider.GetDeserialize<AsTests.StringId>(),
            AsyncDeserializeProvider.GetAsyncDeserialize<AsTests.StringId>()
        );
    }

    /// <summary>
    /// Deserializes through <see cref="YieldingDeserializer"/>, which makes every operation
    /// complete asynchronously. This runs the slow paths that in-memory JSON never reaches.
    /// </summary>
    private static IEnumerable<YieldPolicy> YieldPolicies()
    {
        foreach (var period in new[] { 1, 2, 3, 5 })
        {
            for (int offset = 0; offset < period; offset++)
            {
                yield return new YieldPolicy(period, offset);
            }
        }
    }

    [Fact]
    public async Task SlowPathsMatchSync()
    {
        var expected = JsonSerializer.Serialize(
            JsonSerializer.Deserialize<Everything>(EverythingJson)
        );
        foreach (var policy in YieldPolicies())
        {
            var actual = await DeserializeYielding<Everything>(EverythingJson, policy);
            Assert.True(
                expected == JsonSerializer.Serialize(actual),
                $"Everything mismatch with yield policy {policy}"
            );
            Assert.Equal(
                AllInOne.Sample,
                await DeserializeYielding<AllInOne>(AllInOne.SampleSerialized, policy)
            );
            Assert.Equal(
                new Shape.Square(3),
                await DeserializeYielding<Shape>("""{"Square":{"side":3}}""", policy)
            );
            Assert.Equal(
                new Lenient(5),
                await DeserializeYielding<Lenient>("""{"skip":[1,{"a":2}],"a":5}""", policy)
            );
        }
    }

    [Fact]
    public async Task SlowPathErrorsPropagate()
    {
        foreach (var policy in YieldPolicies())
        {
            await Assert.ThrowsAsync<DeserializeException>(async () =>
                await DeserializeYielding<Strict>("""{"a":1,"b":2}""", policy)
            );
            await Assert.ThrowsAsync<UnassignedMemberException>(async () =>
                await DeserializeYielding<Inner>("""{"a":1}""", policy)
            );
        }
    }

    /// <summary>
    /// Deserializes <paramref name="json"/> through the sync path, the async path, and the async
    /// path with every <see cref="YieldPolicy"/>, and checks that they all produce an equal value
    /// or all throw the same exception.
    /// </summary>
    private static async Task AssertSameOutcome<T>(string json)
        where T : IDeserializeProvider<T>
    {
        T? expected = default;
        Exception? expectedException = null;
        try
        {
            expected = JsonSerializer.Deserialize<T>(json);
        }
        catch (Exception e)
        {
            expectedException = e;
        }

        await Check(() => JsonSerializer.DeserializeAsync<T>(Utf8Stream(json)), "async");
        foreach (var policy in YieldPolicies())
        {
            await Check(
                () => new ValueTask<T>(DeserializeYielding<T>(json, policy)),
                $"yield policy {policy}"
            );
        }

        async Task Check(Func<ValueTask<T>> deserialize, string description)
        {
            try
            {
                var actual = await deserialize();
                Assert.True(
                    expectedException is null,
                    $"{json}: sync threw {expectedException?.GetType().Name} but {description} returned"
                );
                Assert.Equal(expected, actual);
            }
            catch (Exception e) when (e is not Xunit.Sdk.XunitException)
            {
                Assert.True(
                    expectedException is not null,
                    $"{json}: {description} threw {e.GetType().Name}: {e.Message}"
                );
                Assert.Equal(expectedException!.GetType(), e.GetType());
                Assert.Equal(expectedException.Message, e.Message);
            }
        }
    }

    private static Task<T> DeserializeYielding<T>(string json, YieldPolicy policy)
        where T : IDeserializeProvider<T> =>
        DeserializeYielding<T>(json, policy, AsyncDeserializeProvider.GetAsyncDeserialize<T>());

    private static async Task<T> DeserializeYielding<T>(
        string json,
        YieldPolicy policy,
        IAsyncDeserialize<T> inner
    ) =>
        await JsonSerializer.DeserializeAsync(Utf8Stream(json), new YieldingRoot<T>(inner, policy));

    [Fact]
    public async Task AdjacentlyTaggedUnionsMatchSync()
    {
        Assert.Same(
            DeserializeProvider.GetDeserialize<AdjacentlyTaggedUnionTests.Request>(),
            AsyncDeserializeProvider.GetAsyncDeserialize<AdjacentlyTaggedUnionTests.Request>()
        );

        // Successful inputs, then every error case covered by AdjacentlyTaggedUnionTests.
        string[] requests =
        [
            """{"jsonrpc":"2.0","id":1,"method":"textDocument/hover","params":{"uri":"file:///a.cs","line":3}}""",
            """{"jsonrpc":"2.0","method":"textDocument/hover","id":5,"params":{"uri":"u","line":1}}""",
            """{ "method" : "textDocument/hover", "extra": [1, {"x": "}"}], "params" : { "uri" : "a\"b", "line" : 2 } }""",
            """{"jsonrpc":"2.0","id":1,"method":"shutdown"}""",
            """{"jsonrpc":"2.0","id":1,"method":"shutdown","params":{}}""",
            """{"method":"shutdown"}""",
            """{"id":1,"id":2,"method":"shutdown"}""",
            """{"method":"initialize","params":{"processId":1,"rootUri":null}}""",
            """{"params":{"processId":1,"rootUri":null},"id":3,"method":"initialize"}""",
            """{"jsonrpc":"2.0","id":1}""",
            """{"jsonrpc":"2.0","method":"textDocument/hover"}""",
            """{"method":"nope","params":{}}""",
            """{"method":"shutdown","method":"shutdown"}""",
            """{"method":"shutdown","params":{},"params":{}}""",
        ];
        foreach (var json in requests)
        {
            await AssertSameOutcome<AdjacentlyTaggedUnionTests.Request>(json);
        }

        string[] requiredRequests =
        [
            """{"kind":"value","data":{"number":4,"label":"v"},"version":"2.0","id":0}""",
            """{"kind":"value","data":{"number":4,"label":"v"}}""",
            """{"kind":"value","data":{"number":4},"id":0}""",
            """{"kind":"empty\"case","id":0}""",
        ];
        foreach (var json in requiredRequests)
        {
            await AssertSameOutcome<AdjacentlyTaggedUnionTests.RequiredRequest>(json);
        }

        await AssertSameOutcome<AdjacentlyTaggedUnionTests.WithSkipped>(
            """{"computed":9,"note":"n","t":"A","c":{"x":1}}"""
        );
    }

    [GenerateSerde]
    public partial record Lenient(int A);

    [Fact]
    public async Task UnknownMembersAreSkipped()
    {
        var result = await AssertAsyncMatchesSync<Lenient>(
            """{"extra":{"deep":[1,2,{"x":null}]},"a":1,"more":"x"}"""
        );
        Assert.Equal(1, result.A);
    }

    [GenerateSerde]
    [SerdeTypeOptions(DenyUnknownMembers = true)]
    public partial record Strict(int A);

    [Fact]
    public async Task DenyUnknownMembersThrows()
    {
        var ex = await Assert.ThrowsAsync<DeserializeException>(async () =>
            await JsonSerializer.DeserializeAsync<Strict>(Utf8Stream("""{"a":1,"b":2}"""))
        );
        Assert.Contains("b", ex.Message);
    }

    [Fact]
    public async Task MissingRequiredMemberThrowsSameExceptionAsSync()
    {
        const string json = """{"a":1}""";
        var syncEx = Assert.ThrowsAny<Exception>(() => JsonSerializer.Deserialize<Inner>(json));
        var asyncEx = await Assert.ThrowsAnyAsync<Exception>(async () =>
            await JsonSerializer.DeserializeAsync<Inner>(Utf8Stream(json))
        );
        Assert.IsType<UnassignedMemberException>(syncEx);
        Assert.Equal(syncEx.GetType(), asyncEx.GetType());
        Assert.Equal(syncEx.Message, asyncEx.Message);
    }

    [Fact]
    public async Task InvalidJsonThrowsSameExceptionAsSync()
    {
        const string json = """{"a":1,"b":}""";
        var syncEx = Assert.ThrowsAny<Exception>(() => JsonSerializer.Deserialize<Inner>(json));
        var asyncEx = await Assert.ThrowsAnyAsync<Exception>(async () =>
            await JsonSerializer.DeserializeAsync<Inner>(Utf8Stream(json))
        );
        Assert.Equal(syncEx.GetType(), asyncEx.GetType());
        Assert.Equal(syncEx.Message, asyncEx.Message);
    }

    [Fact]
    public async Task TrailingDataThrows()
    {
        await Assert.ThrowsAsync<JsonException>(async () =>
            await JsonSerializer.DeserializeAsync<Inner>(Utf8Stream("""{"a":1,"b":"x"} {}"""))
        );
    }

    [Fact]
    public async Task TopLevelCollectionsAndPrimitives()
    {
        Assert.Equal(
            [1, 2, 3],
            await JsonSerializer.DeserializeAsync<List<int>, ListProxy.De<int, I32Proxy>>(
                Utf8Stream("[1,2,3]")
            )
        );
        Assert.Equal(
            "hello",
            await JsonSerializer.DeserializeAsync<string, StringProxy>(Utf8Stream("\"hello\""))
        );
        Assert.Null(
            await JsonSerializer.DeserializeAsync<int?, NullableProxy.De<int, I32Proxy>>(
                Utf8Stream("null")
            )
        );
        var dict = await JsonSerializer.DeserializeAsync<
            Dictionary<string, Inner>,
            DictProxy.De<string, Inner, StringProxy, Inner>
        >(Utf8Stream("""{"k":{"a":1,"b":"v"}}"""));
        Assert.Equal(new Inner(1, "v"), dict["k"]);
    }

    /// <summary>
    /// A hand-written, sync-only deserializer. The async path runs it through the sync adapter.
    /// </summary>
    private sealed class SyncOnlyIntPairDeserialize : IDeserialize<(int, int)>
    {
        public ISerdeInfo SerdeInfo => I32Proxy.SerdeInfo;

        public (int, int) Deserialize(IDeserializer deserializer)
        {
            var value = deserializer.ReadI32();
            return (value, value * 2);
        }
    }

    [Fact]
    public async Task SyncOnlyDeserializerUsesAdapter()
    {
        var syncOnly = new SyncOnlyIntPairDeserialize();
        var asyncDe = AsyncDeserializeProvider.AsAsync(syncOnly);
        Assert.NotSame(syncOnly, asyncDe);
        Assert.Equal((21, 42), await JsonSerializer.DeserializeAsync(Utf8Stream("21"), asyncDe));
    }

    [Fact]
    public async Task NonMemoryStreamIsCopied()
    {
        // A large payload read through a stream that returns small chunks exercises the
        // buffer-growth path.
        var items = new List<Inner>();
        for (int i = 0; i < 5000; i++)
        {
            items.Add(new Inner(i, "item " + i));
        }
        var json = JsonSerializer.Serialize<List<Inner>, ListProxy.Ser<Inner, Inner>>(items);
        Assert.True(json.Length > 64 * 1024);
        using var stream = new ChunkedStream(Encoding.UTF8.GetBytes(json), chunkSize: 1000);
        var result = await JsonSerializer.DeserializeAsync<List<Inner>, ListProxy.De<Inner, Inner>>(
            stream
        );
        Assert.Equal(items, result);
    }

    [Fact]
    public async Task MemoryStreamReadsFromCurrentPosition()
    {
        var bytes = Encoding.UTF8.GetBytes("""xxxxx{"a":1,"b":"x"}""");
        // An exposed buffer with a non-zero origin and position.
        using var stream = new MemoryStream(bytes, 2, bytes.Length - 2, false, true);
        stream.Position = 3;
        var result = await JsonSerializer.DeserializeAsync<Inner>(stream);
        Assert.Equal(new Inner(1, "x"), result);
        Assert.Equal(stream.Length, stream.Position);
    }

    [Fact]
    public async Task CancellationIsObserved()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        using var stream = new ChunkedStream(Encoding.UTF8.GetBytes("""{"a":1,"b":"x"}"""), 4);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
            await JsonSerializer.DeserializeAsync<Inner>(stream, cts.Token)
        );
    }

    /// <summary>
    /// A non-seekable stream that returns at most <c>chunkSize</c> bytes per read.
    /// </summary>
    private sealed class ChunkedStream(byte[] data, int chunkSize) : Stream
    {
        private int _position;

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count) =>
            Read(buffer.AsSpan(offset, count));

        public override int Read(Span<byte> buffer)
        {
            var n = Math.Min(Math.Min(buffer.Length, chunkSize), data.Length - _position);
            data.AsSpan(_position, n).CopyTo(buffer);
            _position += n;
            return n;
        }

        public override async ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default
        )
        {
            cancellationToken.ThrowIfCancellationRequested();
            // Complete asynchronously, like a real network stream.
            await Task.Yield();
            return Read(buffer.Span);
        }

        public override void Flush() { }

        public override long Seek(long offset, SeekOrigin origin) =>
            throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) =>
            throw new NotSupportedException();
    }
}
#endif
