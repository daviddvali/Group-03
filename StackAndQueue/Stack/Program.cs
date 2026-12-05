using MyDataStructure.MyStack;

namespace Stack
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyStack stack = new MyStack();
            MyStack<double> myGenericStack = new MyStack<double>();

            stack.Push("Hello");
            stack.Push("World");
            stack.Push(12);

            myGenericStack.Push(3.14);
            myGenericStack.Push(2.71);
        }
    }
}