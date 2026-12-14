
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class AdjacentlyTaggedUnionTests
{
    partial record Request
    {
        partial class _m_InitializeProxy
        {
            sealed partial class _SerObj : Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize>
            {
                global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.AdjacentlyTaggedUnionTests.Request._m_InitializeProxy.s_serdeInfo;

                void global::Serde.ISerialize<Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize>.Serialize(Serde.Test.AdjacentlyTaggedUnionTests.Request.Initialize value, global::Serde.ISerializer serializer)
                {
                    var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                    var _l_fieldCount = 2;
                    if (value.RootUri is null) _l_fieldCount--;
                    var _l_type = serializer.WriteType(_l_info, _l_fieldCount);
                    _l_type.WriteI32(_l_info, 0, value.ProcessId);
                    _l_type.WriteStringIfNotNull(_l_info, 1, value.RootUri);
                    _l_type.End(_l_info);
                }

            }
        }
    }
}
