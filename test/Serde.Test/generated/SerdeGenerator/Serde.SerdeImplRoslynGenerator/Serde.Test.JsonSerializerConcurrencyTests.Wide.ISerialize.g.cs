
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class JsonSerializerConcurrencyTests
{
    partial record Wide
    {
        sealed partial class _SerObj : Serde.ISerialize<Serde.Test.JsonSerializerConcurrencyTests.Wide>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.JsonSerializerConcurrencyTests.Wide.s_serdeInfo;

            void global::Serde.ISerialize<Serde.Test.JsonSerializerConcurrencyTests.Wide>.Serialize(Serde.Test.JsonSerializerConcurrencyTests.Wide value, global::Serde.ISerializer serializer)
            {
                var _l_info = global::Serde.SerdeInfoProvider.GetInfo(this);
                var _l_type = serializer.WriteType(_l_info, 11);
                _l_type.WriteI32(_l_info, 0, value.A);
                _l_type.WriteI32(_l_info, 1, value.B);
                _l_type.WriteI32(_l_info, 2, value.C);
                _l_type.WriteI32(_l_info, 3, value.D);
                _l_type.WriteI32(_l_info, 4, value.E);
                _l_type.WriteI32(_l_info, 5, value.F);
                _l_type.WriteI32(_l_info, 6, value.G);
                _l_type.WriteI32(_l_info, 7, value.H);
                _l_type.WriteI32(_l_info, 8, value.I);
                _l_type.WriteI32(_l_info, 9, value.J);
                _l_type.WriteString(_l_info, 10, value.Escaped);
                _l_type.End(_l_info);
            }

        }
    }
}
