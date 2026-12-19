// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Text;
using System.Text.Json;
using BenchmarkDotNet.Attributes;
using Serde;
using Serde.Test;
using STJ = System.Text.Json;

namespace Benchmarks
{
    [GenericTypeArguments(typeof(LoginViewModel), typeof(LoginViewModel))]
    [GenericTypeArguments(typeof(Location), typeof(LocationWrap))]
    [GenericTypeArguments(typeof(Primitives), typeof(Primitives))]
    [GenericTypeArguments(typeof(Guids), typeof(Guids))]
    [GenericTypeArguments(typeof(AllInOne), typeof(AllInOne))]
    public class DeserializeFromString<T, U>
        where T : Serde.IDeserializeProvider<T>
        where U : Serde.IDeserializeProvider<T>
    {
        private JsonSerializerOptions _options = null!;
        private string value = null!;

        private readonly IDeserialize<T> _proxy = T.Instance;
        private readonly IDeserialize<T> _manualProxy = U.Instance;
        private readonly IAsyncDeserialize<T> _asyncProxy =
            AsyncDeserializeProvider.GetAsyncDeserialize<T>();
        private byte[] _utf8 = null!;

        [GlobalSetup]
        public void Setup()
        {
            _options = new JsonSerializerOptions()
            {
                IncludeFields = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                Converters =
                {
                    new STJ.Serialization.JsonStringEnumConverter(STJ.JsonNamingPolicy.CamelCase),
                },
            };
            value = DataGenerator.GenerateDeserialize<T>();
            _utf8 = Encoding.UTF8.GetBytes(value);
        }

        [Benchmark]
        public T? JsonNet() => Newtonsoft.Json.JsonConvert.DeserializeObject<T>(value);

        [Benchmark]
        public T? SystemText()
        {
            return System.Text.Json.JsonSerializer.Deserialize<T>(value, _options);
        }

        [Benchmark]
        public T SerdeJson() => Serde.Json.JsonSerializer.Deserialize(value, _proxy);

        [Benchmark]
        public T SerdeManual() => Serde.Json.JsonSerializer.Deserialize(value, _manualProxy);

        // Both start from a new MemoryStream over the same UTF-8 bytes. Serde has no sync Stream
        // API, so the sync version reads the stream's buffer the same way DeserializeAsync does
        // and passes it to the sync byte overload.
        private MemoryStream NewStream() =>
            new(_utf8, 0, _utf8.Length, writable: false, publiclyVisible: true);

        [Benchmark]
        public T SerdeSyncStream()
        {
            var stream = NewStream();
            if (!stream.TryGetBuffer(out var segment))
            {
                throw new InvalidOperationException();
            }
            var position = (int)stream.Position;
            var length = (int)stream.Length;
            stream.Position = length;
            return Serde.Json.JsonSerializer.Deserialize<T>(
                segment.AsMemory(position, length - position),
                _proxy
            );
        }

        [Benchmark]
        public T SerdeAsyncStream() =>
            Serde
                .Json.JsonSerializer.DeserializeAsync(NewStream(), _asyncProxy)
                .GetAwaiter()
                .GetResult();

        // DataContractJsonSerializer does not provide an API to serialize to string
        // so it's not included here (apples vs apples thing)
    }
}
