using System.Collections;

namespace G03_Collections;

class MyStack : MyCollectionBase
{
    public void Push(object? item)
    {
        if (Count == _items.Length)
        {
            MyResize(ref _items, Count == 0 ? 1 : Count * 2);
        }

        _items[Count] = item;
        _count++;
    }

    public object? Pop()
    {
        object? item = Peek();
        _count--;
        _items[_count] = null;

        return item;
    }

    public object? Peek()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException("Stack is empty.");
        }

        return _items[Count - 1];
    }

    public void Clear()
    {
        for (int i = 0; i < Count; i++)
        {
            _items[i] = null;
        }

        _count = 0;
    }

    public override IEnumerator GetEnumerator()
    {
        for (int i = _count - 1; i >= 0; i--)
        {
            yield return _items[i];
        }
    }
}
