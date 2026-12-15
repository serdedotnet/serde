// Contains implementations of data interfaces for core types

using System;

namespace Serde;

internal interface ISerdePrimitive<TSelf, T> : ISerde<T>, ISerdeProvider<TSelf, TSelf, T>
    where TSelf : ISerdePrimitive<TSelf, T>
{
    /// <summary>
    /// Abstract static to force all primitives to provide a convenient static accessor.
    /// </summary>
    public static new abstract ISerdeInfo SerdeInfo { get; }
}

public sealed partial class BoolProxy : ISerdePrimitive<BoolProxy, bool>
{
    public static BoolProxy Instance { get; } = new();

    private BoolProxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.Bool);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "bool";

    void ISerialize<bool>.Serialize(bool value, ISerializer serializer) =>
        serializer.WriteBool(value);

    bool IDeserialize<bool>.Deserialize(IDeserializer deserializer) => deserializer.ReadBool();

    void ISerialize<bool>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        bool value
    ) => serializer.WriteBool(info, index, value);

    bool IDeserialize<bool>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadBool(info, index);
}

public sealed partial class CharProxy : ISerdePrimitive<CharProxy, char>
{
    public static CharProxy Instance { get; } = new();

    private CharProxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.Char);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "char";

    void ISerialize<char>.Serialize(char value, ISerializer serializer) =>
        serializer.WriteChar(value);

    char IDeserialize<char>.Deserialize(IDeserializer deserializer) => deserializer.ReadChar();

    void ISerialize<char>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        char value
    ) => serializer.WriteChar(info, index, value);

    char IDeserialize<char>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadChar(info, index);
}

public sealed partial class U8Proxy : ISerdePrimitive<U8Proxy, byte>
{
    public static U8Proxy Instance { get; } = new();

    private U8Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.U8);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "byte";

    public void Serialize(byte value, ISerializer serializer) => serializer.WriteU8(value);

    public byte Deserialize(IDeserializer deserializer) => deserializer.ReadU8();

    void ISerialize<byte>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        byte value
    ) => serializer.WriteU8(info, index, value);

    byte IDeserialize<byte>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadU8(info, index);
}

public sealed partial class U16Proxy : ISerdePrimitive<U16Proxy, ushort>
{
    public static U16Proxy Instance { get; } = new();

    private U16Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.U16);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "ushort";

    void ISerialize<ushort>.Serialize(ushort value, ISerializer serializer) =>
        serializer.WriteU16(value);

    ushort IDeserialize<ushort>.Deserialize(IDeserializer deserializer) => deserializer.ReadU16();

    ushort IDeserialize<ushort>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadU16(info, index);

    void ISerialize<ushort>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        ushort value
    ) => serializer.WriteU16(info, index, value);
}

public sealed partial class U32Proxy : ISerdePrimitive<U32Proxy, uint>
{
    public static U32Proxy Instance { get; } = new();

    private U32Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.U32);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "uint";

    void ISerialize<uint>.Serialize(uint value, ISerializer serializer) =>
        serializer.WriteU32(value);

    uint IDeserialize<uint>.Deserialize(IDeserializer deserializer) => deserializer.ReadU32();

    uint IDeserialize<uint>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadU32(info, index);

    void ISerialize<uint>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        uint value
    ) => serializer.WriteU32(info, index, value);
}

public sealed partial class U64Proxy : ISerdePrimitive<U64Proxy, ulong>
{
    public static U64Proxy Instance { get; } = new();

    private U64Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.U64);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "ulong";

    void ISerialize<ulong>.Serialize(ulong value, ISerializer serializer) =>
        serializer.WriteU64(value);

    ulong IDeserialize<ulong>.Deserialize(IDeserializer deserializer) => deserializer.ReadU64();

    void ISerialize<ulong>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        ulong value
    ) => serializer.WriteU64(info, index, value);

    ulong IDeserialize<ulong>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadU64(info, index);
}

public sealed partial class U128Proxy : ISerdePrimitive<U128Proxy, UInt128>
{
    public static U128Proxy Instance { get; } = new();

    private U128Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.U128);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "System.UInt128";

    void ISerialize<UInt128>.Serialize(UInt128 value, ISerializer serializer) =>
        serializer.WriteU128(value);

    UInt128 IDeserialize<UInt128>.Deserialize(IDeserializer deserializer) =>
        deserializer.ReadU128();

    void ISerialize<UInt128>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        UInt128 value
    ) => serializer.WriteU128(info, index, value);

    UInt128 IDeserialize<UInt128>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadU128(info, index);
}

