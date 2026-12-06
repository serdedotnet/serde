using Serde;

namespace CaseHandoff;

public abstract partial record Request : IDeserializeProvider<Request>
{
    private Request() { }

    public string Jsonrpc { get; init; } = "2.0";
    public required int Id { get; init; }

    static IDeserialize<Request> IDeserializeProvider<Request>.Instance => RequestReader.Instance;

    public sealed partial record Hover(int Line) : Request
    {
        internal static Hover ReadAdjacent(ref RequestEnvelope envelope)
        {
            var (shared, body) = envelope.Finish<HoverPayload>(requirePayload: true);
            if (body.Line < 0)
                throw new DeserializeException("Hover requires a nonnegative line.");

            return new Hover(body.Line) { Jsonrpc = shared.Jsonrpc, Id = shared.Id };
        }

        [GenerateDeserialize]
        internal readonly partial record struct HoverPayload(int Line);
    }

    public sealed partial record Shutdown : Request
    {
        internal static Shutdown ReadAdjacent(ref RequestEnvelope envelope)
        {
            var (shared, _) = envelope.Finish<EmptyPayload>(requirePayload: false);
            return new Shutdown { Jsonrpc = shared.Jsonrpc, Id = shared.Id };
        }

        [GenerateDeserialize]
        internal readonly partial record struct EmptyPayload;
    }
}

internal readonly record struct SharedFields(string Jsonrpc, int Id);

[GenerateDeserialize]
internal readonly partial record struct RequestWithTail(Request Call, int Tail);

internal sealed class RequestReader : IDeserialize<Request>
{
    internal static readonly RequestReader Instance = new();

    public ISerdeInfo SerdeInfo => RequestEnvelope.Info;

    public Request Deserialize(IDeserializer input)
    {
        var envelope = new RequestEnvelope(input.ReadType(RequestEnvelope.Info));
        return envelope.ReadTag() switch
        {
            0 => Request.Hover.ReadAdjacent(ref envelope),
            1 => Request.Shutdown.ReadAdjacent(ref envelope),
            _ => throw new DeserializeException("Unknown method."),
        };
    }
}
