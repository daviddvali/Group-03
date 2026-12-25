using System.Collections;

namespace G03_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = ["Sandro", "Demetre", "Shalva", "Giorgi"];

            // 1. MyList
            Console.WriteLine("MyList:");
            var list = new MyList();
            foreach (string name in names)
            {
                list.Add(name);
            }
            PrintCollection("After list.Add", list);

            list.Remove("Demetre");
            list.RemoveAt(0);
            PrintCollection("After list.RemoveAt (\"Demetre\" index 0)", list);

            // 2. MyQueue
            Console.WriteLine("\nMyQueue:");
            var queue = new MyQueue();
            foreach (string name in names)
            {
                queue.Enqueue(name);
            }
            PrintCollection("After queue.Enqueue", queue);

            object? dequeued = queue.Dequeue();
            Console.WriteLine($"(Dequeue): {dequeued}");
            PrintCollection("After queue.Dequeue", queue);

            // 3. MyStack
            Console.WriteLine("\nMyStack:");
            var stack = new MyStack();
            foreach (string name in names)
            {
                stack.Push(name);
            }
            PrintCollection("After stack.Push", stack);

            object? popped = stack.Pop();
            Console.WriteLine($"(Pop): {popped}");
            PrintCollection("After stack.Pop", stack);

            // 4. MySet
            Console.WriteLine("\nMySet");
            var set = new MySet();
            foreach (string name in names)
            {
                set.Add(name);
            }
            set.Add("Sandro");
            PrintCollection("After set.Add", set);

            set.Remove("Shalva");
            PrintCollection("After set.Remove (\"Shalva\")", set);

            if (!Console.IsInputRedirected)
            {
                Console.WriteLine("\nEsc Enter...");
                Console.ReadLine();
            }
        }

        private static void PrintCollection(string label, IEnumerable collection)
        {
            Console.Write($"{label}: [");
            bool first = true;
            foreach (object? item in collection)
            {
                if (!first)
                {
                    Console.Write(", ");
                }
                Console.Write(item);
                first = false;
            }
            Console.WriteLine("]");
        }
    }
}
