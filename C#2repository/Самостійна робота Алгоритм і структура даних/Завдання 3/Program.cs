using System;
using System.Collections.Generic;

class Program
{
    static void Main()

    {
        static Queue<int> ParseQueue(string input)
        {
            Queue<int> queue = new Queue<int>();

            if (string.IsNullOrWhiteSpace(input))
            {
                return queue;
            }
            string[] tokens = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                if (int.TryParse(token, out int number))
                {
                    queue.Enqueue(number);
                }
            }
            return queue;
        }

        string line1 = Console.ReadLine() ?? "";
        string line2 = Console.ReadLine() ?? "";

        Queue<int> q1 = ParseQueue(line1);
        Queue<int> q2 = ParseQueue(line2);

        string q1OriginalText = PrintQueue(q1);
        string q2OriginalText = PrintQueue(q2);

        bool areEqual = CheckCyclicMatch(q1, q2);

        Console.WriteLine(areEqual ? "True" : "False");
        Console.WriteLine($"Перша: {q1OriginalText}");
        Console.WriteLine($"Друга: {q2OriginalText}");
    }
    static bool CheckCyclicMatch(Queue<int> q1, Queue<int> q2)
    {
        if (q1.Count != q2.Count)
        {
            return false;
        }
        if (q1.Count == 0)
        {
            return true;
        }

        int count = q1.Count;
        bool foundMatch = false;

        for (int i = 0; i < count; i++)
        {
            if (!foundMatch && AreQueuesEqual(q1, q2))
            {
                foundMatch = true;
            }
            int firstElement = q1.Dequeue();
            q1.Enqueue(firstElement);
        }
        return foundMatch;
    }
    static bool AreQueuesEqual(Queue<int> q1, Queue<int> q2)
    {
        var array1 = q1.ToArray();
        var array2 = q2.ToArray();

        for (int i = 0; i < array1.Length; i++)
        {
            if (array1[i] != array2[i])
            {
                return false;
            }
        }
        return true;
    }

  
    static string PrintQueue(Queue<int> queue)
    {
        return $"[{string.Join(", ", queue)}]";
    }
}