
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_ShutdownProxy
        {
            sealed partial class _SerObj : Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown>
            {
                global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AdjacentlyTaggedUnionTests.Request._m_ShutdownProxy.s_serdeInfo;

                void global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown>.Serialize(Serde.Test.AdjacentlyTaggedUnionTests.Request.Shutdown value, global::Serde.ISerializer serializer)
                {
                    var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                    var _l_type = serializer.WriteType(_l_info, 0);
                    _l_type.End(_l_info);
                }

            }
        }
    }
}
