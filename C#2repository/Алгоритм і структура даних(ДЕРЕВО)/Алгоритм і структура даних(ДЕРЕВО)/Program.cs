using System;
using System.Collections.Generic;

public class Node
{
    public int Value;
    public Node? Left;
    public Node? Right;

    public Node(int value, Node? left = null, Node? right = null)
    {
        Value = value;
        Left = left;
        Right = right;
    }
}
public class Program
{
    public static List<int> Bfs(Node? root)
    {
        var result = new List<int>();
        if (root == null) return result;

        var queue = new Queue<Node>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            result.Add(current.Value);

            if (current.Left != null) queue.Enqueue(current.Left);
            if (current.Right != null) queue.Enqueue(current.Right);
        }

        return result;
    }
    public static void Main()
    {
        var root = new Node(1,
            new Node(2,
                new Node(4),
                new Node(5, new Node(7))),
            new Node(3,
                null,
                new Node(6))
        );

        Console.WriteLine(string.Join(", ", Bfs(root)));
    }
}