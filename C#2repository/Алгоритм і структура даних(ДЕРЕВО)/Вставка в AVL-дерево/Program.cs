using System;

public class Node
{
    public int Key;
    public int Height;
    public Node? Left;
    public Node? Right;

    public Node(int key)
    {
        Key = key;
        Height = 1;
    }
}

public class Program
{
    private static int GetHeight(Node? node) => node?.Height ?? 0;

    private static int GetBalance(Node? node) => node == null ? 0 : GetHeight(node.Left) - GetHeight(node.Right);

    private static void UpdateHeight(Node node)
    {
        node.Height = 1 + Math.Max(GetHeight(node.Left), GetHeight(node.Right));
    }

    private static Node RotateRight(Node y)
    {
        Node x = y.Left!;
        Node? t2 = x.Right;

        x.Right = y;
        y.Left = t2;

        UpdateHeight(y);
        UpdateHeight(x);

        return x;
    }

    private static Node RotateLeft(Node x)
    {
        Node y = x.Right!;
        Node? t2 = y.Left;

        y.Left = x;
        x.Right = t2;

        UpdateHeight(x);
        UpdateHeight(y);

        return y;
    }

    public static Node Insert(Node? root, int key)
    {
        if (root == null) return new Node(key);

        if (key < root.Key)
            root.Left = Insert(root.Left, key);
        else if (key > root.Key)
            root.Right = Insert(root.Right, key);
        else
            return root;

        UpdateHeight(root);
        int balance = GetBalance(root);

        if (balance > 1 && key < root.Left!.Key)
            return RotateRight(root);

        if (balance < -1 && key > root.Right!.Key)
            return RotateLeft(root);

        if (balance > 1 && key > root.Left!.Key)
        {
            root.Left = RotateLeft(root.Left!);
            return RotateRight(root);
        }

        if (balance < -1 && key < root.Right!.Key)
        {
            root.Right = RotateRight(root.Right!);
            return RotateLeft(root);
        }

        return root;
    }

    private static string FormatTree(Node? node)
    {
        if (node == null) return "—";
        if (node.Left == null && node.Right == null) return $"{node.Key}";
        return $"{node.Key}({FormatTree(node.Left)}, {FormatTree(node.Right)})";
    }

    public static void Main()
    {
        int[] keys = { 30, 10, 20 };
        Node? root = null;

        foreach (int key in keys)
        {
            root = Insert(root, key);
        }

        Console.WriteLine($"Дерево: {FormatTree(root)}");
        Console.WriteLine($"Висота: {GetHeight(root)}");
    }
}