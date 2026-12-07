namespace MyDataStructure.MyQueue
{
    public class Queue
    {
        private object[] _elements = new object[4];
        private int _count = 0;

        private int _front = -1, _rear = -1;

        public int Capacity => _elements.Length;

        public int Count => _count;

        public void Enqueue(object item)
        {
            if (IsFull())
                Resize();

            if (IsEmpty())
                _front = 0;

            _rear = _rear + 1 == Capacity ? 0 : _rear + 1;

            _elements[_rear] = item;
            _count++;
        }

        public object Dequeue()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Queue is empty.");

            object item = _elements[_front];
            _elements[_front] = null;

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

        public object Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Queue is empty.");

            return _elements[_front];
        }

        public void Clear()
        {
            if (IsEmpty())
                return;

            if (_front > _rear)
            {
                Array.Clear(_elements, _front, Capacity - _front);
                Array.Clear(_elements, 0, _rear + 1);
            }
            else
                Array.Clear(_elements, _front, _count);

            _front = -1;
            _rear = -1;
            _count = 0;
        }

        public bool TryPeek(out object result)
        {
            if (IsEmpty())
            {
                result = null;
                return false;
            }

            result = _elements[_front];
            return true;
        }

        public bool TryDequeue(out object result)
        {
            if (IsEmpty())
            {
                result = null;
                return false;
            }

            result = Dequeue();
            return true;
        }

        private void Resize()
        {
            object[] newArray = new object[Capacity * 2];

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