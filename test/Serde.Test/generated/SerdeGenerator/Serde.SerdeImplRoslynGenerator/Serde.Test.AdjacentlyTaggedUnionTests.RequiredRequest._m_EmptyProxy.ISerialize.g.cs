
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record RequiredRequest
    {
        partial class _m_EmptyProxy
        {
            sealed partial class _SerObj : Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Empty>
            {
                global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest._m_EmptyProxy.s_serdeInfo;

                void global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Empty>.Serialize(Serde.Test.AdjacentlyTaggedUnionTests.RequiredRequest.Empty value, global::Serde.ISerializer serializer)
                {
                    var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                    var _l_type = serializer.WriteType(_l_info, 0);
                    _l_type.End(_l_info);
                }

            }
        }
    }
}
