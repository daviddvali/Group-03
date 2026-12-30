using System.Collections;

namespace G03_Collections;

abstract class MyCollectionBase : ICollection
{
    protected const int DefaultCapacity = 4;
    protected object?[] _items = new object?[DefaultCapacity];
    protected int _count;

    public int Count => _count;

    public virtual void CopyTo(Array array, int index)
    {
        ArgumentNullException.ThrowIfNull(array);

        if (array.Rank != 1)
        {
            throw new ArgumentException("Only single-dimensional arrays are supported.", nameof(array));
        }

        if (index < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        if (array.Length - index < _count)
        {
            throw new ArgumentException("Destination array is not long enough.", nameof(array));
        }

        int i = index;
        foreach (object? item in this)
        {
            array.SetValue(item, i++);
        }
    }

    public virtual IEnumerator GetEnumerator()
    {
        for (int i = 0; i < _count; i++)
        {
            yield return _items[i];
        }
    }

    public bool IsSynchronized => false;
    public object SyncRoot => this;

    public virtual void Clear()
    {
        for (int i = 0; i < _count; i++)
        {
            _items[i] = null;
        }

        _count = 0;
    }

    protected void EnsureCapacity()
    {
        if (Count == _items.Length)
        {
            MyResize(ref _items, Count == 0 ? DefaultCapacity : Count * 2);
        }
    }

    protected static void MyResize(ref object?[] array, int newSize)
    {
        if (newSize < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newSize));
        }

        if (array.Length == newSize)
        {
            return;
        }

        object?[] newArray = new object?[newSize];

        int length = newSize < array.Length
            ? newSize
            : array.Length;

        for (int i = 0; i < length; i++)
        {
            newArray[i] = array[i];
        }

        array = newArray;
    }
}
