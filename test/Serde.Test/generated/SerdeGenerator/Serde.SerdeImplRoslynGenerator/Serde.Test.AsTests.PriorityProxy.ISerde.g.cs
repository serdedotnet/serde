
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AsTests
{
    partial class PriorityProxy : Serde.ISerde<Serde.Test.AsTests.Priority>, global::Serde.IAsyncDeserialize<Serde.Test.AsTests.Priority>
    {
        void global::Serde.ISerialize<Serde.Test.AsTests.Priority>.Serialize(Serde.Test.AsTests.Priority value, global::Serde.ISerializer serializer)
        {
            serializer.WriteI32((int)value);

        }
        Serde.Test.AsTests.Priority IDeserialize<Serde.Test.AsTests.Priority>.Deserialize(IDeserializer deserializer)
        {
            return (Serde.Test.AsTests.Priority)deserializer.ReadI32();
        }
        global::System.Threading.Tasks.ValueTask<Serde.Test.AsTests.Priority> global::Serde.IAsyncDeserialize<Serde.Test.AsTests.Priority>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
        {
            var valueTask = deserializer.ReadI32Async();
            return valueTask.IsCompletedSuccessfully
                ? new global::System.Threading.Tasks.ValueTask<Serde.Test.AsTests.Priority>((Serde.Test.AsTests.Priority)valueTask.Result)
                : AwaitValue(valueTask);

        [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            static async global::System.Threading.Tasks.ValueTask<Serde.Test.AsTests.Priority> AwaitValue(global::System.Threading.Tasks.ValueTask<int> valueTask)
                => (Serde.Test.AsTests.Priority)await valueTask.ConfigureAwait(false);
        }

    }
}
