using System.Linq;
using Serde.Json;
using Xunit;

namespace Serde.Test;

public partial class AdjacentlyTaggedUnionTests
{
    [GenerateSerde]
    [SerdeTypeOptions(Tag = "method", Content = "params", AllowDuplicateKeys = true)]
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
    [SerdeTypeOptions(Tag = "kind", Content = "data")]
    public abstract partial record RequiredRequest
    {
        public required int Id { get; init; }
        public string Version { get; init; } = "1.0";

        private RequiredRequest() { }

        [SerdeTypeOptions(Rename = "value")]
        public partial record Value(int Number) : RequiredRequest
        {
            public required string Label { get; init; }
        }

        [SerdeTypeOptions(Rename = "empty\"case")]
        public partial record Empty() : RequiredRequest;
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
    public void DeserializeRequiredSharedMembers()
    {
        var parsed = JsonSerializer.Deserialize<RequiredRequest>(
            """{"kind":"value","data":{"number":4,"label":"v"},"version":"2.0","id":0}"""
        );

        Assert.Equal(
            new RequiredRequest.Value(4)
            {
                Id = 0,
                Label = "v",
                Version = "2.0",
            },
            parsed
        );
    }

    [Fact]
    public void DeserializeMissingRequiredSharedMember()
    {
        Assert.Throws<UnassignedMemberException>(() =>
            JsonSerializer.Deserialize<RequiredRequest>(
                """{"kind":"value","data":{"number":4,"label":"v"}}"""
            )
        );
    }

    [Fact]
    public void DeserializeMissingRequiredPayloadMember()
    {
        Assert.Throws<UnassignedMemberException>(() =>
            JsonSerializer.Deserialize<RequiredRequest>(
                """{"kind":"value","data":{"number":4},"id":0}"""
            )
        );
    }

    [Fact]
    public void RequiredSharedMemberCanBeSetForUnitCase()
    {
        RequiredRequest value = new RequiredRequest.Empty { Id = 0 };
        Assert.Equal(
            value,
            JsonSerializer.Deserialize<RequiredRequest>("""{"kind":"empty\"case","id":0}""")
        );
        Assert.Equal(
            value,
            JsonSerializer.Deserialize<RequiredRequest>(JsonSerializer.Serialize(value))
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
    public void DeserializeDuplicateContent()
    {
        Assert.Throws<DeserializeException>(() =>
            JsonSerializer.Deserialize<Request>("""{"method":"shutdown","params":{},"params":{}}""")
        );
    }

    [Fact]
    public void DeserializeDuplicateOrdinaryMemberWhenAllowed()
    {
        Assert.Equal(
            2,
            JsonSerializer.Deserialize<Request>("""{"id":1,"id":2,"method":"shutdown"}""")!.Id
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

#pragma warning disable SerdeExperimentalFieldInfo
    [Fact]
    public void ContentMetadataIdentifiesTheTagAndCases()
    {
        var info = SerdeInfoProvider.GetSerializeInfo<Request>();
        var content = info.GetFieldInfo(info.TryGetIndex("params"u8));
        foreach (var candidate in new[] { content, content.WithName("Renamed") })
        {
            var union = Assert.IsAssignableFrom<IAdjacentUnionSerdeInfo>(candidate);
            Assert.Equal(InfoKind.Union, union.Kind);
            Assert.Equal(UnionKind.Adjacent, union.UnionKind);
            Assert.Equal("method", union.TagName);
            int hover = union.TryGetIndex("textDocument/hover"u8);
            Assert.Equal("textDocument/hover", union.GetFieldStringName(hover));
            Assert.Equal("uri", union.CaseInfos[hover].GetFieldStringName(0));
        }
    }

    [Fact]
    public void TagLookupUsesTheContainingRecord()
    {
        var request = SerdeInfoProvider.GetDeserializeInfo<Request>();
        var union = Assert.IsAssignableFrom<IAdjacentUnionSerdeInfo>(request.GetFieldInfo(3));
        var other = SerdeInfo.MakeCustom(
            "Other",
            [],
            new SerdeInfo.FieldInfo[]
            {
                new(union.TagName, StringProxy.SerdeInfo),
                new("payload", union) { IsOptional = true },
                new("id", I32Proxy.SerdeInfo),
            }
        );
        var tag = System.Text.Encoding.UTF8.GetBytes(union.TagName);
        Assert.Equal(0, other.TryGetIndex(tag));
        Assert.Equal(2, request.TryGetIndex(tag));
        Assert.Same(request.GetFieldInfo(3), other.GetFieldInfo(other.TryGetIndex("payload"u8)));
        Assert.Equal(3, union.CaseInfos.Length);
    }
#pragma warning restore SerdeExperimentalFieldInfo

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
