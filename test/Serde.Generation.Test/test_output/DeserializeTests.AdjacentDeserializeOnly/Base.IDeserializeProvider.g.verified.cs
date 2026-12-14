//HintName: Base.IDeserializeProvider.g.cs
partial record Base : Serde.IDeserializeProvider<Base>
{
    static global::Serde.IDeserialize<Base> global::Serde.IDeserializeProvider<Base>.Instance { get; }
        = new Base._DeObj();
}
