//HintName: Base._m_AProxy.ISerializeProvider.g.cs
partial record Base
{
    partial class _m_AProxy : Serde.ISerializeProvider<Base.A>
    {
        static global::Serde.ISerialize<Base.A> global::Serde.ISerializeProvider<Base.A>.Instance { get; }
            = new Base._m_AProxy._SerObj();
    }
}
