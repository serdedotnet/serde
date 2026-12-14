//HintName: Base._m_AProxy.ISerialize.g.cs

#nullable enable

using System;
using Serde;
partial record Base
{
    partial class _m_AProxy
    {
        sealed partial class _SerObj : Serde.ISerialize<Base.A>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Base._m_AProxy.s_serdeInfo;

            void global::Serde.ISerialize<Base.A>.Serialize(Base.A value, global::Serde.ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_type = serializer.WriteType(_l_info, 2);
                _l_type.WriteI32(_l_info, 0, value.Value);
                _l_type.WriteString(_l_info, 1, value.Shared);
                _l_type.End(_l_info);
            }

        }
    }
}
