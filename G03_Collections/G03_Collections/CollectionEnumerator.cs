using System;
using System.Collections;
using System.Runtime.ExceptionServices;
using System.Text;

namespace G03_Collections
{
    public class CollectionEnumerator : IEnumerator
    {
        private object?[] _items;
        private int _index = -1;
        private int _count;
        private int _firsElementIndex;

        public CollectionEnumerator(object?[] items, int count, int firstElementIndex)
        {
            _items = items;
            _count = count;
            _firsElementIndex = firstElementIndex;
        }

        public bool MoveNext()
        {
            if (_index < _count)
            {
                _index++;
                return true;
            }

            return false;
        }

        public object Current
        {
            get
            {
                if (_index < 0 || _index >= _count)
                {
                    throw new InvalidOperationException("Enumeration has either not started or has already finished.");
                }
                return _items[_index + _firsElementIndex];
            }
        }

        public void Reset()
        {
            _index = -1;
        }
    }
}
