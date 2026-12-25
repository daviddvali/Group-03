using System.Collections;

namespace G03_Collections
{
    class MyList : MyCollectionBase, IList
    {
        public int Add(object? value)
        {
            if (Count == _items.Length)
            {
                MyResize(ref _items, Count == 0 ? 1 : Count * 2);
            }

            _items[Count] = value;

            _count++;

            return Count - 1;
        }
        
        public void Insert(int index, object? value)
        {
            ValidateIndex(index, true);

            if (Count == _items.Length)
            {
                MyResize(ref _items, Count == 0 ? 1 : Count * 2);
            }

            for (int i = Count; i > index; i--)
            {
                _items[i] = _items[i - 1];
            }

            _items[index] = value;

            _count++;
        }

        public void Remove(object? value)
        {
            int index = IndexOf(value);
            if (index >= 0)
            {
                RemoveAt(index);
            }
        }

        public void RemoveAt(int index)
        {
            ValidateIndex(index, false);

            for (int i = index; i < Count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }

            _count--;
            _items[Count] = null;
        }   
       
        public bool Contains(object? value)
        {
            return IndexOf(value) != -1;
        }

        public int IndexOf(object? value)
        {
            for (int i = 0; i < Count; i++)
            {
                if (object.Equals(_items[i], value))
                {
                    return i;
                }
            }

            return -1;
        }

        public int IndexOf(object? value, int startIndex)
        {
            ValidateIndex(startIndex, true);

            for (int i = startIndex; i < Count; i++)
            {
                if (object.Equals(_items[i], value))
                {
                    return i;
                }
            }

            return -1;
        }

        public void Clear()
        {
            for (int i = 0; i < Count; i++)
            {
                _items[i] = null;
            }
            _count = 0;
        }

        public object? this[int index]
        {
            get
            {
                ValidateIndex(index, false);
                return _items[index];
            }
            set
            {
                ValidateIndex(index, false);
                _items[index] = value;
            }
        }

        public bool IsFixedSize => false;
        public bool IsReadOnly => false;

        private void ValidateIndex(int index, bool allowEnd)
        {
            int max = allowEnd ? Count : Count - 1;
            if (index < 0 || index > max)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
        }
    }
}
