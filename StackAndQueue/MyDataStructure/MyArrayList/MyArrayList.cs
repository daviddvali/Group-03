using System.Collections;

namespace MyDataStructure.MyArrayList
{
    public class MyArrayList : IList
    {
        private int _count;
        private object?[] _items = new object?[4];

        public int Count => _count;
        public int Capacity => _items.Length;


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
        public bool IsSynchronized => false;
        public object SyncRoot => this;

        public int Add(object? value)
        {
            EnsureCapacity();
            _items[_count++] = value;
            return _count - 1;
        }

        public void Clear()
        {
            Array.Clear(_items, 0, _count);
            _count = 0;
        }

        public bool Contains(object? value) => IndexOf(value) != -1;

        public void CopyTo(Array array, int index)
        {
            //Array.Copy(_items, 0, array, index, _count);

            for (int i = 0; i < _count; i++)
                array.SetValue(_items[i], index + i);
        }

        public IEnumerator GetEnumerator()
        {
            throw new NotImplementedException();
        }

        public int IndexOf(object? value)
        {
            for(int i = 0;i< Count; i++)
            {
                if(object.Equals(_items[i], value)) 
                    return i;
            }
            return -1;
        }

        public void Insert(int index, object? value)
        {
            ValidateIndex(index, allowEnd: true);
            EnsureCapacity();
            ShiftRight(index);
            _items[index] = value;
            _count++;
        }

        public void Remove(object? value)
        {
            int index = IndexOf(value);
            if(index != -1)
                RemoveAt(index);
        }

        public void RemoveAt(int index)
        {
            ValidateIndex(index);
            ShiftLeft(index);
            _count--;
        }

        private void EnsureCapacity()
        {
            if (_count >= Capacity)
                Array.Resize(ref _items, Capacity * 2);
        }

        private void ValidateIndex(int index, bool allowEnd = false)
        {
            int limit = allowEnd ? _count + 1 : _count;

            if (index < 0 || index >= limit)
                throw new ArgumentOutOfRangeException(nameof(index));
        }

        private void ShiftRight(int index)
        {
            for(int i = Count - 1;i >= index; i--)
                _items[i + 1] = _items[i];
        }

        private void ShiftLeft(int index)
        {
            for (int i = index; i < Count - 1; i++)
                _items[i] = _items[i + 1];
            _items[Count - 1] = null;
        }

        private int MaxValue(int[] array)
        {
            int max = array[0];

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > max)
                    max = array[i];
            }

            return max;
        }
    }
}
