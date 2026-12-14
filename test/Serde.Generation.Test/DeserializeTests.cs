using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Xunit;
using static Serde.Test.GeneratorTestUtils;

namespace Serde.Test
{
    public class DeserializeTests
    {
        [Fact]
        public Task Inheritance()
        {
            var src = """
using Serde;

[GenerateDeserialize]
partial class A
{
    public int X;
}

[GenerateDeserialize]
partial class B : A
{
    public int Y;
}

[GenerateDeserialize]
partial class C : B
{
    public int Z;
}
""";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task MemberOverrides()
        {
            var src = """
using Serde;

[GenerateDeserialize]
partial record A(int X);

[GenerateDeserialize]
partial record B(int X, int Y) : A(X);
""";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task NestedExplicitDeserializeWrapper()
        {
            var src = """

using Serde;
using System.Collections.Immutable;
using System.Runtime.InteropServices.ComTypes;

[GenerateDeserialize(ForType = typeof(BIND_OPTS))]
readonly partial record struct OptsWrap;

[GenerateDeserialize]
partial struct S
{
    [SerdeMemberOptions(DeserializeProxy = typeof(ImmutableArrayProxy.De<BIND_OPTS, OptsWrap>))]
    public ImmutableArray<BIND_OPTS> Opts;
}

""";
            return VerifyMultiFile(src);
        }

        [Fact]
        public Task DeserializeOnlyWrap()
        {
            var src = """
using Serde;
using System.Runtime.InteropServices.ComTypes;

[GenerateDeserialize(ForType = typeof(BIND_OPTS))]
readonly partial record struct Wrap;

""";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task MemberSkip()
        {
            var src = """
using Serde;
[GenerateDeserialize]
partial struct Rgb
{
    public byte Red;
    [SerdeMemberOptions(Skip = true)]
    public byte Green;
    public byte Blue;
}
""";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task MemberSkipDeserialize()
        {
            var src = """
using Serde;
[GenerateDeserialize]
partial struct Rgb
{
    public byte Red;
    [SerdeMemberOptions(SkipDeserialize = true)]
    public byte Green;
    public byte Blue;
}
""";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task MemberSkipSerialize()
        {
            var src = """
using Serde;
[GenerateDeserialize]
partial struct Rgb
{
    public byte Red;
    [SerdeMemberOptions(SkipSerialize = true)]
    public byte Green;
    public byte Blue;
}
""";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task Rgb()
        {
            var src =
                @"
using Serde;
[GenerateDeserialize]
partial struct Rgb
{
    public byte Red, Green, Blue;
}";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task NullableRefField()
        {
            var src =
                @"
[Serde.GenerateDeserialize]
partial struct S
{
    public string? F;
}";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task DeserializeMissing()
        {
            var src =
                @"
using Serde;
[GenerateDeserialize]
readonly partial record struct SetToNull
{
    public string Present { get; init; }
    public string? Missing { get; init; }
    [SerdeMemberOptions(ThrowIfMissing = true)]
    public string? ThrowMissing { get; init; }
} ";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task Array()
        {
            var src =
                @"
using Serde;
[GenerateDeserialize]
partial class ArrayField
{
    public int[] IntArr = new[] { 1, 2, 3 };
}";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task EnumMember()
        {
            var src =
                @"
[Serde.GenerateDeserialize]
partial class C
{
    public ColorInt ColorInt;
    public ColorByte ColorByte;
    public ColorLong ColorLong;
    public ColorULong ColorULong;
}
[Serde.GenerateDeserialize]
public enum ColorInt { Red = 3, Green = 5, Blue = 7 }
[Serde.GenerateDeserialize]
public enum ColorByte : byte { Red = 3, Green = 5, Blue = 7 }
[Serde.GenerateDeserialize]
public enum ColorLong : long { Red = 3, Green = 5, Blue = 7 }
[Serde.GenerateDeserialize]
public enum ColorULong : ulong { Red = 3, Green = 5, Blue = 7 }
";

            return GeneratorTestUtils.VerifyMultiFile(src);
        }

        [Fact]
        public Task NestedPartialClasses()
        {
            var src = """
using Serde;

partial class A
{
    private partial class B
    {
        private partial class C
        {
            [GenerateDeserialize]
            private partial class D
            {
                public int Field;
            }
        }
    }
}
""";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task NoParameterlessOrPrimaryCtor()
        {
            var src = """
using Serde;
[GenerateDeserialize]
partial class C
{
    public int A;
    public C(int A) { A = this.A; }
}
""";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task AbstractClass()
        {
            var src = """
using Serde;

[GenerateDeserialize]
abstract partial class Base { }
""";
            return GeneratorTestUtils.VerifyDiagnostics(src);
        }

        [Fact]
        public Task AbstractRecordPublicCtor()
        {
            var src = """
using Serde;

[GenerateDeserialize]
abstract partial record Base { }
""";
            return GeneratorTestUtils.VerifyDiagnostics(src);
        }

        [Fact]
        public Task EmptyDU()
        {
            var src = """
using Serde;

[GenerateDeserialize]
abstract partial record Base
{
    private Base() { }
}
""";
            return VerifyDeserialize(src);
        }

        [Fact]
        public Task BasicDU()
        {
            var src = """
using Serde;

namespace Some.Nested.Namespace;

[GenerateDeserialize]
abstract partial record Base
{
    private Base() { }

    public record A(int X) : Base { }
    public record B(string Y) : Base { }
}
""";
            return VerifyMultiFile(src);
        }

        [Fact]
        public Task BasicDUGenerateSerde()
        {
            var src = """
using Serde;

namespace Some.Nested.Namespace;

[GenerateSerde]
abstract partial record Base
{
    private Base() { }

    public record A(int X) : Base { }
    public record B(string Y) : Base { }
}
""";
            return VerifyMultiFile(src);
        }

        [Fact]
        public Task AdjacentlyTaggedDU()
        {
            var src = """
using Serde;

namespace Some.Nested.Namespace;

[GenerateSerde]
[SerdeTypeOptions(Tag = "method", Content = "params")]
abstract partial record Base
{
    public string Jsonrpc { get; init; } = "2.0";
    public int? Id { get; init; }

    private Base() { }

    public record A(int X) : Base { }
    public record B() : Base { }
}
""";
            return VerifyMultiFile(src);
        }

        [Fact]
        public Task AdjacentTagWithoutContent()
        {
            var src = """
using Serde;

[GenerateSerde]
[SerdeTypeOptions(Tag = "method")]
abstract partial record Base
{
    private Base() { }

    public record A(int X) : Base { }
}
""";
            return GeneratorTestUtils.VerifyDiagnostics(src);
        }

        [Fact]
        public Task AdjacentTagOnNonUnion()
        {
            var src = """
using Serde;

[GenerateSerde]
[SerdeTypeOptions(Tag = "method", Content = "params")]
partial record R(int X);
""";
            return GeneratorTestUtils.VerifyDiagnostics(src);
        }

        [Fact]
        public Task AdjacentTagNameConflict()
        {
            var src = """
using Serde;

[GenerateSerde]
[SerdeTypeOptions(Tag = "name", Content = "c")]
abstract partial record Base
{
    public string Name { get; init; } = "";

    private Base() { }

    public record A(int X) : Base { }
}

[GenerateSerde]
[SerdeTypeOptions(Tag = "same", Content = "same")]
abstract partial record Base2
{
    private Base2() { }

    public record A(int X) : Base2 { }
}
""";
            return GeneratorTestUtils.VerifyDiagnostics(src);
        }

        [Fact]
        public Task AdjacentCaseMemberConflict()
        {
            var src = """
using Serde;

[GenerateSerde]
[SerdeTypeOptions(Tag = "t", Content = "c")]
abstract partial record Base
{
    public int Shared { get; init; }

    private Base() { }

    public partial record A(int Value) : Base
    {
        public new string Shared { get; init; } = "";
    }
}
""";
            return GeneratorTestUtils.VerifyDiagnostics(src);
        }

        [Fact]
        public Task AdjacentTagRequiredMember()
        {
            var src = """
using Serde;

[GenerateSerde]
[SerdeTypeOptions(Tag = "t", Content = "c")]
abstract partial record Base
{
    public required int Id { get; init; }

    private Base() { }

    public record A(int X) : Base { }
}
""";
            return GeneratorTestUtils.VerifyMultiFile(src);
        }

        [Fact]
        public Task AdjacentDeserializeOnly()
        {
            var src = """
using Serde;

[GenerateDeserialize]
[SerdeTypeOptions(Tag = "t", Content = "c")]
abstract partial record Base
{
    public required int Id { get; init; }

    private Base() { }

    public partial record A(int X) : Base;
    public partial record B() : Base;
}
""";
            return GeneratorTestUtils.VerifyMultiFile(src);
        }

        [Fact]
        public Task BasicDUGenerateSerializeAndDeserialize()
        {
            var src = """
using Serde;

namespace Some.Nested.Namespace;

[GenerateSerialize]
[GenerateDeserialize]
abstract partial record Base
{
    private Base() { }

    public record A(int X) : Base { }
    public record B(string Y) : Base { }
}
""";
            return VerifyMultiFile(src);
        }

        private static Task VerifyDeserialize(string src, [CallerMemberName] string caller = "") =>
            VerifyGeneratedCode(src, nameof(DeserializeTests), caller, multiFile: false);

        [Fact]
        public Task CtorParamMismatch()
        {
            var src = """
using Serde;

public readonly struct MyForeignType(int myInt, string myString)
{
    public readonly int MyInt { get; } = myInt;
    public readonly string MyString { get; } = myString;
}

[GenerateSerde(ForType = typeof(MyForeignType))]
public readonly partial struct MyForeignTypeProxy;
""";
            return VerifyMultiFile(src);
        }
    }
}
