using System.Collections;

namespace G03_Collections;

class MyStack : MyCollectionBase
{
    public void Push(object? item)
    {
        EnsureCapacity();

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
    
    public override IEnumerator GetEnumerator()
    {
        for (int i = _count - 1; i >= 0; i--)
        {
            yield return _items[i];
        }
    }
}
