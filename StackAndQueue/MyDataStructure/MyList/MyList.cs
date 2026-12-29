namespace MyDataStructure.MyList
{
    public class MyList<T> : MyCollectionBase<T>, IList<T>
    {

        public void Add(T item)
        {
            EnsureCapacity();

            _items[_count++] = item;
        }

        public bool IsReadOnly => false;

        public T this[int index]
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

        public virtual bool Remove(T item)
        {
            int index = IndexOf(item);

            if (index == -1)
                return false;

            RemoveAt(index);
            return true;
        }

        public virtual void RemoveAt(int index)
        {
            ValidateIndex(index);

            Array.Copy(_items, index + 1, _items, index, _count - index - 1);

            _items[--_count] = default!;
        }

        public virtual void Insert(int index, T item)
        {
            ValidateIndex(index, allowEnd: true);
            EnsureCapacity();

            if (index < _count)
                Array.Copy(_items, index, _items, index + 1, _count - index);

            _items[index] = item;
            _count++;
        }

        public bool Contains(T item) => IndexOf(item) >= 0;

        public int IndexOf(T item) => Array.IndexOf<T>(_items, item, 0, _count);
        public int LastIndexOf(T item)
        {
            if(_count == 0)
                return -1;
            return Array.LastIndexOf<T>(_items, item, _count - 1, _count);
        }

        public void Reverse()
        {
            int left = 0, right = _count - 1;

            while(left < right)
            {
                (_items[left], _items[right]) = (_items[right], _items[left]);
                left++;
                right--;
            }
        }

    }
}
