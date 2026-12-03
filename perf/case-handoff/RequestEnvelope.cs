using System.Collections.Immutable;
using System.Reflection;
using Serde;

namespace CaseHandoff;

internal ref struct RequestEnvelope(ITypeDeserializer row)
{
    private const int JsonrpcSlot = 0;
    private const int IdSlot = 1;
    private const int MethodSlot = 2;
    private const int ParamsSlot = 3;
    private const int RequiredMask = (1 << IdSlot) | (1 << MethodSlot);

    private byte _seen;
    private string _jsonrpc = "2.0";
    private int _id;

    private static readonly ISerdeInfo TagInfo = SerdeInfo.MakeEnum(
        "Methods",
        [],
        I32Proxy.SerdeInfo,
        [("hover", null), ("shutdown", null)]
    );

    internal static readonly ISerdeInfo Info = SerdeInfo.MakeCustom(
        "Request",
        [],
        new SerdeInfo.FieldInfo[]
        {
            new("jsonrpc", StringProxy.SerdeInfo) { IsOptional = true },
            new("id", I32Proxy.SerdeInfo),
            new("method", TagInfo),
            new("params", new SelectedPayloadInfo(MethodSlot)) { IsOptional = true },
        }
    );

    internal int ReadTag() =>
        ReadNextBoundary() switch
        {
            MethodSlot => row.ReadEnum(Info, MethodSlot, TagInfo),
            ParamsSlot => throw ExpectedTagFirst(),
            _ => throw DeserializeException.UnassignedMember(_seen, (ulong)RequiredMask, Info),
        };

    internal (SharedFields Shared, T Payload) Finish<T>(bool requirePayload)
        where T : struct, IDeserializeProvider<T>
    {
        T payload = default;
        int next = ReadNextBoundary();
        if (next == ParamsSlot)
        {
            payload = row.ReadValue<T, T>(Info, ParamsSlot);
            next = ReadNextBoundary();
        }

        if (next != ITypeDeserializer.EndOfType)
            throw DeserializeException.ExpectedEndOfType(next);

        int requiredMask = requirePayload ? RequiredMask | (1 << ParamsSlot) : RequiredMask;
        if ((_seen & requiredMask) != requiredMask)
            throw DeserializeException.UnassignedMember(_seen, (ulong)requiredMask, Info);

        return (new SharedFields(_jsonrpc, _id), payload);
    }

    private int ReadNextBoundary()
    {
        int slot;
        while ((slot = row.TryReadIndex(Info)) != ITypeDeserializer.EndOfType)
        {
            if (slot == ITypeDeserializer.IndexNotFound)
            {
                row.SkipValue(Info, slot);
                continue;
            }

            DeserializeException.ThrowIfDuplicate(_seen, slot, Info);
            _seen |= (byte)(1 << slot);
            switch (slot)
            {
                case JsonrpcSlot:
                    _jsonrpc = row.ReadString(Info, slot);
                    break;
                case IdSlot:
                    _id = row.ReadI32(Info, slot);
                    break;
                case MethodSlot:
                case ParamsSlot:
                    return slot;
                default:
                    throw new DeserializeException("Unexpected Request field.");
            }
        }

        row.End(Info);
        return slot;
    }

    private static DeserializeException ExpectedTagFirst() =>
        new("Expected 'method' before 'params' in type 'Request'.");
}

internal sealed class SelectedPayloadInfo(int selectorSlot) : IUnionSerdeInfo
{
    private static readonly byte[] HoverName = "hover"u8.ToArray();
    private static readonly byte[] ShutdownName = "shutdown"u8.ToArray();

    public int SelectorSlot { get; } = selectorSlot;
    public string Name => "Request payload";
    public IList<CustomAttributeData> Attributes => [];
    public ImmutableArray<ISerdeInfo> CaseInfos { get; } =
    [
        SerdeInfoProvider.GetDeserializeInfo<Request.Hover.HoverPayload>(),
        SerdeInfoProvider.GetDeserializeInfo<Request.Shutdown.EmptyPayload>(),
    ];

    public int FieldCount => CaseInfos.Length;

    public bool CanOmitPayload(int tag) => tag == 1;

    public int TryGetIndex(ReadOnlySpan<byte> fieldName) =>
        fieldName.SequenceEqual("hover"u8) ? 0
        : fieldName.SequenceEqual("shutdown"u8) ? 1
        : ITypeDeserializer.IndexNotFound;

    public ISerdeInfo GetFieldInfo(int index) => CaseInfos[index];

    public IList<CustomAttributeData> GetFieldAttributes(int index) => [];

    public string GetFieldStringName(int index) =>
        index switch
        {
            0 => "hover",
            1 => "shutdown",
            _ => throw new ArgumentOutOfRangeException(nameof(index)),
        };

    public ReadOnlySpan<byte> GetFieldName(int index) =>
        index switch
        {
            0 => HoverName,
            1 => ShutdownName,
            _ => throw new ArgumentOutOfRangeException(nameof(index)),
        };

    public ReadOnlyMemory<byte> GetFieldNameMem(int index) =>
        index switch
        {
            0 => HoverName,
            1 => ShutdownName,
            _ => throw new ArgumentOutOfRangeException(nameof(index)),
        };
}
