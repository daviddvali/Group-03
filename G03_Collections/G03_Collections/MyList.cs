using System.Collections;

namespace G03_Collections
{
    class MyList : MyCollectionBase, IList
    {
        public int Add(object? value)
        {
            throw new NotImplementedException();
        }
        
        public void Insert(int index, object? value)
        {
            throw new NotImplementedException();
        }

        public void Remove(object? value)
        {
            throw new NotImplementedException();
        }

        public void RemoveAt(int index)
        {
            throw new NotImplementedException();
        }

        public bool Contains(object? value)
        {
            throw new NotImplementedException();
        }

        public int IndexOf(object? value)
        {
            throw new NotImplementedException();
        }

        public int IndexOf(object? value, int startIndex)
        {
            throw new NotImplementedException();
        }

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public object? this[int index]
        {
            get => throw new NotImplementedException(); 
            set => throw new NotImplementedException(); 
        }

        public bool IsFixedSize => false;
        public bool IsReadOnly => false;
    }
}
