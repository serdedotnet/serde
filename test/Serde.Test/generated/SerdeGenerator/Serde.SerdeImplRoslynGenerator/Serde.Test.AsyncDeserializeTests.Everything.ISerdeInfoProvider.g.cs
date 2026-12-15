
#nullable enable

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial record Everything
    {
        private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
            "Everything",
            typeof(Serde.Test.AsyncDeserializeTests.Everything).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("nested", global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>()),
                new("struct", global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsyncDeserializeTests.InnerStruct, Serde.Test.AsyncDeserializeTests.InnerStruct>()),
                new("items", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.Collections.Generic.List<Serde.Test.AsyncDeserializeTests.Inner>, Serde.ListProxy.Ser<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>>()),
                new("itemArray", global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsyncDeserializeTests.Inner[], Serde.ArrayProxy.Ser<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>>()),
                new("counts", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.Collections.Generic.Dictionary<string, int>, Serde.DictProxy.Ser<string, int, global::Serde.StringProxy, global::Serde.I32Proxy>>()),
                new("byName", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.Collections.Generic.Dictionary<string, Serde.Test.AsyncDeserializeTests.Inner>, Serde.DictProxy.Ser<string, Serde.Test.AsyncDeserializeTests.Inner, global::Serde.StringProxy, Serde.Test.AsyncDeserializeTests.Inner>>()),
                new("imm", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.Collections.Immutable.ImmutableArray<int>, Serde.ImmutableArrayProxy.Ser<int, global::Serde.I32Proxy>>()),
                new("jagged", global::Serde.SerdeInfoProvider.GetSerializeInfo<int[][], Serde.ArrayProxy.Ser<int[], Serde.ArrayProxy.Ser<int, global::Serde.I32Proxy>>>()),
                new("maybeInt", global::Serde.SerdeInfoProvider.GetSerializeInfo<int?, Serde.NullableProxy.Ser<int, global::Serde.I32Proxy>>())
                {
                    IsOptional = true,
                },
                new("missingInt", global::Serde.SerdeInfoProvider.GetSerializeInfo<int?, Serde.NullableProxy.Ser<int, global::Serde.I32Proxy>>())
                {
                    IsOptional = true,
                },
                new("maybeInner", global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsyncDeserializeTests.Inner?, Serde.NullableRefProxy.Ser<Serde.Test.AsyncDeserializeTests.Inner, Serde.Test.AsyncDeserializeTests.Inner>>())
                {
                    IsOptional = true,
                },
                new("maybeString", global::Serde.SerdeInfoProvider.GetSerializeInfo<string?, Serde.NullableRefProxy.Ser<string, global::Serde.StringProxy>>())
                {
                    IsOptional = true,
                },
                new("maybeStruct", global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsyncDeserializeTests.InnerStruct?, Serde.NullableProxy.Ser<Serde.Test.AsyncDeserializeTests.InnerStruct, Serde.Test.AsyncDeserializeTests.InnerStruct>>())
                {
                    IsOptional = true,
                },
                new("color", global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsyncDeserializeTests.Color, Serde.Test.AsyncDeserializeTests.ColorProxy>()),
                new("priority", global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsyncDeserializeTests.Priority, Serde.Test.AsyncDeserializeTests.PriorityProxy>()),
                new("shape", global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsyncDeserializeTests.Shape, Serde.Test.AsyncDeserializeTests.Shape>()),
                new("pair", global::Serde.SerdeInfoProvider.GetSerializeInfo<(int, string), Serde.TupleProxy.Ser<int, string, global::Serde.I32Proxy, global::Serde.StringProxy>>()),
                new("bytes", global::Serde.SerdeInfoProvider.GetSerializeInfo<byte[], global::Serde.ByteArrayProxy>()),
                new("id", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.Guid, global::Serde.GuidProxy>()),
                new("when", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.DateTimeOffset, global::Serde.DateTimeOffsetProxy>()),
                new("day", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.DateOnly, global::Serde.DateOnlyProxy>()),
                new("time", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.TimeOnly, global::Serde.TimeOnlyProxy>()),
                new("price", global::Serde.SerdeInfoProvider.GetSerializeInfo<decimal, global::Serde.DecimalProxy>()),
                new("small", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.Half, global::Serde.F16Proxy>()),
                new("big", global::Serde.SerdeInfoProvider.GetSerializeInfo<System.UInt128, global::Serde.U128Proxy>()),
                new("letter", global::Serde.SerdeInfoProvider.GetSerializeInfo<char, global::Serde.CharProxy>()),
                new("stringId", global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsTests.StringId, Serde.Test.AsTests.StringId>()),
                new("point", global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsTests.PointWrapper, Serde.Test.AsTests.PointWrapper>()),
                new("tupleWrapper", global::Serde.SerdeInfoProvider.GetSerializeInfo<Serde.Test.AsTests.TupleWrapper, Serde.Test.AsTests.TupleWrapper>())
            }
        );
    }
}
