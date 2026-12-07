using System.Runtime.CompilerServices;

namespace MyDataStructure.MyQueue
{
    public class Queue<T>
    {
        private T[] _elements = new T[4];
        private int _count = 0;

        int _front = -1, _rear = -1;
        public int Capacity => _elements.Length;

        public int Count => _count;
        public void Enqueue(T item)
        {
            if (IsFull())
                Resize();

            if (IsEmpty())
                _front = 0;

            _rear = _rear + 1 == Capacity ? 0 : _rear + 1;

            _elements[_rear] = item;
            _count++;
        }

        public T Dequeue()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Queue is empty.");

            T item = _elements[_front];

            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                _elements[_front] = default;

            _count--;

            if (_count == 0)
            {
                _front = -1;
                _rear = -1;
            }
            else
                _front = _front + 1 == Capacity ? 0 : _front + 1;

            return item;
        }

        public T Peek()
        {
            if (Count == 0)
                throw new InvalidOperationException("Queue is empty.");
            return _elements[_front];
        }

        public void Clear()
        {
            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                Array.Clear(_elements, 0, Capacity);

            _front = -1;
            _rear = -1;
            _count = 0;
        }

        public bool TryPeek(out T result)
        {
            if (IsEmpty())
            {
                result = default;
                return false;
            }
            result = _elements[_front];
            return true;
        }

        public bool TryDequeue(out T result)
        {
            if (IsEmpty())
            {
                result = default;
                return false;
            }

            result = Dequeue();
            return true;
        }

        private void Resize()
        {
            T[] newArray = new T[Capacity * 2];

            if (_front > _rear)
            {
                Array.Copy(_elements, _front, newArray, 0, Capacity - _front);
                Array.Copy(_elements, 0, newArray, Capacity - _front, _rear + 1);

            }
            else
                Array.Copy(_elements, _front, newArray, 0, _count);

            _front = 0;
            _rear = _count - 1;
            _elements = newArray;
        }

        private bool IsFull() => _count == Capacity;

        private bool IsEmpty() => _count == 0;
    }
}
