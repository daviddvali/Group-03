namespace G03_Collections;

class MyStack : MyCollectionBase
{

    public void Push(object? item)
    {
        if (Count == _items.Length)
        {
            ArrayResize(ref _items, _items.Length * 2);
        }
        _items[Count] = item;
        _count++;
    }

    public object? Pop()
    {
        object? item = Peek();
        _items[Count - 1] = null;
        _count--;
        return item;
    }

    public object? Peek()
    {
        if (Count == 0)
        {
            throw new ArgumentException("array cannot be empty");
        }

        return _items[Count - 1];
    }

    public static int ResizeCount = 0;

    
}



