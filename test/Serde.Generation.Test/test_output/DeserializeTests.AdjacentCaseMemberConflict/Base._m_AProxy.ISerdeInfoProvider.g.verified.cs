//HintName: Base._m_AProxy.ISerdeInfoProvider.g.cs

#nullable enable
partial record Base
{
    partial class _m_AProxy
    {
        private static global::Serde.ISerdeInfo s_serdeInfo = Serde.SerdeInfo.MakeCustom(
            "A",
            typeof(Base.A).GetCustomAttributesData(),
            new global::Serde.SerdeInfo.FieldInfo[] {
                new("value", global::Serde.SerdeInfoProvider.GetSerializeInfo<int, global::Serde.I32Proxy>()),
                new("shared", global::Serde.SerdeInfoProvider.GetSerializeInfo<string, global::Serde.StringProxy>())
                {
                    IsOptional = true,
                }
            }
        );
    }
}