public sealed partial class I8Proxy : ISerdePrimitive<I8Proxy, sbyte>
{
    public static I8Proxy Instance { get; } = new();

    private I8Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.I8);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "sbyte";

    void ISerialize<sbyte>.Serialize(sbyte value, ISerializer serializer) =>
        serializer.WriteI8(value);

    sbyte IDeserialize<sbyte>.Deserialize(IDeserializer deserializer) => deserializer.ReadI8();

    void ISerialize<sbyte>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        sbyte value
    ) => serializer.WriteI8(info, index, value);

    sbyte IDeserialize<sbyte>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadI8(info, index);
}

public sealed partial class I16Proxy : ISerdePrimitive<I16Proxy, short>
{
    public static I16Proxy Instance { get; } = new();

    private I16Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.I16);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "short";

    void ISerialize<short>.Serialize(short value, ISerializer serializer) =>
        serializer.WriteI16(value);

    short IDeserialize<short>.Deserialize(IDeserializer deserializer) => deserializer.ReadI16();

    void ISerialize<short>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        short value
    ) => serializer.WriteI16(info, index, value);

    short IDeserialize<short>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadI16(info, index);
}

public sealed partial class I32Proxy : ISerdePrimitive<I32Proxy, int>
{
    public static I32Proxy Instance { get; } = new();

    private I32Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.I32);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "int";

    void ISerialize<int>.Serialize(int value, ISerializer serializer) => serializer.WriteI32(value);

    int IDeserialize<int>.Deserialize(IDeserializer deserializer) => deserializer.ReadI32();

    void ISerialize<int>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        int value
    ) => serializer.WriteI32(info, index, value);

    int IDeserialize<int>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadI32(info, index);
}

public sealed partial class I64Proxy : ISerdePrimitive<I64Proxy, long>
{
    public static I64Proxy Instance { get; } = new();

    private I64Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.I64);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "long";

    void ISerialize<long>.Serialize(long value, ISerializer serializer) =>
        serializer.WriteI64(value);

    long IDeserialize<long>.Deserialize(IDeserializer deserializer) => deserializer.ReadI64();

    void ISerialize<long>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        long value
    ) => serializer.WriteI64(info, index, value);

    long IDeserialize<long>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadI64(info, index);
}

public sealed partial class I128Proxy : ISerdePrimitive<I128Proxy, Int128>
{
    public static I128Proxy Instance { get; } = new();

    private I128Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.I128);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "System.Int128";

    void ISerialize<Int128>.Serialize(Int128 value, ISerializer serializer) =>
        serializer.WriteI128(value);

    Int128 IDeserialize<Int128>.Deserialize(IDeserializer deserializer) => deserializer.ReadI128();

    void ISerialize<Int128>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        Int128 value
    ) => serializer.WriteI128(info, index, value);

    Int128 IDeserialize<Int128>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadI128(info, index);
}

public sealed partial class F16Proxy : ISerdePrimitive<F16Proxy, Half>
{
    public static F16Proxy Instance { get; } = new();

    private F16Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive("half", PrimitiveKind.F16);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    public void Serialize(Half value, ISerializer serializer) => serializer.WriteF16(value);

    public Half Deserialize(IDeserializer deserializer) => deserializer.ReadF16();

    void ISerialize<Half>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        Half value
    ) => serializer.WriteF16(info, index, value);

    Half IDeserialize<Half>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadF16(info, index);
}

public sealed partial class F32Proxy : ISerdePrimitive<F32Proxy, float>
{
    public static F32Proxy Instance { get; } = new();

    private F32Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive("float", PrimitiveKind.F32);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    public void Serialize(float value, ISerializer serializer) => serializer.WriteF32(value);

    public float Deserialize(IDeserializer deserializer) => deserializer.ReadF32();

    void ISerialize<float>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        float value
    ) => serializer.WriteF32(info, index, value);

    float IDeserialize<float>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadF32(info, index);
}

public sealed partial class F64Proxy : ISerdePrimitive<F64Proxy, double>
{
    public static F64Proxy Instance { get; } = new();

