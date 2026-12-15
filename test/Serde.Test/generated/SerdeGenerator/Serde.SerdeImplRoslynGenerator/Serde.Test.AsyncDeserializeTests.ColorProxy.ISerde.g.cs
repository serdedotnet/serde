
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial class ColorProxy : Serde.ISerde<Serde.Test.AsyncDeserializeTests.Color>, global::Serde.IAsyncDeserialize<Serde.Test.AsyncDeserializeTests.Color>
    {
        void global::Serde.ISerialize<Serde.Test.AsyncDeserializeTests.Color>.Serialize(Serde.Test.AsyncDeserializeTests.Color value, global::Serde.ISerializer serializer)
        {
            var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
            var _l_index = value switch
            {
                Serde.Test.AsyncDeserializeTests.Color.Red => 0,
                Serde.Test.AsyncDeserializeTests.Color.Green => 1,
                Serde.Test.AsyncDeserializeTests.Color.Blue => 2,
                var v => throw new InvalidOperationException($"Cannot serialize unnamed enum value '{v}' of enum 'Color'"),
            };
            serializer.WriteEnum(_l_info, _l_index);

        }
        Serde.Test.AsyncDeserializeTests.Color IDeserialize<Serde.Test.AsyncDeserializeTests.Color>.Deserialize(IDeserializer deserializer)
        {
            var serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
            var index = deserializer.ReadEnum(serdeInfo);
            Serde.Test.AsyncDeserializeTests.Color _l_result = index switch {
                0 => Serde.Test.AsyncDeserializeTests.Color.Red,
                1 => Serde.Test.AsyncDeserializeTests.Color.Green,
                2 => Serde.Test.AsyncDeserializeTests.Color.Blue,
                _ => throw new InvalidOperationException($"Unexpected index: {index}")
            };
            return _l_result;
        }
        global::System.Threading.Tasks.ValueTask<Serde.Test.AsyncDeserializeTests.Color> global::Serde.IAsyncDeserialize<Serde.Test.AsyncDeserializeTests.Color>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
        {
            var serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
            var indexTask = deserializer.ReadEnumAsync(serdeInfo);
            return indexTask.IsCompletedSuccessfully
                ? new global::System.Threading.Tasks.ValueTask<Serde.Test.AsyncDeserializeTests.Color>(FromIndex(indexTask.Result))
                : AwaitIndex(indexTask);

        [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            static async global::System.Threading.Tasks.ValueTask<Serde.Test.AsyncDeserializeTests.Color> AwaitIndex(global::System.Threading.Tasks.ValueTask<int> indexTask)
                => FromIndex(await indexTask.ConfigureAwait(false));

            static Serde.Test.AsyncDeserializeTests.Color FromIndex(int index) => index switch {
                0 => Serde.Test.AsyncDeserializeTests.Color.Red,
                1 => Serde.Test.AsyncDeserializeTests.Color.Green,
                2 => Serde.Test.AsyncDeserializeTests.Color.Blue,
                _ => throw new InvalidOperationException($"Unexpected index: {index}")
            };
        }

    }
}
