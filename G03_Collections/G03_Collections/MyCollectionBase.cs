using System.Collections;

namespace G03_Collections;

abstract class MyCollectionBase : ICollection
{
    public int Count { get; protected set; } 

    public void CopyTo(Array array, int index)
    {
        throw new NotImplementedException();
    }

    public IEnumerator GetEnumerator()
    {
        throw new NotImplementedException();
    }

    public bool IsSynchronized => true;
    public object SyncRoot => this;
}
