
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AsTests
{
    partial class LevelProxy : Serde.ISerde<Serde.Test.AsTests.Level>, global::Serde.IAsyncDeserialize<Serde.Test.AsTests.Level>
    {
        void global::Serde.ISerialize<Serde.Test.AsTests.Level>.Serialize(Serde.Test.AsTests.Level value, global::Serde.ISerializer serializer)
        {
            serializer.WriteU8((byte)value);

        }
        Serde.Test.AsTests.Level IDeserialize<Serde.Test.AsTests.Level>.Deserialize(IDeserializer deserializer)
        {
            return (Serde.Test.AsTests.Level)deserializer.ReadU8();
        }
        global::System.Threading.Tasks.ValueTask<Serde.Test.AsTests.Level> global::Serde.IAsyncDeserialize<Serde.Test.AsTests.Level>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
        {
            var valueTask = deserializer.ReadU8Async();
            return valueTask.IsCompletedSuccessfully
                ? new global::System.Threading.Tasks.ValueTask<Serde.Test.AsTests.Level>((Serde.Test.AsTests.Level)valueTask.Result)
                : AwaitValue(valueTask);

        [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            static async global::System.Threading.Tasks.ValueTask<Serde.Test.AsTests.Level> AwaitValue(global::System.Threading.Tasks.ValueTask<byte> valueTask)
                => (Serde.Test.AsTests.Level)await valueTask.ConfigureAwait(false);
        }

    }
}
