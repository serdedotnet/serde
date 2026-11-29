using System.Linq;
using Serde.Json;
using Xunit;

namespace Serde.Test;

public partial class AdjacentlyTaggedUnionTests
{
    [GenerateSerde]
    [SerdeTypeOptions(Tag = "method", Content = "params")]
    public abstract partial record Request
    {
        public string Jsonrpc { get; init; } = "2.0";
        public int? Id { get; init; }

        private Request() { }

        [SerdeTypeOptions(Rename = "initialize")]
        public partial record Initialize(int ProcessId, string? RootUri) : Request;

        [SerdeTypeOptions(Rename = "textDocument/hover")]
        public partial record Hover(string Uri, int Line) : Request;

        [SerdeTypeOptions(Rename = "shutdown")]
        public partial record Shutdown() : Request;
    }

    [GenerateSerde]
    [SerdeTypeOptions(Tag = "t", Content = "c")]
    public abstract partial record WithSkipped
    {
        [SerdeMemberOptions(SkipSerialize = true)]
        public string? Incoming { get; init; }

        [SerdeMemberOptions(SkipDeserialize = true)]
        public int Computed { get; init; } = 7;
        public string? Note { get; init; }

        private WithSkipped() { }

        public partial record A(int X) : WithSkipped;
    }

    [Fact]
    public void Serialize()
    {
        Request req = new Request.Hover("file:///a.cs", 3) { Id = 1 };
        Assert.Equal(
            """{"jsonrpc":"2.0","id":1,"method":"textDocument/hover","params":{"uri":"file:///a.cs","line":3}}""",
            JsonSerializer.Serialize(req)
        );
    }

    [Fact]
    public void SerializeNoContent()
    {
        Request req = new Request.Shutdown() { Id = 2 };
        Assert.Equal(
            """{"jsonrpc":"2.0","id":2,"method":"shutdown"}""",
            JsonSerializer.Serialize(req)
        );
    }

    [Fact]
    public void SerializeNotification()
    {
        // Id is null, so it's skipped
        Request req = new Request.Shutdown();
        Assert.Equal("""{"jsonrpc":"2.0","method":"shutdown"}""", JsonSerializer.Serialize(req));
    }

    [Fact]
    public void Roundtrip()
    {
        Request req = new Request.Initialize(42, "file:///root") { Id = 7 };
        var json = JsonSerializer.Serialize(req);
        Assert.Equal(req, JsonSerializer.Deserialize<Request>(json));
    }

    [Fact]
    public void DeserializeTagFirst()
    {
        var json =
            """{"jsonrpc":"2.0","method":"textDocument/hover","id":5,"params":{"uri":"u","line":1}}""";
        Assert.Equal(
            new Request.Hover("u", 1) { Id = 5 },
            JsonSerializer.Deserialize<Request>(json)
        );
    }

    [Fact]
    public void DeserializeContentFirst()
    {
        // The tag must come before the content
        var e = Assert.Throws<DeserializeException>(() =>
            JsonSerializer.Deserialize<Request>(
                """{"params":{"processId":1,"rootUri":null},"id":3,"method":"initialize"}"""
            )
        );
        Assert.Equal("Expected 'method' before 'params' in type 'Request'.", e.Message);
    }

    [Fact]
    public void DeserializeSkipsUnknownMembers()
    {
        var json =
            """{ "method" : "textDocument/hover", "extra": [1, {"x": "}"}], "params" : { "uri" : "a\"b", "line" : 2 } }""";
        Assert.Equal(new Request.Hover("a\"b", 2), JsonSerializer.Deserialize<Request>(json));
    }

    [Fact]
    public void DeserializeNoContent()
    {
        Assert.Equal(
            new Request.Shutdown() { Id = 1 },
            JsonSerializer.Deserialize<Request>("""{"jsonrpc":"2.0","id":1,"method":"shutdown"}""")
        );
        Assert.Equal(
            new Request.Shutdown() { Id = 1 },
            JsonSerializer.Deserialize<Request>(
                """{"jsonrpc":"2.0","id":1,"method":"shutdown","params":{}}"""
            )
        );
    }

    [Fact]
    public void DeserializeDefaultsMissingMembers()
    {
        // jsonrpc keeps its initializer, id is null
        Assert.Equal(
            new Request.Shutdown(),
            JsonSerializer.Deserialize<Request>("""{"method":"shutdown"}""")
        );
    }

    [Fact]
    public void DeserializeMissingTag()
    {
        Assert.Throws<UnassignedMemberException>(() =>
            JsonSerializer.Deserialize<Request>("""{"jsonrpc":"2.0","id":1}""")
        );
    }

    [Fact]
    public void DeserializeMissingContent()
    {
        Assert.Throws<UnassignedMemberException>(() =>
            JsonSerializer.Deserialize<Request>(
                """{"jsonrpc":"2.0","method":"textDocument/hover"}"""
            )
        );
    }

    [Fact]
    public void DeserializeUnknownTag()
    {
        var e = Assert.Throws<DeserializeException>(() =>
            JsonSerializer.Deserialize<Request>("""{"method":"nope","params":{}}""")
        );
        Assert.Contains("nope", e.Message);
    }

    [Fact]
    public void DeserializeDuplicateTag()
    {
        Assert.Throws<DeserializeException>(() =>
            JsonSerializer.Deserialize<Request>("""{"method":"shutdown","method":"shutdown"}""")
        );
    }

    [Fact]
    public void Info()
    {
        var info = SerdeInfoProvider.GetSerializeInfo<Request>();
        Assert.Equal(InfoKind.CustomType, info.Kind);
        Assert.Equal(
            ["jsonrpc", "id", "method", "params"],
            Enumerable.Range(0, info.FieldCount).Select(info.GetFieldStringName)
        );
        Assert.True(info.IsFieldOptional(3));
    }

    [Fact]
    public void DeserializeSkippedMember()
    {
        // The skipped member is ignored, not read as the tag
        Assert.Equal(
            new WithSkipped.A(1) { Note = "n" },
            JsonSerializer.Deserialize<WithSkipped>(
                """{"computed":9,"note":"n","t":"A","c":{"x":1}}"""
            )
        );
    }

    [Fact]
    public void SerializeSkippedMember()
    {
        // The members after the skipped one, and the tag and content, keep their names
        WithSkipped value = new WithSkipped.A(1) { Incoming = "i", Note = "n" };
        Assert.Equal(
            """{"computed":7,"note":"n","t":"A","c":{"x":1}}""",
            JsonSerializer.Serialize(value)
        );
    }

    // Not a union: it has a public constructor and no nested cases, so Tag and Content
    // have no effect and its members belong to the derived type.
    [SerdeTypeOptions(Tag = "t", Content = "c")]
    public abstract record NonUnionBase
    {
        public int A { get; init; }
    }

    [GenerateSerde]
    public partial record DerivedFromNonUnion : NonUnionBase
    {
        public int B { get; init; }
    }

    [Fact]
    public void NonUnionBaseMembersAreSerialized()
    {
        var value = new DerivedFromNonUnion { A = 1, B = 2 };
        var json = JsonSerializer.Serialize(value);
        Assert.Equal("""{"b":2,"a":1}""", json);
        Assert.Equal(value, JsonSerializer.Deserialize<DerivedFromNonUnion>(json));
    }
}
