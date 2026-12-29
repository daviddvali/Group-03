using System.Collections;

namespace G03_Collections;

class MyQueue : MyCollectionBase
{

    protected int _firstElementIndex = 0;

    public void Enqueue(object item)
    {
        if (Count == _items.Length)
        {
            ArrayResize(ref _items, 2 * _items.Length);
        }

        _items[_firstElementIndex + base.Count] = item;
        Count++;
    }

    public object Dequeue()
    {

        object temp = _items[_firstElementIndex];
        _items[_firstElementIndex] = null;
        _firstElementIndex++;
        Count--;
        return temp;
    }

    public object Peek()
    {
        return _items[_firstElementIndex];
    }

    public override IEnumerator GetEnumerator()
    {
        return new CollectionEnumerator(_items, Count, _firstElementIndex);
    }

}



