
# Configuration options

Serde-dn provides a variety of options that can be specified via attributes to configure the generated serialization and deserialization implementations.

## Direct Generate options

The `GenerateSerde`, `GenerateSerialize`, and `GenerateDeserialize` attributes have a few options to select a custom implementation.

- `[GenerateSerde(ForType = typeof(...))]`

  Used to create proxy types. See [External types](../foreign-types.md) for more info.

- `[GenerateSerde(With = typeof(...))]`

  Used to override the generation of the serde object with the specified custom serde object. The target type needs to implement `ISerde<T>`.

- `[GenerateSerde(As = typeof(...))]`

  Serializes and deserializes the declaring type *as* the given type by going through user-defined
  conversions. When serializing, the declaring type is converted to the target type and serialized
  as that type; when deserializing, the target type is deserialized and converted back to the
  declaring type. User-defined conversions (implicit or explicit) must exist in the directions
  required by the usage: declaring type → target type for serialization, and target type →
  declaring type for deserialization. This is useful when a type should be represented on
  the wire as a primitive or another serializable type. `As` cannot be combined with `ForType` or
  `With`, and cannot be applied to enums.

  ```csharp
  [GenerateSerde(As = typeof(string))]
  public readonly partial struct Rgb
  {
      public readonly byte R, G, B;
      public Rgb(byte r, byte g, byte b) => (R, G, B) = (r, g, b);

      public static explicit operator string(Rgb c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";
      public static explicit operator Rgb(string s) => /* parse "#RRGGBB" */;
  }
  ```

## Type options

To apply options to an entire type and all its members, use `[SerdeTypeOptions]`. To apply options to one member in particular, use `[SerdeMemberOptions]`.

Note that these options only apply to the target type, not the type of nested members (including ones which have wrappers auto-generated). To provide options for member types the attribute will also need to be applied to them (or their wrapper).

- `[SerdeTypeOptions(MemberFormat = MemberFormat.CamelCase)]`

  `MemberFormat.CamelCase` by default. Renames all the fields or properties of the generated implementation according to the given format. The possible formats are "camelCase", "PascalCase", "kebab-case", "snake_case", and "none". "none" means that the members should not be renamed.

- `[SerdeTypeOptions(SerializeNull = false)]`

  `false` by default. When false, serialization for members will be skipped if the value is null. When true, null will be serialized like all other values.

- `[SerdeTypeOptions(DenyUnknownMembers = false)]`

  `false` by default. When false, the generated implementation of `IDeserialize` will skip over any members in the source that aren't defined on the type. When true, an exception will be thrown if there are any unrecognized members in the source.

- `[SerdeTypeOptions(AllowDuplicateKeys = false)]`

  `false` by default. When false, the generated implementation of `IDeserialize` will throw an exception if duplicate keys are encountered during deserialization. When true, duplicate keys will overwrite previous values (last value wins behavior).

- `[SerdeTypeOptions(Tag = "...", Content = "...")]`

  Unions only. By default, a union is serialized as an object with a single field named after the case, e.g. `{"Hover":{...}}`. When `Tag` and `Content` are set, the union is "adjacently tagged": the case name is written to the `Tag` field and the case's own members are written as an object in the `Content` field. Members declared on the abstract union type are written as sibling fields, which is the shape of a JSON-RPC message:

  ```csharp
  [GenerateSerde]
  [SerdeTypeOptions(Tag = "method", Content = "params")]
  abstract partial record Request
  {
      public string Jsonrpc { get; init; } = "2.0";
      public int? Id { get; init; }

      private Request() { }

      [SerdeTypeOptions(Rename = "textDocument/hover")]
      public partial record Hover(string Uri, int Line) : Request;

      [SerdeTypeOptions(Rename = "shutdown")]
      public partial record Shutdown() : Request;
  }

  // new Request.Hover("file:///a.cs", 3) { Id = 1 } serializes as
  // {"jsonrpc":"2.0","id":1,"method":"textDocument/hover","params":{"uri":"file:///a.cs","line":3}}
  ```

  When deserializing, the tag currently must come before the content; other fields may appear in any order. Accepting the content first would require buffering it, which Serde doesn't support yet ([#429](https://github.com/serdedotnet/serde/issues/429)). A case with no members of its own (like `Shutdown` above) omits the content field when serializing and accepts it being missing when deserializing. Members of the union type are copied onto the case with a `with` expression after deserializing, so they must be settable (e.g. `init`) and must not be `required`. The `Tag` and `Content` names must be different from each other and from the serialized names of the union's members.

## Member options

- `[SerdeMemberOptions(ThrowIfMissing = false)]`

  Not set by default. When true, throws an exception if the member is not present when deserializing. When false, a missing member is never an error; it keeps its initializer's value, or `default` if it has none.

  When not set, a missing member is an error only if its type is non-nullable and it has no initializer that Serde can preserve. A missing member with a preserved initializer keeps the initializer's value, and a missing nullable member without one is set to null:

  ```csharp
  [GenerateDeserialize]
  partial record Options
  {
      public required string Name { get; init; } // required: non-nullable, no initializer
      public int Retries { get; init; } = 3;      // optional: 3 if missing
      public string? Comment { get; init; }       // optional: null if missing
  }
  ```

  Serde preserves an initializer by copying it into the generated deserializer, so only initializers that are safe to copy are preserved:

  - constants, including enum values and `null`, and
  - references to static fields or properties that are accessible from the type with the `Generate` attribute, such as `string.Empty` or `int.MaxValue`.

  Any other initializer, like a method call or `new List<int>()`, isn't preserved, so the member is required unless it's nullable or `ThrowIfMissing = false`.

  Initializers are preserved for the members of the type with the `Generate` attribute and of its union cases. They are never preserved for the target of an empty `ForType` proxy; see [External types](../foreign-types.md#initializers).

- `[SerdeMemberOptions(SerializeNull = false)]`

  `false` by default. When false, serialization for this member will be skipped if the value is null. When true, null will be serialized like all other values.

- `[SerdeMemberOptions(Rename = "name")]`

  `null` by default. When not null, renames the current member to the given argument.

- `[SerdeMemberOptions(Ordinal = 0)]`

  Negative (unset) by default. When set to a non-negative value, assigns the member an explicit *ordinal* — its stable logical identity, exposed at runtime as `ISerdeInfo.GetFieldOrdinal(int)`. Some formats (for example, a compact array/offset-based or protobuf-style encoding) use the ordinal to encode members by position or tag rather than by name; name-based formats such as JSON ignore it.

  When any member of a type specifies an explicit ordinal, every member must specify one. Ordinals must be non-negative and unique, but they need **not** be contiguous: gaps ("holes") are allowed, so an obsolete member's ordinal can be retired without renumbering the others. Members are laid out in ascending ordinal order, and `GetFieldOrdinal` is guaranteed to be strictly increasing across the field positions. Like all member options, `Ordinal` only applies to public fields and properties; placing it on any other member is an error. It is also not allowed on enum members, which are mapped by their declared value rather than by ordinal.

  When no member declares an ordinal, `ISerdeInfo.GetFieldOrdinal` still returns a value, but it is just the incidental physical position (declaration order), which is not a stable identity. Use `ISerdeInfo.HasExplicitFieldOrdinals` to tell the two cases apart: a positional or tag-based format should only rely on ordinals for its wire layout when that flag is `true`.