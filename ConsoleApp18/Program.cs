using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // Задание 1
        Console.WriteLine(Max3(1, 5, 3));
        Console.WriteLine(Max3(2.5, 1.1, 3.7));

        // Задание 2
        Console.WriteLine(Min3(1, 5, 3));
        Console.WriteLine(Min3(2.5, 1.1, 3.7));

        // Задание 3
        int[] arr = { 1, 2, 3, 4, 5 };
        Console.WriteLine(Sum(arr));

        double[] arr2 = { 1.5, 2.5, 3.0 };
        Console.WriteLine(Sum(arr2));

        // Задание 4
        MyStack<int> stack = new MyStack<int>();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        Console.WriteLine(stack.Peek());
        Console.WriteLine(stack.Pop());
        Console.WriteLine(stack.Count);

        // Задание 5
        MyQueue<string> queue = new MyQueue<string>();
        queue.Enqueue("A");
        queue.Enqueue("B");
        queue.Enqueue("C");

        Console.WriteLine(queue.Peek());
        Console.WriteLine(queue.Dequeue());
        Console.WriteLine(queue.Count);

        // Задание 6
        List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6 };

        var result = FilterByTwoCriteria(nums, x => x > 2, x => x % 2 == 0);

        foreach (var x in result)
            Console.Write(x + " ");

        Console.WriteLine();
    }

    // Задание 1
    static T Max3<T>(T a, T b, T c) where T : IComparable<T>
    {
        T max = a;
        if (b.CompareTo(max) > 0) max = b;
        if (c.CompareTo(max) > 0) max = c;
        return max;
    }

    // Задание 2
    static T Min3<T>(T a, T b, T c) where T : IComparable<T>
    {
        T min = a;
        if (b.CompareTo(min) < 0) min = b;
        if (c.CompareTo(min) < 0) min = c;
        return min;
    }

    // Задание 3
    static T Sum<T>(T[] arr)
    {
        dynamic sum = 0;
        foreach (var x in arr)
            sum += x;
        return sum;
    }

    // Задание 6
    static IEnumerable<T> FilterByTwoCriteria<T>(
        IEnumerable<T> source,
        Func<T, bool> p1,
        Func<T, bool> p2)
    {
        foreach (var item in source)
        {
            if (p1(item) && p2(item))
                yield return item;
        }
    }
}

// Задание 4
class MyStack<T>
{
    private List<T> data = new List<T>();

    public void Push(T item)
    {
        data.Add(item);
    }

    public T Pop()
    {
        T item = data[data.Count - 1];
        data.RemoveAt(data.Count - 1);
        return item;
    }

    public T Peek()
    {
        return data[data.Count - 1];
    }

    public int Count
    {
        get { return data.Count; }
    }
}

// Задание 5
class MyQueue<T>
{
    private Queue<T> data = new Queue<T>();

    public void Enqueue(T item)
    {
        data.Enqueue(item);
    }

    public T Dequeue()
    {
        return data.Dequeue();
    }

    public T Peek()
    {
        return data.Peek();
    }

    public int Count
    {
        get { return data.Count; }
    }
}