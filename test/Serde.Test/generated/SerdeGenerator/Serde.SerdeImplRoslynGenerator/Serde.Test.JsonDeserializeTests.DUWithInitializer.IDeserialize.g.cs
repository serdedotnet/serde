
#nullable enable

using System;
using Serde;

namespace Serde.Test;

partial class JsonDeserializeTests
{
    partial record DUWithInitializer
    {
        sealed partial class _DeObj : Serde.IDeserialize<Serde.Test.JsonDeserializeTests.DUWithInitializer>, global::Serde.IAsyncDeserialize<Serde.Test.JsonDeserializeTests.DUWithInitializer>
        {
            global::Serde.ISerdeInfo global::Serde.ISerdeInfoProvider.SerdeInfo => Serde.Test.JsonDeserializeTests.DUWithInitializer.s_serdeInfo;

            Serde.Test.JsonDeserializeTests.DUWithInitializer IDeserialize<Serde.Test.JsonDeserializeTests.DUWithInitializer>.Deserialize(IDeserializer deserializer)
            {
                var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
                var de = deserializer.ReadType(_l_serdeInfo);
                var (index, errorName) = de.TryReadIndexWithName(_l_serdeInfo);
                if (index == ITypeDeserializer.IndexNotFound)
                {
                    throw Serde.DeserializeException.UnknownMember(errorName!, _l_serdeInfo);
                }
                Serde.Test.JsonDeserializeTests.DUWithInitializer _l_result = index switch {
                    0 => de.ReadValue<Serde.Test.JsonDeserializeTests.DUWithInitializer.A, _m_AProxy>(_l_serdeInfo, 0),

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
            async global::System.Threading.Tasks.ValueTask<Serde.Test.JsonDeserializeTests.DUWithInitializer> global::Serde.IAsyncDeserialize<Serde.Test.JsonDeserializeTests.DUWithInitializer>.DeserializeAsync(global::Serde.IAsyncDeserializer deserializer)
            {
                var _l_serdeInfo = global::Serde.SerdeInfoProvider.GetInfo(this);
                var de = await deserializer.ReadTypeAsync(_l_serdeInfo).ConfigureAwait(false);
                var (index, errorName) = await de.TryReadIndexWithNameAsync(_l_serdeInfo).ConfigureAwait(false);
                if (index == ITypeDeserializer.IndexNotFound)
                {
                    throw Serde.DeserializeException.UnknownMember(errorName!, _l_serdeInfo);
                }
                Serde.Test.JsonDeserializeTests.DUWithInitializer _l_result = index switch {
                    0 => await de.ReadValueAsync<Serde.Test.JsonDeserializeTests.DUWithInitializer.A, _m_AProxy>(_l_serdeInfo, 0).ConfigureAwait(false),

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
