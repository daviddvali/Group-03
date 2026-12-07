namespace MyDataStructure.MyStack
{
    public class MyStack
    {
        private object[] _elements = new object[4];

        private int _count = 0;
        public int Count => _count;

        public int Capacity
        {
            get => _elements.Length;
        }

        public void Push(object item)
        {
            if (_count == _elements.Length)
                Array.Resize(ref _elements, _elements.Length * 2);

            _elements[_count++] = item;
        }

        public object Pop()
        {
            if (_count == 0)
                throw new InvalidOperationException("Stack is empty.");

            object item = _elements[--_count];
            _elements[_count] = null;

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
            _count = 0;
        }

        public bool TryPeek(out object result)
        {
            if(_count == 0)
            {
                result = null;
                return false;
            }

            result = _elements[_count - 1];
            return true;
        }

        public bool TryPop(out object result)
        {
            if (_count == 0)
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
