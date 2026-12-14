
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_HoverProxy
        {
            sealed partial class _SerObj : Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover>
            {
                global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AdjacentlyTaggedUnionTests.Request._m_HoverProxy.s_serdeInfo;

                void global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover>.Serialize(Serde.Test.AdjacentlyTaggedUnionTests.Request.Hover value, global::Serde.ISerializer serializer)
                {
                    var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                    var _l_type = serializer.WriteType(_l_info, 2);
                    _l_type.WriteString(_l_info, 0, value.Uri);
                    _l_type.WriteI32(_l_info, 1, value.Line);
                    _l_type.End(_l_info);
                }

            }
        }
    }
}
