
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class JsonDeserializeTests
{
    partial record BasicDU
    {
        sealed partial class _DeObj : Serde.IDeserialize<Serde.Test.JsonDeserializeTests.BasicDU>, global::Serde.IAsyncDeserialize<Serde.Test.JsonDeserializeTests.BasicDU>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.JsonDeserializeTests.BasicDU.s_serdeInfo;

            Serde.Test.JsonDeserializeTests.BasicDU IDeserialize<Serde.Test.JsonDeserializeTests.BasicDU>.Deserialize(IDeserializer deserializer)
            {
                var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
                var de = deserializer.ReadType(_l_serdeInfo);
                var (index, errorName) = de.TryReadIndexWithName(_l_serdeInfo);
                if (index == ITypeDeserializer.IndexNotFound)
                {
                    throw Serde.DeserializeException.UnknownMember(errorName!, _l_serdeInfo);
                }
                Serde.Test.JsonDeserializeTests.BasicDU _l_result = index switch {
                    0 => de.ReadValue<Serde.Test.JsonDeserializeTests.BasicDU.A, _m_AProxy>(_l_serdeInfo, 0),
                    1 => de.ReadValue<Serde.Test.JsonDeserializeTests.BasicDU.B, _m_BProxy>(_l_serdeInfo, 1),

                    _ => throw new InvalidOperationException($"Unexpected index: {index}")
                };
                index = de.TryReadIndex(_l_serdeInfo);
                if (index != ITypeDeserializer.EndOfType)
                {
                    throw Serde.DeserializeException.ExpectedEndOfType(index);
                }
                de.End(_l_serdeInfo);
                return _l_result;
            }
            [global::System.Runtime.CompilerServices.RuntimeAsyncMethodGeneration(true)]
            async global::System.Threading.Tasks.ValueTask<Serde.Test.JsonDeserializeTests.BasicDU> global::Serde.IAsyncDeserialize<Serde.Test.JsonDeserializeTests.BasicDU>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
            {
                var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
                var de = await deserializer.ReadTypeAsync(_l_serdeInfo).ConfigureAwait(false);
                var (index, errorName) = await de.TryReadIndexWithNameAsync(_l_serdeInfo).ConfigureAwait(false);
                if (index == ITypeDeserializer.IndexNotFound)
                {
                    throw Serde.DeserializeException.UnknownMember(errorName!, _l_serdeInfo);
                }
                Serde.Test.JsonDeserializeTests.BasicDU _l_result = index switch {
                    0 => await de.ReadValueAsync<Serde.Test.JsonDeserializeTests.BasicDU.A, _m_AProxy>(_l_serdeInfo, 0).ConfigureAwait(false),
                    1 => await de.ReadValueAsync<Serde.Test.JsonDeserializeTests.BasicDU.B, _m_BProxy>(_l_serdeInfo, 1).ConfigureAwait(false),

                    _ => throw new InvalidOperationException($"Unexpected index: {index}")
                };
                index = await de.TryReadIndexAsync(_l_serdeInfo).ConfigureAwait(false);
                if (index != ITypeDeserializer.EndOfType)
                {
                    throw Serde.DeserializeException.ExpectedEndOfType(index);
                }
                await de.EndAsync(_l_serdeInfo).ConfigureAwait(false);
                return _l_result;
            }

        }
    }
}
