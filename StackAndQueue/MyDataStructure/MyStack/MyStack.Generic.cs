namespace MyDataStructure.MyStack;

public class MyStack<T> : MyCollectionBase<T>
{
    public void Push(T item)
    {
        EnsureCapacity();
        _items[_count++] = item;
    }

    public T Pop()
    {
        if (_count == 0)
            throw new InvalidOperationException("Stack is empty.");

        T item = _items[--_count];
        _items[_count] = default!;

        return item;
    }

    public T Peek()
    {
        if (_count == 0)
            throw new InvalidOperationException("Stack is empty.");

        return _items[_count - 1];
    }

    public bool TryPeek(out T? result)
    {
        if (_count == 0)
        {
            result = default;
            return false;
        }

        result = _items[_count - 1];
        return true;
    }

    public bool TryPop(out T? result)
    {
        if (_count == 0)
        {
            result = default;
            return false;
        }

        result = Pop();
        return true;
    }

    public override IEnumerator<T> GetEnumerator()
    {
        for (int i = _count - 1; i >= 0; i--)
            yield return _items[i];
    }

    protected override void CopyCore(Array destinationArray, int destinationIndex, int copyCount)
    {
        Array.Copy(_items, _count - copyCount, destinationArray, destinationIndex, copyCount);
        Array.Reverse(destinationArray, destinationIndex, copyCount);
    }

    public bool Contains(T item)
    {
        EqualityComparer<T> comparer = EqualityComparer<T>.Default;

        for (int i = _count - 1; i >= 0; i--)
        {
            if (comparer.Equals(_items[i], item))
                return true;
        }

        return false;
    }
}
