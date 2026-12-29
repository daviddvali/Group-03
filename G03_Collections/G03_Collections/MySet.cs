namespace G03_Collections;

class MySet : MyCollectionBase
{
    public void Add(object? item)
    {
        if (Count == _items.Length)
        {
           
             ArrayResize(ref _items, _items.Length * 2);
             
        }

        if (Contains(item))
        {
            throw new ArgumentException($"{item} is already in the Set");
        }

  
        _items[Count] = item;
        Count++;
    }

    public void Remove(object? item)
    {
        
        int index = IndexOf(item);

        for (int i = index; i < Count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }

        _items[Count - 1] = null;

        Count--;
    }

    public bool Contains(object? item)
    {
        return IndexOf(item) != -1;
    }
    private int IndexOf(object? item)
    {
        for (int i = 0; i < Count; i++)
        {
            if (Equals(_items[i], item))
            {
                return i;
            }
        }
        return -1;
    }
}