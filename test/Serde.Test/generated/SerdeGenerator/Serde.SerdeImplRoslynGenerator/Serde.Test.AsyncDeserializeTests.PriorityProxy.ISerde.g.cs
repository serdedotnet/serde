
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AsyncDeserializeTests
{
    partial class PriorityProxy : Serde.ISerde<Serde.Test.AsyncDeserializeTests.Priority>, global::Serde.IAsyncDeserialize<Serde.Test.AsyncDeserializeTests.Priority>
    {
        void global::Serde.ISerialize<Serde.Test.AsyncDeserializeTests.Priority>.Serialize(Serde.Test.AsyncDeserializeTests.Priority value, global::Serde.ISerializer serializer)
        {
            serializer.WriteI32((int)value);

        }
        Serde.Test.AsyncDeserializeTests.Priority IDeserialize<Serde.Test.AsyncDeserializeTests.Priority>.Deserialize(IDeserializer deserializer)
        {
            return (Serde.Test.AsyncDeserializeTests.Priority)deserializer.ReadI32();
        }
        global::System.Threading.Tasks.ValueTask<Serde.Test.AsyncDeserializeTests.Priority> global::Serde.IAsyncDeserialize<Serde.Test.AsyncDeserializeTests.Priority>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
        {
            var valueTask = deserializer.ReadI32Async();
            return valueTask.IsCompletedSuccessfully
                ? new global::System.Threading.Tasks.ValueTask<Serde.Test.AsyncDeserializeTests.Priority>((Serde.Test.AsyncDeserializeTests.Priority)valueTask.Result)
                : AwaitValue(valueTask);

        [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            static async global::System.Threading.Tasks.ValueTask<Serde.Test.AsyncDeserializeTests.Priority> AwaitValue(global::System.Threading.Tasks.ValueTask<int> valueTask)
                => (Serde.Test.AsyncDeserializeTests.Priority)await valueTask.ConfigureAwait(false);
        }

    }
}