    private F64Proxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive("double", PrimitiveKind.F64);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    void ISerialize<double>.Serialize(double value, ISerializer serializer) =>
        serializer.WriteF64(value);

    double IDeserialize<double>.Deserialize(IDeserializer deserializer) => deserializer.ReadF64();

    void ISerialize<double>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        double value
    ) => serializer.WriteF64(info, index, value);

    double IDeserialize<double>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadF64(info, index);
}

public sealed partial class DecimalProxy : ISerdePrimitive<DecimalProxy, decimal>
{
    public static DecimalProxy Instance { get; } = new();

    private DecimalProxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive("decimal", PrimitiveKind.Decimal);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    void ISerialize<decimal>.Serialize(decimal value, ISerializer serializer) =>
        serializer.WriteDecimal(value);

    decimal IDeserialize<decimal>.Deserialize(IDeserializer deserializer) =>
        deserializer.ReadDecimal();

    decimal IDeserialize<decimal>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadDecimal(info, index);

    void ISerialize<decimal>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        decimal value
    ) => serializer.WriteDecimal(info, index, value);
}

public sealed partial class StringProxy : ISerdePrimitive<StringProxy, string>
{
    public static StringProxy Instance { get; } = new();

    private StringProxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive(s_typeName, PrimitiveKind.String);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    private const string s_typeName = "string";

    void ISerialize<string>.Serialize(string value, ISerializer serializer)
    {
        ArgumentNullException.ThrowIfNull(value);
        serializer.WriteString(value);
    }

    public string Deserialize(IDeserializer deserializer) => deserializer.ReadString();

    string IDeserialize<string>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    ) => deserializer.ReadString(info, index);

    void ISerialize<string>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        string value
    ) => serializer.WriteString(info, index, value);
}

public static class BoxProxy
{
    [Obsolete("BoxProxy is deprecated. Use ReadValue and WriteValue instead.")]
    public sealed class Ser<T> : ISerialize<object?>
    {
        private readonly ISerialize<T> _underlying;

        public Ser(ISerialize<T> underlying)
        {
            _underlying = underlying;
        }

        public ISerdeInfo SerdeInfo => _underlying.SerdeInfo;

        public void Serialize(object? value, ISerializer serializer)
        {
            _underlying.Serialize((T)value!, serializer);
        }
    }

    [Obsolete("BoxProxy is deprecated. Use ReadValue and WriteValue instead.")]
    public sealed class Ser<T, TProvider>
        where TProvider : ISerializeProvider<T>
    {
        public static readonly Ser<T> Instance = new Ser<T>(TProvider.Instance);
    }

    [Obsolete("BoxProxy is deprecated. Use ReadValue and WriteValue instead.")]
    public sealed class De<T>(IDeserialize<T> _underlying) : ITypeDeserialize<T>
    {
        public ISerdeInfo SerdeInfo => _underlying.SerdeInfo;

        public T Deserialize(IDeserializer deserializer) => _underlying.Deserialize(deserializer);

        public T Deserialize(ITypeDeserializer deserializer, ISerdeInfo info, int index) =>
            (T)deserializer.ReadValue(info, index, this)!;
    }

    [Obsolete("BoxProxy is deprecated. Use ReadValue and WriteValue instead.")]
    public static class De<T, TProvider>
        where TProvider : IDeserializeProvider<T>
    {
        public static readonly De<T> Instance = new De<T>(TProvider.Instance);
    }
}

public static partial class NullableProxy
{
    public sealed class Ser<T, TProvider> : ISerialize<T?>, ISerializeProvider<T?>
        where T : struct
        where TProvider : ISerializeProvider<T>
    {
        public static Ser<T, TProvider> Instance { get; } = new();
        static ISerialize<T?> ISerializeProvider<T?>.Instance => Instance;
        public ISerdeInfo SerdeInfo { get; } =
            Serde.SerdeInfo.MakeNullable(TProvider.Instance.SerdeInfo);

        private readonly ISerialize<T> proxy = TProvider.Instance;

        private Ser() { }

        void ISerialize<T?>.Serialize(T? value, ISerializer serializer)
        {
            if (value is { } notnull)
            {
                proxy.Serialize(notnull, serializer);
            }
            else
            {
                serializer.WriteNull();
            }
        }

        void ISerialize<T?>.SerializeAsField(
            ITypeSerializer typeSerializer,
            ISerdeInfo serdeInfo,
            int index,
            T? value
        )
        {
            if (value is { } notnull)
            {
                proxy.SerializeAsField(typeSerializer, serdeInfo, index, notnull);
            }
            else
            {
                typeSerializer.WriteNull(serdeInfo, index);
            }
        }
    }

