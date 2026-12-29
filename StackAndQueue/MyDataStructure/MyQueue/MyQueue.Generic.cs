namespace MyDataStructure.MyQueue;

public class MyQueue<T> : MyCollectionBase<T>
{
    private int _front;
    private int _rear;

    public void Enqueue(T item)
    {
        if (IsFull())
            Resize();

        _items[_rear] = item;
        _rear = GetNextIndex(_rear);
        _count++;
    }

    public T Dequeue()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Queue is empty.");

        T item = _items[_front];

        _items[_front] = default!;
        _front = GetNextIndex(_front);
        _count--;

        return item;
    }

    public T Peek()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Queue is empty.");

        return _items[_front];
    }

    public bool TryPeek(out T? result)
    {
        if (IsEmpty())
        {
            result = default;
            return false;
        }

        result = _items[_front];
        return true;
    }

    public bool TryDequeue(out T? result)
    {
        if (IsEmpty())
        {
            result = default;
            return false;
        }

        result = Dequeue();
        return true;
    }

    public override void Clear()
    {
        if (IsEmpty())
            return;

        int firstPartLength = Math.Min(_count, Capacity - _front);
        int secondPartLength = _count - firstPartLength;

        Array.Clear(_items, _front, firstPartLength);

        if (secondPartLength > 0)
            Array.Clear(_items, 0, secondPartLength);

        _front = 0;
        _rear = 0;
        _count = 0;
    }

    protected override void CopyCore(Array destinationArray, int destinationIndex, int copyCount)
    {
        int firstPartLength = Math.Min(copyCount, Capacity - _front);
        int secondPartLength = copyCount - firstPartLength;

        Array.Copy(
            _items,
            _front,
            destinationArray,
            destinationIndex,
            firstPartLength);

        if (secondPartLength > 0)
        {
            Array.Copy(
                _items,
                0,
                destinationArray,
                destinationIndex + firstPartLength,
                secondPartLength);
        }
    }

    public override IEnumerator<T> GetEnumerator()
    {
        int index = _front;

        for (int i = 0; i < _count; i++)
        {
            yield return _items[index];
            index = GetNextIndex(index);
        }
    }

    private void Resize()
    {
        if (Capacity >= Array.MaxLength)
            throw new InvalidOperationException("Maximum queue capacity reached.");

        int newCapacity = Capacity == 0
            ? DefaultCapacity
            : (int)Math.Min((long)Capacity * 2, Array.MaxLength);

        T[] newItems = new T[newCapacity];

        CopyTo(newItems, 0);

        _items = newItems;
        _front = 0;
        _rear = _count;
    }

    private int GetNextIndex(int index) => (index + 1) % Capacity;

    private bool IsFull() => _count == Capacity;

    private bool IsEmpty() => _count == 0;
}
