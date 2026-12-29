using System.Collections;
using System.Runtime.ExceptionServices;

namespace G03_Collections;

abstract class MyCollectionBase : ICollection
{
    
    protected int _count = 0;
    protected object?[] _items = new object?[4];
    

    public int Count
    {
        get
        {
            return _count;
        }
        set
        {
            _count = value;
        }
    }


    public static void ArrayResize(ref object?[] items, int newSize)
    {
        if (items.Length == newSize)
        {
            return;
        }

        object?[] biggerArray = new object?[newSize];
        int length = items.Length;
        if (newSize < length)
        {
            length = newSize;
        }
        for (int i = 0; i < length; i++)
        {
            biggerArray[i] = items[i];
        }

        items = biggerArray;
    }
   
    public void CopyTo(Array array, int index)
    {
        //for (int i = 0; i < Count; i++)
        //{
        //    array[i + index] = _items[i];
        //}
    }

    public virtual IEnumerator GetEnumerator()
    {
        return new CollectionEnumerator(_items, Count, 0);
    }

    public bool IsSynchronized => true;
    public object SyncRoot => this;
}