    public sealed partial class De<T, TProvider> : IDeserialize<T?>, IDeserializeProvider<T?>
        where T : struct
        where TProvider : IDeserializeProvider<T>
    {
        public static De<T, TProvider> Instance { get; } = new();
        static IDeserialize<T?> IDeserializeProvider<T?>.Instance => Instance;
        public ISerdeInfo SerdeInfo { get; } =
            Serde.SerdeInfo.MakeNullable(TProvider.Instance.SerdeInfo);
        private readonly IDeserialize<T> proxy = TProvider.Instance;

        private De() { }

        public T? Deserialize(IDeserializer deserializer)
        {
            if (deserializer.TryReadNull())
            {
                return null;
            }
            else
            {
                return proxy.Deserialize(deserializer);
            }
        }

        T? IDeserialize<T?>.DeserializeAsField(
            ITypeDeserializer typeDeserializer,
            ISerdeInfo serdeInfo,
            int index
        )
        {
            var d = typeDeserializer.ReadFieldStart(serdeInfo, index);
            T? result = d.TryReadNull() ? null : proxy.Deserialize(d);
            typeDeserializer.ReadFieldEnd(serdeInfo, index, d);
            return result;
        }
    }
}

public static partial class NullableRefProxy
{
    public sealed class Ser<T, TProvider> : ISerialize<T?>, ISerializeProvider<T?>
        where T : class?
        where TProvider : ISerializeProvider<T>
    {
        public static Ser<T, TProvider> Instance { get; } = new();
        static ISerialize<T?> ISerializeProvider<T?>.Instance => Instance;
        public ISerdeInfo SerdeInfo { get; } =
            Serde.SerdeInfo.MakeNullable(TProvider.Instance.SerdeInfo);

        private readonly ISerialize<T> _ser = TProvider.Instance;

        private Ser() { }

        void ISerialize<T?>.Serialize(T? value, ISerializer serializer)
        {
            if (value is null)
            {
                serializer.WriteNull();
            }
            else
            {
                _ser.Serialize(value, serializer);
            }
        }
    }

    public sealed partial class De<T, TProvider> : IDeserialize<T?>, IDeserializeProvider<T?>
        where T : class
        where TProvider : IDeserializeProvider<T>
    {
        public static De<T, TProvider> Instance { get; } = new();
        static IDeserialize<T?> IDeserializeProvider<T?>.Instance => Instance;
        public ISerdeInfo SerdeInfo { get; } =
            Serde.SerdeInfo.MakeNullable(TProvider.Instance.SerdeInfo);

        private readonly IDeserialize<T> _de = TProvider.Instance;

        private De() { }

        public T? Deserialize(IDeserializer deserializer)
        {
            return deserializer.ReadNullableRef(_de);
        }
    }
}

public sealed partial class GuidProxy : ISerdePrimitive<GuidProxy, Guid>
{
    public static GuidProxy Instance { get; } = new();

    private GuidProxy() { }

    public static ISerdeInfo SerdeInfo { get; } =
        Serde.SerdeInfo.MakePrimitive("System.Guid", PrimitiveKind.String);
    ISerdeInfo ISerdeInfoProvider.SerdeInfo => SerdeInfo;

    public void Serialize(Guid value, ISerializer serializer)
    {
        var bytes = value.ToString();
        serializer.WriteString(bytes);
    }

    public Guid Deserialize(IDeserializer deserializer)
    {
        var bytes = deserializer.ReadString();
        return Guid.Parse(bytes);
    }

    void ISerialize<Guid>.SerializeAsField(
        ITypeSerializer serializer,
        ISerdeInfo info,
        int index,
        Guid value
    )
    {
        var bytes = value.ToString();
        serializer.WriteString(info, index, bytes);
    }

    Guid IDeserialize<Guid>.DeserializeAsField(
        ITypeDeserializer deserializer,
        ISerdeInfo info,
        int index
    )
    {
        var bytes = deserializer.ReadString(info, index);
        return Guid.Parse(bytes);
    }
}
