namespace MyDataStructure.MyList
{
    //ara opimizrebuli List<T> versia, dro ar mqonda
    public class MyList<T>
    {
        private T[] _items;
        private int _count;
        

        public MyList()
        {
            _items = new T[4];
            _count = 0;
        }

        public int Count => _count;
        public int Capacity => _items.Length;

        public void Add(T item)
        {
            if (_count == Capacity)
                Resize();

            _items[_count++] = item;
        }

        public bool Remove(T item)
        {
            int index = IndexOf(item);

            if(index >= 0)
            {
                RemoveAt(index);
                return true;
            }

            return false;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index));


            //for (int i = index; i < _count - 1; i++)
            //    _items[i] = _items[i + 1];

            Array.Copy(_items, index + 1, _items, index, _count - index - 1);
            _items[--_count] = default;
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > _count)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (_count == Capacity)
                Resize();

            //for (int i = _count; i > index; i--)
            //    _items[i] = _items[i - 1];

            //_items[index] = item;
            //_count++;

            if (index < _count)
            {
                Array.Copy(_items, index, _items, index + 1, _count - index);
                _items[index] = item;
                _count++;
            }
            else
                _items[_count++] = item;
        }
        public bool Contains(T item) => IndexOf(item) >= 0;

        public int IndexOf(T item)
        {
            //for (int i = 0; i < _count; i++)
            //    if (EqualityComparer<T>.Default.Equals(_items[i], item))
            //        return i;

            return Array.IndexOf<T>(_items, item, 0, _count);
        }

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

        public T[] ToArray()
        {
            T[] array = new T[_count];
            Array.Copy(_items, array, _count);
            return array;
        }

        public void Clear()
        {
            Array.Clear(_items, 0, _count);
            _count = 0;
        }
        private void Resize()
        {
            if(Capacity >= Array.MaxLength / 2)
                throw new InvalidOperationException("Cannot resize the list beyond the maximum capacity.");
            else
            {
                T[] newArray = new T[Capacity * 2];
                Array.Copy(_items, newArray, _count);
                _items = newArray;
            }
        }
    }
}
