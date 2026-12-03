# Case-owned construction handoff

This isolated probe tests a deserialization boundary, not production Serde codegen:

- The union reader owns the envelope loop, sibling fields, discriminator, and input cursor.
- The selected case owns payload decoding, validation, and construction.
- The case's standalone `IDeserialize<Request.Hover>` and its adjacent construction both call
  `Hover.FromFields`, so they cannot silently diverge on validation.
- `Request.Id` is required. The probe checks a missing `id` against explicit `id: 0`.
- A nested request is followed by another field to verify the selected case finishes the current
  envelope without consuming its parent's input.
- Payload must follow the discriminator. No capture, retained bytes, or replay path is included.

The hand-written `RequestReader` and `RequestEnvelope` stand in for generated code. The small
`SelectedPayloadInfo` describes the relationship for format adapters; the current JSON and CBOR
backends in this probe consume named maps and don't interpret its selector metadata.

## Run

From the repository root:

```sh
git clone https://github.com/serdedotnet/serde.cbor.git /tmp/serde.cbor
git -C /tmp/serde.cbor checkout 974492168424c6cc9a82637f87dd8e6b4d841913
CBOR_ROOT=/tmp/serde.cbor dotnet run --project perf/case-handoff/CaseHandoff.csproj -c Release
```

The probe builds against the checkout's source generator and Serde projects, and compiles the
pinned Serde.Cbor backend source against those same interfaces. Independent JSON fixture text is
translated to CBOR with `System.Formats.Cbor`; the Serde.Cbor reader decodes that wire. The fixture
encoder is test-only and isn't part of the reader path.

## Boundary

This illustrates one feasible ownership split. It does not establish that the Roslyn generator can
emit the case entry points automatically, that all custom/foreign case codecs can participate, or
that a public runtime handoff API is desirable. The next design step is to shape the handoff as an
internal generated case contract, preserve the current `As` conversion/proxy semantics, and add
generator tests for inherited required members and the standalone view. No production interfaces
or public APIs are changed here.
