using System.Collections;

namespace G03_Collections;

class MyQueue : MyCollectionBase
{
    private int _head;
    private int _tail;

    public void Enqueue(object? item)
    {
        if (Count == _items.Length)
        {
            int newCapacity = Count == 0 ? DefaultCapacity : Count * 2;
            object?[] newArray = new object?[newCapacity];

            for (int i = 0; i < Count; i++)
            {
                newArray[i] = _items[(_head + i) % _items.Length];
            }

            _items = newArray;
            _head = 0;
            _tail = Count;
        }

        _items[_tail] = item;
        _tail = (_tail + 1) % _items.Length;
        _count++;
    }

    public object? Dequeue()
    {
        object? item = Peek();

        _items[_head] = null;
        _head = (_head + 1) % _items.Length;
        _count--;

        return item;
    }

    public object? Peek()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("Queue is empty.");
        }

        return _items[_head];
    }

    public override void Clear()
    {
        for (int i = 0; i < Count; i++)
        {
            _items[(_head + i) % _items.Length] = null;
        }

        _head = 0;
        _tail = 0;
        _count = 0;
    }

    public override IEnumerator GetEnumerator()
    {
        for (int i = 0; i < _count; i++)
        {
            yield return _items[(_head + i) % _items.Length];
        }
    }
}
