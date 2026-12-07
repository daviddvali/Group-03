using System.Runtime.CompilerServices;

namespace MyDataStructure.MyStack
{
    public class MyStack<T>
    {
        private T[] _elements = new T[4];
        private int _count = 0;

        public int Count => _count;

        public int Capacity => _elements.Length;

        public void Push(T item)
        {
            if (_count == _elements.Length)
                Array.Resize(ref _elements, _elements.Length * 2);

            _elements[_count++] = item;
        }

        public T Pop()
        {
            if (_count == 0)
                throw new InvalidOperationException("Stack is empty.");

            T item = _elements[--_count];

            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                _elements[_count] = default;

            return item;
        }

        public T Peek()
        {
            if (_count == 0)
                throw new InvalidOperationException("Stack is empty.");

            return _elements[_count - 1];
        }

        public void Clear()
        {
            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                Array.Clear(_elements, 0, _count);

            _count = 0;
        }

        public bool TryPeek(out T result)
        {
            if (_count == 0)
            {
                result = default;
                return false;
            }

            result = _elements[_count - 1];
            return true;
        }

        public bool TryPop(out T result)
        {
            if (_count == 0)
            {
                result = default;
                return false;
            }

            result = _elements[--_count];

            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                _elements[_count] = default;

            return true;
        }

        public bool Contains(T item)
        {
            EqualityComparer<T> comparer = EqualityComparer<T>.Default;

            for (int i = _count - 1; i >= 0; i--)
            {
                if (comparer.Equals(_elements[i], item))
                    return true;
            }

            return false;
        }
    }
}