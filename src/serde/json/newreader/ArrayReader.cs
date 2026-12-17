using System;
using System.Buffers;
using System.Buffers.Text;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Serde.Json;
using static Serde.Json.ThrowHelpers;

namespace Serde.IO;

internal struct MemoryReader : IByteReader
{
    // The input is held as an array and an end index rather than a ReadOnlyMemory<byte>, so that
    // reading a byte doesn't re-derive a span every time. Positions are absolute indexes into the
    // array; the input is _array[start.._end].
    private readonly byte[] _array;
    private readonly int _end;
    private int _pos;

    public MemoryReader(ReadOnlyMemory<byte> bytes)
    {
        if (!MemoryMarshal.TryGetArray(bytes, out var segment))
        {
            // Not array-backed (e.g. a MemoryManager). Copy once rather than paying for
            // MemoryManager.GetSpan on every read.
            segment = new ArraySegment<byte>(bytes.ToArray());
        }
        _array = segment.Array ?? [];
        _pos = segment.Offset;
        _end = segment.Offset + segment.Count;
    }

    /// <summary>
    /// The input, indexed by absolute position. Only indexes from the start position to
    /// <see cref="_end"/> are part of the input.
    /// </summary>
    private readonly ReadOnlySpan<byte> Span => new(_array, 0, _end);

    public short Next()
    {
        var b = Peek();
        if (b != IByteReader.EndOfStream)
        {
            _pos++;
        }
        return b;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Advance(int count = 1)
    {
        _pos += count;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly short Peek()
    {
        int pos = _pos;
        if ((uint)pos >= (uint)_end)
        {
            return IByteReader.EndOfStream;
        }
        return _array[pos];
    }

    public readonly int Position => _pos;

    public readonly ReadOnlySpan<byte> SliceFrom(int start) => Span[start.._pos];

    public bool StartsWith(Utf8Span span)
    {
        if (span.Length > _end - _pos)
        {
            return false;
        }
        return span.SequenceEqual(Span.Slice(_pos, span.Length));
    }

    public Utf8Span LexUtf8Span(bool skipOnly, ScratchBuffer? scratch)
    {
        var span = Span;
        int start = _pos;
        while (true)
        {
            SkipToEscape();
            if (_pos == span.Length)
            {
                throw new InvalidOperationException("Unexpected end of stream.");
            }
            var b = span[_pos];
            switch (b)
            {
                case (byte)'"':
                {
                    if (skipOnly)
                    {
                        Advance();
                        return Utf8Span.Empty;
                    }

                    Debug.Assert(scratch is not null);
                    var curSpan = span[start.._pos];
                    Utf8Span strSpan;
                    if (scratch.Count == 0)
                    {
                        strSpan = curSpan;
                    }
                    else
                    {
                        scratch.AddRange(curSpan);
                        strSpan = scratch.Span;
                    }
                    Advance();
                    return strSpan;
                }
                case (byte)'\\':
                {
                    if (!skipOnly)
                    {
                        scratch!.AddRange(span[start.._pos]);
                    }
                    Advance();
                    LexEscape(skipOnly, scratch);
                    start = _pos;
                    break;
                }
                default:
                {
                    Advance();
                    throw new InvalidOperationException("Invalid control character");
                }
            }
        }
    }

    /// <summary>
    /// The bytes that end the plain run of a JSON string: the closing quote, the start of an
    /// escape sequence, and control characters, which are invalid inside strings.
    /// </summary>
    private static readonly SearchValues<byte> s_stringSpecialBytes = SearchValues.Create(
        CreateStringSpecialBytes()
    );

    private static byte[] CreateStringSpecialBytes()
    {
        var bytes = new byte[0x22];
        for (int i = 0; i < 0x20; i++)
        {
            bytes[i] = (byte)i;
        }
        bytes[0x20] = (byte)'"';
        bytes[0x21] = (byte)'\\';
        return bytes;
    }

    private void SkipToEscape()
    {
        var span = Span.Slice(_pos);
        var offset = span.IndexOfAny(s_stringSpecialBytes);
        _pos += offset < 0 ? span.Length : offset;
    }

    /// <summary>
    /// Assumes we are one byte past the backslash character. Reads a JSON string escape sequence.
    ///
    /// If <paramref name="skipOnly"/> is true, the escape sequence is not copied to the scratch buffer.
    /// <paramref name="scratch"/> may be null if <paramref name="skipOnly"/> is true.
    /// </summary>
    private void LexEscape(bool skipOnly, ScratchBuffer? scratch)
    {
        var s = Next();
        ThrowIfEos(s);
        switch ((byte)s)
        {
            case (byte)'"':
                AddOrSkip('"', skipOnly, scratch);
                break;
            case (byte)'\\':
                AddOrSkip('\\', skipOnly, scratch);
                break;
            case (byte)'/':
                AddOrSkip('/', skipOnly, scratch);
                break;
            case (byte)'b':
                AddOrSkip('\b', skipOnly, scratch);
                break;
            case (byte)'f':
                AddOrSkip('\f', skipOnly, scratch);
                break;
            case (byte)'n':
                AddOrSkip('\n', skipOnly, scratch);
                break;
            case (byte)'r':
                AddOrSkip('\r', skipOnly, scratch);
                break;
            case (byte)'t':
                AddOrSkip('\t', skipOnly, scratch);
                break;
            case (byte)'u':
            {
                if (skipOnly)
                {
                    Advance(4);
                    break;
                }
                Debug.Assert(scratch is not null);
                var reqLen = scratch.Count + 5;
                scratch.EnsureCapacity(reqLen);
                var dest = scratch.BufferSpan[scratch.Count..];
                int written = 0;
                JsonReaderHelper.DecodeUnicodeEscape(Span, dest, ref _pos, ref written);
                scratch.Count += written;
                break;
            }
            default:
            {
                throw new InvalidOperationException($"Invalid escape character: {s}");
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static void AddOrSkip(char c, bool skipOnly, ScratchBuffer? scratch)
        {
            if (!skipOnly)
            {
                scratch!.Add((byte)c);
            }
        }
    }
}
