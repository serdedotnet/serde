using System;
using Serde.Json;
using Xunit;

namespace Serde.Test;

/// <summary>
/// Integer parsing at the edges: extremes, and the non-integer forms that are accepted by
/// converting through decimal (fractions truncate, exponents are applied).
/// </summary>
public sealed class JsonIntegerTests
{
    private static long ReadI64(string json) => JsonSerializer.Deserialize<long, I64Proxy>(json);

    private static ulong ReadU64(string json) => JsonSerializer.Deserialize<ulong, U64Proxy>(json);

    private static int ReadI32(string json) => JsonSerializer.Deserialize<int, I32Proxy>(json);

    private static byte ReadU8(string json) => JsonSerializer.Deserialize<byte, U8Proxy>(json);

    [Theory]
    [InlineData("0", 0L)]
    [InlineData("-0", 0L)]
    [InlineData("42", 42L)]
    [InlineData("-42", -42L)]
    [InlineData("9223372036854775807", long.MaxValue)]
    [InlineData("-9223372036854775808", long.MinValue)]
    [InlineData("1.9", 1L)]
    [InlineData("-1.9", -1L)]
    [InlineData("1e2", 100L)]
    [InlineData("2.5E+1", 25L)]
    [InlineData("1000e-3", 1L)]
    public void Int64(string json, long expected) => Assert.Equal(expected, ReadI64(json));

    [Theory]
    [InlineData("0", 0UL)]
    [InlineData("-0", 0UL)]
    [InlineData("18446744073709551615", ulong.MaxValue)]
    [InlineData("1.9", 1UL)]
    [InlineData("1e2", 100UL)]
    public void UInt64(string json, ulong expected) => Assert.Equal(expected, ReadU64(json));

    [Theory]
    [InlineData("2147483647", int.MaxValue)]
    [InlineData("-2147483648", int.MinValue)]
    public void Int32(string json, int expected) => Assert.Equal(expected, ReadI32(json));

    [Theory]
    [InlineData("9223372036854775808")]
    [InlineData("-9223372036854775809")]
    public void Int64Overflow(string json) => Assert.Throws<OverflowException>(() => ReadI64(json));

    [Theory]
    [InlineData("18446744073709551616")]
    [InlineData("-1")]
    public void UInt64Overflow(string json) =>
        Assert.Throws<OverflowException>(() => ReadU64(json));

    [Fact]
    public void Int32Overflow() => Assert.Throws<OverflowException>(() => ReadI32("2147483648"));

    [Fact]
    public void ByteOverflow() => Assert.Throws<OverflowException>(() => ReadU8("256"));

    [Fact]
    public void NumbersInObjectsAndArrays()
    {
        // Numbers followed directly by ',', '}' and ']' must end where the token ends.
        Assert.Equal(
            [1, -2, 30, 4],
            JsonSerializer.Deserialize<int[], ArrayProxy.De<int, I32Proxy>>("[1,-2,30 , 4]")
        );
    }
}
