using System.Threading.Tasks;
using Serde.Json;
using Xunit;

namespace Serde.Test;

public sealed partial class JsonSerializerConcurrencyTests
{
    // Used only by this test, so its encoded property names start uncached, and the first
    // serializations race to populate the shared cache.
    [GenerateSerialize]
    public partial record Wide(
        int A,
        int B,
        int C,
        int D,
        int E,
        int F,
        int G,
        int H,
        int I,
        int J,
        string Escaped
    );

    [Fact]
    public void ConcurrentFirstSerializations()
    {
        var value = new Wide(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, "x\"y");
        const string expected =
            """{"a":1,"b":2,"c":3,"d":4,"e":5,"f":6,"g":7,"h":8,"i":9,"j":10,"escaped":"x\u0022y"}""";
        var results = new string[64];
        Parallel.For(0, results.Length, new ParallelOptions { MaxDegreeOfParallelism = 16 }, i =>
            results[i] = JsonSerializer.Serialize(value)
        );
        Assert.All(results, r => Assert.Equal(expected, r));
    }
}
