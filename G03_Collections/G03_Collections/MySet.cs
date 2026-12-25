namespace G03_Collections;

class MySet : MyCollectionBase
{
    public void Add(object? item)
    {
        if (Contains(item))
        {
            return;
        }

        if (Count == _items.Length)
        {
            MyResize(ref _items, Count == 0 ? 1 : Count * 2);
        }

        _items[Count] = item;
        _count++;
    }

    public void Remove(object? item)
    {
        for (int i = 0; i < Count; i++)
        {
            if (object.Equals(_items[i], item))
            {
                _items[i] = _items[Count - 1];
                _count--;
                _items[Count] = null;
                return;
            }
        }
    }

    public bool Contains(object? item)
    {
        for (int i = 0; i < Count; i++)
        {
            if (object.Equals(_items[i], item))
            {
                return true;
            }
        }

        return false;
    }

    public void Clear()
    {
        for (int i = 0; i < Count; i++)
        {
            _items[i] = null;
        }

        _count = 0;
    }
}
