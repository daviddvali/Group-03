namespace MyDataStructure.MyQueue
{
    public class Queue<T>
    {
        private T[] _elements = new T[4];
        private int _count = 0;

        public int Capacity
        {
            get => _elements.Length;
        }

        public int Count
        {
            get => _count;
            private set
            {
                if (value < 0)
                    throw new InvalidOperationException("Count cannot be negative.");
                _count = value;
            }
        }
        public void Enqueue(T item)
        {
            if (Count == Capacity)
                Array.Resize(ref _elements, Capacity * 2);

            _elements[Count] = item;
            Count++;
        }

        public T Dequeue()
        {
            if (Count == 0)
                throw new InvalidOperationException("Queue is empty.");

            T item = _elements[0];

            Array.Copy(_elements, 1, _elements, 0, Count - 1);

            Count--;
            _elements[Count] = default;

            return item;
        }

        public T Peek()
        {
            if (Count == 0)
                throw new InvalidOperationException("Queue is empty.");
            return _elements[0];
        }

        public void Clear()
        {
            Array.Clear(_elements, 0, Count);
            Count = 0;
        }

        public bool TryPeek(out T result)
        {
            if (Count == 0)
            {
                result = default;
                return false;
            }
            result = _elements[0];
            return true;
        }

        public bool TryDequeue(out T result)
        {
            if (Count == 0)
            {
                result = default;
                return false;
            }

            result = Dequeue();
            return true;
        }

    }
}
