using System;
using System.Runtime.CompilerServices;

namespace Serde;

/// <summary>
/// Collects the elements of a collection whose length isn't known until it has been read, such
/// as a JSON array. The buffer is cached per thread and reused, so once it has grown to fit, the
/// only allocation for a collection is the exactly sized result built from <see cref="Span"/>.
/// </summary>
/// <remarks>
/// Rent a buffer, add elements, build the result from <see cref="Span"/>, then call
/// <see cref="Return"/>. A nested collection of the same element type finds the cache empty and
/// gets a buffer of its own. If deserialization throws, the buffer is simply not returned.
/// </remarks>
internal sealed class CollectionScratch<T>
{
    private const int InitialCapacity = 16;

    // Larger buffers aren't cached, so a single large payload doesn't pin memory on every thread
    // that has read one.
    private const int MaxCachedBytes = 64 * 1024;

    [ThreadStatic]
    private static CollectionScratch<T>? t_cached;

    private T[] _items = new T[InitialCapacity];
    private int _count;

    public static CollectionScratch<T> Rent()
    {
        var scratch = t_cached;
        if (scratch is null)
        {
            return new CollectionScratch<T>();
        }
        t_cached = null;
        return scratch;
    }

    public ReadOnlySpan<T> Span => new(_items, 0, _count);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Add(T item)
    {
        var items = _items;
        int count = _count;
        if ((uint)count < (uint)items.Length)
        {
            items[count] = item;
            _count = count + 1;
        }
        else
        {
            AddWithResize(item);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private void AddWithResize(T item)
    {
        Array.Resize(ref _items, _items.Length * 2);
        _items[_count++] = item;
    }

    public void Return()
    {
        if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
        {
            // Don't keep deserialized objects alive from the cache.
            Array.Clear(_items, 0, _count);
        }
        _count = 0;
        if ((long)_items.Length * Unsafe.SizeOf<T>() <= MaxCachedBytes)
        {
            t_cached = this;
        }
    }
}
