using MyDataStructure.MyList;
using System.Collections;

namespace MyDataStructure.MyArrayList;

public class MyArrayList : MyList<object?>, IList
{
    public bool IsFixedSize => false;

    int IList.Add(object? value)
    {
        Add(value);
        return Count - 1;
    }

    void IList.Remove(object? value) => Remove(value);
}
