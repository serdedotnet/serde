# Async deserialization

Starting with .NET 11, Serde can deserialize asynchronously. The async API is in the `net11.0` build of the Serde package; projects targeting `net10.0` see only the synchronous API.

```csharp
await using var stream = File.OpenRead("data.json");
var value = await Serde.Json.JsonSerializer.DeserializeAsync<MyType>(stream);
```

> **Note:** `DeserializeAsync` currently reads the stream to the end before deserializing. Incremental reading is planned, and won't change the API.

## Generated code

For projects targeting .NET 11 or later, `[GenerateSerde]` and `[GenerateDeserialize]` implement `IAsyncDeserialize<T>` alongside `IDeserialize<T>`, on the same object. No changes to your types are needed.

Use `AsyncDeserializeProvider` to get the async implementation for any type that has an `IDeserializeProvider<T>`:

```csharp
IAsyncDeserialize<MyType> de = AsyncDeserializeProvider.GetAsyncDeserialize<MyType>();
```

If a type only has a synchronous implementation (for example, a hand-written `IDeserialize<T>`), `AsyncDeserializeProvider` returns an adapter that runs the synchronous implementation. Every Serde deserializer supports this.

## Runtime-async

Serde's async code, and the async code generated for your types, is compiled as [runtime-async](https://github.com/dotnet/runtime/blob/main/docs/design/specs/runtime-async.md) methods, which are considerably cheaper than compiler-generated state machines.

> **Warning:** The Mono runtime, used by Blazor WebAssembly, iOS, Android, and other Mono-based targets, can't run runtime-async methods, so the async API isn't supported there. The synchronous API works as before.

## Writing async implementations

`IAsyncDeserialize<T>`, `IAsyncDeserializer`, and `IAsyncTypeDeserializer` mirror their synchronous counterparts, with each method returning a `ValueTask`.

Every `async` method pays a fixed cost on entry and exit, even when it never suspends, so avoid the `async` keyword when the work can complete synchronously. Instead, return a completed `ValueTask` on the fast path, and call an `async` method only when the operation can't complete synchronously:

```csharp
ValueTask<Guid> IAsyncDeserialize<Guid>.DeserializeAsync(IAsyncDeserializer deserializer)
{
    var stringTask = deserializer.ReadStringAsync();
    if (stringTask.IsCompletedSuccessfully)
    {
        return new(Guid.Parse(stringTask.Result));
    }
    return AwaitAndParse(stringTask);

    static async ValueTask<Guid> AwaitAndParse(ValueTask<string> stringTask) =>
        Guid.Parse(await stringTask.ConfigureAwait(false));
}
```

Format implementations (`IAsyncDeserializer` and `IAsyncTypeDeserializer`) should follow the same pattern, so that reading data that is already buffered never enters an `async` method.
