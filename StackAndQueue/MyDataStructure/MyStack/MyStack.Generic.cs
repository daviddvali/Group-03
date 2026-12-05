namespace MyDataStructure.MyStack
{
    public class MyStack<T>
    {
        private T[] _elements = new T[4];

        private int _count = 0;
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

        public int Capacity
        {
            get => _elements.Length;
        }

        public void Push(T item)
        {
            if (Count == Capacity)
                Array.Resize(ref _elements, Capacity * 2);

            _elements[Count] = item;
            Count++;
        }

        public T Pop()
        {
            if (Count == 0)
                throw new InvalidOperationException("Stack is empty.");

            T item = _elements[Count - 1];
            _elements[Count - 1] = default;
            Count--;

            return item;
        }

        public T Peek()
        {
            if (Count == 0)
                throw new InvalidOperationException("Stack is empty.");

            return _elements[Count - 1];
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

            result = _elements[Count - 1];
            return true;
        }

        public bool TryPop(out T result)
        {
            if (Count == 0)
            {
                result = default;
                return false;
            }

            result = Pop();
            return true;
        }

        public bool Contains(T item)
        {
            for (int i = 0; i < Count; i++)
            {
                if (EqualityComparer<T>.Default.Equals(_elements[i], item))
                    return true;
            }

            return false;
        }
    }
}
