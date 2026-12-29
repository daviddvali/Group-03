using System.Collections;

namespace MyDataStructure;

public abstract class MyCollectionBase<T> : ICollection, IEnumerable<T>
{
    protected const int DefaultCapacity = 4;
    protected T[] _items = new T[DefaultCapacity];
    protected int _count;

    public int Count => _count;
    public int Capacity => _items.Length;

    public virtual void CopyTo(T[] array, int arrayIndex)
        => CopyTo(array, arrayIndex, true);

    public virtual void CopyTo(Array destinationArray, int destinationIndex)
        => CopyTo(destinationArray, destinationIndex, true);

    public virtual void CopyTo(Array destinationArray, int destinationIndex, bool copyAll)
    {
        ArgumentNullException.ThrowIfNull(destinationArray);

        if (destinationArray.Rank != 1 || destinationArray.GetLowerBound(0) != 0)
            throw new ArgumentException(
                "Only zero-based, single-dimensional arrays are supported.",
                nameof(destinationArray));

        if (destinationIndex < 0 || destinationIndex > destinationArray.Length)
            throw new ArgumentOutOfRangeException(nameof(destinationIndex));

        int availableSpace = destinationArray.Length - destinationIndex;

        if (copyAll && availableSpace < _count)
            throw new ArgumentException(
                "Destination array is not long enough.",
                nameof(destinationArray));

        int copyCount = Math.Min(availableSpace, _count);

        if (copyCount > 0)
            CopyCore(destinationArray, destinationIndex, copyCount);
    }

    protected virtual void CopyCore(Array destinationArray, int destinationIndex, int copyCount)
    {
        Array.Copy(_items, 0, destinationArray, destinationIndex, copyCount);
    }

    public virtual IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < _count; i++)
            yield return _items[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public bool IsSynchronized => false;
    public object SyncRoot => this;

    protected void EnsureCapacity()
    {
        if (_count < Capacity)
            return;

        if (Capacity >= Array.MaxLength)
            throw new InvalidOperationException("Maximum capacity reached.");

        //Base shemowmeba Int OverFlowze
        int newCapacity = Capacity == 0
            ? DefaultCapacity
            : (int)Math.Min((long)Capacity * 2, Array.MaxLength);

        Array.Resize(ref _items, newCapacity);
    }
    protected void ValidateIndex(int index, bool allowEnd = false)
    {
        int limit = allowEnd ? _count + 1 : _count;

        if (index < 0 || index >= limit)
            throw new ArgumentOutOfRangeException(nameof(index));
    }

    public virtual void Clear()
    {
        Array.Clear(_items, 0, _count);
        _count = 0;
    }

    public virtual T[] ToArray()
    {
        T[] array = new T[_count];
        CopyTo(array, 0);
        return array;
    }
}
