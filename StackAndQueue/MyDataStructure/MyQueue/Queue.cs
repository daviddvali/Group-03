namespace MyDataStructure.MyQueue
{
    public class Queue
    {
        private object[] _elements = new object[4];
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
        public void Enqueue(object item)
        {
            if (Count == Capacity)
                Array.Resize(ref _elements, Capacity * 2);

            _elements[Count] = item;
            Count++;
        }

        public object Dequeue()
        {
            if (Count == 0)
                throw new InvalidOperationException("Queue is empty.");

            object item = _elements[0];

            Array.Copy(_elements, 1, _elements, 0, Count - 1);

            Count--;
            _elements[Count] = null;

            return item;
        }

        public object Peek()
        {
            if(Count == 0)
                throw new InvalidOperationException("Queue is empty.");
            return _elements[0];
        }

        public void Clear()
        {
            Array.Clear(_elements, 0, Count);
            Count = 0;
        }

        public bool TryPeek(out object result)
        {
            if(Count == 0)
            {
                result = null;
                return false;
            }
            result = _elements[0];
            return true;
        }

        public bool TryDequeue(out object result)
        {
            if (Count == 0)
            {
                result = null;
                return false;
            }

            result = Dequeue();
            return true;
        }

    }
}
