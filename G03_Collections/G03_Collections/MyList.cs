using System.Collections;
using System.Security.Cryptography.X509Certificates;

namespace G03_Collections
{
    class MyList : MyCollectionBase, IList
    { 
        public int Add(object? value)
        {
            if (Count == _items.Length)
            {
 
                ArrayResize(ref _items, Count * 2);
                 
            }

            _items[Count] = value;
            int temp = Count;
            Count++;
            return temp;
        }

        public void Insert(int index, object? value)
        {
            ValidateInsertIndex(index);
            if (Count == _items.Length)
            {
                if (_items.Length == 0)
                {
                    ArrayResize(ref _items, Count + 4);
                }
                else
                {
                    ArrayResize(ref _items, Count * 2);
                }
            }

            for (int i = Count; i > index; i--)
            {
                _items[i] = _items[i - 1];
            }
            _items[index] = value;
            Count++;
        }

        public void Remove(object? value)
        {
            int index = IndexOf(value);
            if (index != -1)
            {
                RemoveAt(index);
            }
        }

        public void RemoveAt(int index)
        {
            ValidateRemoveAtIndex(index);
            for (int i = index; i < Count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }
            _items[Count - 1] = null;
            Count--;
        }

        public void ValidateInsertIndex(int index)
        {
            if (index < 0 || index > Count)
                throw new ArgumentException("Index should not be bigger than Count or less than 0");
        }

        public int IndexOf(object? value, int startIndex)
        {
            ValidateInsertIndex(startIndex);
            for (int i = startIndex; i < Count; i++)
            {
                if (_items[i] != null)
                {
                    if (_items[i].Equals(value))
                    {
                        return i;
                    }
                }
                else
                {
                    if (_items[i] == null)
                    {
                        return i;
                    }
                }
            }
            return -1;
        }

        public int IndexOf(object? value)
        {
            return IndexOf(value, 0);
        }

        public bool Contains(object? value)
        {
            return IndexOf(value) != -1;

            //if(IndexOf(value) != -1) 
            //    return true;
            //return false;
        }

        public void Clear()
        {
            ArrayResize(ref _items, 0);
            Count = 0;
        }

        public bool IsFixedSize => false;
        public bool IsReadOnly => false;

        public object? this[int index]
        {
            get
            {
                return _items[index];
            }
            set
            {
                _items[index] = value;
            }
        }

        private void ValidateRemoveAtIndex(int index)
        {
            if (index < 0 || index >= Count)
                throw new ArgumentException("Index should not be bigger than Count or less than 0");
        }
    }
}