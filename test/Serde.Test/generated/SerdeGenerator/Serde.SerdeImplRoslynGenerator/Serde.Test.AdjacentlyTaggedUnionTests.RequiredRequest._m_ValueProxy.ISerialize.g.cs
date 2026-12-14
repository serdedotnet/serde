
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record RequiredRequest
    {
        partial class _m_ValueProxy
        {
            sealed partial class _SerObj : Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Value>
            {
                global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest._m_ValueProxy.s_serdeInfo;

                void global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Value>.Serialize(Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Value value, global::Serde.ISerializer serializer)
                {
                    var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                    var _l_type = serializer.WriteType(_l_info, 2);
                    _l_type.WriteI32(_l_info, 0, value.Number);
                    _l_type.WriteString(_l_info, 1, value.Label);
                    _l_type.End(_l_info);
                }

            }
        }
    }
}
