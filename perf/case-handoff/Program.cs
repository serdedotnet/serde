using System.Text.Json;
using CaseHandoff;
using Serde;
using Serde.Cbor;
using CborConformanceMode = System.Formats.Cbor.CborConformanceMode;
using CborWriter = System.Formats.Cbor.CborWriter;
using Json = Serde.Json.JsonSerializer;

foreach (string format in new[] { "JSON", "CBOR" })
{
    Request.Hover ReadStandalone(string json) =>
        format == "JSON"
            ? Json.Deserialize<Request.Hover>(json)
            : CborSerializer.Deserialize<Request.Hover>(EncodeCbor(json));

    Request ReadRequest(string json) =>
        format == "JSON"
            ? Json.Deserialize<Request>(json)
            : CborSerializer.Deserialize<Request>(
                EncodeCbor(json).AsMemory(),
                RequestReader.Instance
            );

    RequestWithTail ReadNested(string json) =>
        format == "JSON"
            ? Json.Deserialize<RequestWithTail>(json)
            : CborSerializer.Deserialize<RequestWithTail>(EncodeCbor(json));

    var standalone = ReadStandalone("""{"jsonrpc":"v","line":3,"id":7}""");
    foreach (
        string fields in new[]
        {
            "\"jsonrpc\":\"v\",\"id\":7,\"method\":\"hover\",\"params\":{\"line\":3}",
            "\"method\":\"hover\",\"id\":7,\"params\":{\"line\":3},\"jsonrpc\":\"v\"",
            "\"method\":\"hover\",\"params\":{\"line\":3},\"id\":7,\"jsonrpc\":\"v\"",
        }
    )
    {
        var parsed = ReadRequest($"{{{fields}}}");
        if (parsed != standalone)
            throw new Exception($"Standalone/adjacent mismatch: {fields}");
    }

    var nested = ReadNested(
        """{"call":{"jsonrpc":"v","method":"hover","params":{"line":3},"id":7},"tail":42}"""
    );
    if (nested.Call != standalone || nested.Tail != 42)
        throw new Exception("Nested reader did not leave the following field intact.");

    var shutdown = ReadRequest("""{"method":"shutdown","id":0}""");
    if (shutdown != new Request.Shutdown { Id = 0 })
        throw new Exception("Failed to construct unit case or preserve explicit zero.");

    AssertThrows<UnassignedMemberException>(
        () => ReadRequest("""{"method":"hover","params":{"line":3}}"""),
        "missing required outer id"
    );
    AssertThrows<UnassignedMemberException>(
        () => ReadRequest("""{"method":"hover","id":0}"""),
        "missing required payload"
    );
    AssertThrows<DeserializeException>(
        () => ReadRequest("""{"params":{"line":3},"method":"hover","id":7}"""),
        "payload before tag"
    );
    AssertThrows<DeserializeException>(
        () => ReadRequest("""{"method":"hover","params":{"line":3},"id":7,"id":8}"""),
        "duplicate outer field"
    );
    AssertThrows<DeserializeException>(
        () => ReadRequest("""{"method":"hover","params":{"line":3},"method":"shutdown","id":7}"""),
        "duplicate discriminator"
    );
    AssertThrows<DeserializeException>(
        () => ReadRequest("""{"method":"unknown","id":7}"""),
        "unknown discriminator"
    );
    AssertThrows<UnassignedMemberException>(
        () => ReadRequest("""{"method":"hover","params":{},"id":7}"""),
        "missing required case field"
    );
    AssertThrows<DeserializeException>(
        () => ReadStandalone("""{"jsonrpc":"v","line":-1,"id":7}"""),
        "standalone case validation"
    );
    AssertThrows<DeserializeException>(
        () => ReadRequest("""{"method":"hover","params":{"line":-1},"id":7}"""),
        "adjacent case validation"
    );

    Console.WriteLine(
        $"{format}: standalone and adjacent reads share case validation; inherited fields work before/between/after; nested cursor, unit, required and error cases passed."
    );
}

static void AssertThrows<TException>(Action action, string scenario)
    where TException : Exception
{
    try
    {
        action();
    }
    catch (TException)
    {
        return;
    }
    throw new Exception($"Unexpectedly accepted {scenario}.");
}

static byte[] EncodeCbor(string json)
{
    using var document = JsonDocument.Parse(json);
    var writer = new CborWriter(CborConformanceMode.Lax);
    Write(document.RootElement);
    return writer.Encode();

    void Write(JsonElement value)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.String:
                writer.WriteTextString(value.GetString()!);
                break;
            case JsonValueKind.Number:
                writer.WriteInt32(value.GetInt32());
                break;
            case JsonValueKind.Object:
                writer.WriteStartMap(value.EnumerateObject().Count());
                foreach (JsonProperty property in value.EnumerateObject())
                {
                    writer.WriteTextString(property.Name);
                    Write(property.Value);
                }
                writer.WriteEndMap();
                break;
            default:
                throw new InvalidOperationException($"Unexpected fixture value {value.ValueKind}.");
        }
    }
}
