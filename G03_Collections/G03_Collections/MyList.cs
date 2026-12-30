using System.Collections;

namespace G03_Collections
{
    class MyList : MyCollectionBase, IList
    {
        public int Add(object? value)
        {
            EnsureCapacity();
            _items[Count] = value;
            _count++;

            return Count - 1;
        }

        public void Insert(int index, object? value)
        {
            ValidateInsertIndex(index);
            EnsureCapacity();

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
            ValidateIndex(index);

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
            return IndexOf(value, 0);
        }

        public int IndexOf(object? value, int startIndex)
        {
            ValidateInsertIndex(startIndex);

            for (int i = startIndex; i < Count; i++)
            {
                if (Equals(_items[i], value))
                {
                    return i;
                }
            }

            return -1;
        }

        public override void Clear()
        {
            MyResize(ref _items, DefaultCapacity);
            _count = 0;
        }

        public object? this[int index]
        {
            get
            {
                ValidateIndex(index);
                return _items[index];
            }
            set
            {
                ValidateIndex(index);
                _items[index] = value;
            }
        }

        public bool IsFixedSize => false;
        public bool IsReadOnly => false;

        private void ValidateIndex(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index should be between 0 and Count - 1.");
            }
        }

        private void ValidateInsertIndex(int index)
        {
            if (index < 0 || index > Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index should not be bigger than Count or less than 0.");
            }
        }
    }
}
