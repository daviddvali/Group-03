namespace MyDataStructure
{
    public class MyStack
    {
        private object[] _elements = new object[4];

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

        public void Push(object item)
        {
            if (Count == Capacity)
                Array.Resize(ref _elements, Capacity * 2);

            _elements[Count] = item;
            Count++;
        }

        public object Pop()
        {
            if(Count == 0)
                throw new InvalidOperationException("Stack is empty.");

            object item = _elements[Count - 1];
            _elements[Count - 1] = null;
            Count--;

            return item;
        }

        public object Peek()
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

        public bool TryPeek(out object result)
        {
            if(Count == 0)
            {
                result = null;
                return false;
            }

            result = _elements[Count - 1];
            return true;
        }

        public bool TryPop(out object result)
        {
            if (Count == 0)
            {
                result = null;
                return false;
            }

            result = Pop();
            return true;
        }

        public bool Contains(object item)
        {
            for (int i = 0; i < Count; i++)
            {
                if (Equals(_elements[i], item))
                    return true;
            }

            return false;
        }
    }
}
