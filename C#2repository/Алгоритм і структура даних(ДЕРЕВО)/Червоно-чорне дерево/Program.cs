using System;

public class Node
{
    public int Key;
    public bool IsRed;
    public Node? Left;
    public Node? Right;

    public Node(int key, bool isRed, Node? left = null, Node? right = null)
    {
        Key = key;
        IsRed = isRed;
        Left = left;
        Right = right;
    }
}
public class Program
{
    public static bool IsRedBlack(Node? root)
    {
        if (root == null) return true;
        if (root.IsRed) return false;
        return Check(root, int.MinValue, int.MaxValue) != -1;
    }
    private static int Check(Node? node, int min, int max)
    {
        if (node == null) return 1;

        if (node.Key <= min || node.Key >= max) return -1;

        if (node.IsRed)
        {
            if ((node.Left != null && node.Left.IsRed) || (node.Right != null && node.Right.IsRed))
                return -1;
        }

        int leftBlackHeight = Check(node.Left, min, node.Key);
        int rightBlackHeight = Check(node.Right, node.Key, max);

        if (leftBlackHeight == -1 || rightBlackHeight == -1 || leftBlackHeight != rightBlackHeight)
            return -1;

        return leftBlackHeight + (node.IsRed ? 0 : 1);
    }

    public static void Main()
    {
        var validTree = new Node(13, false,
            new Node(8, true,
                new Node(1, false,
                    null,
                    new Node(6, true)),
                new Node(11, false)),
            new Node(17, true,
                new Node(15, false),
                new Node(25, false,
                    new Node(22, true),
                    new Node(27, true)))
        );

        var invalidTree = new Node(10, false,
            new Node(5, true,
                new Node(2, true),
                null),
            new Node(15, false)
        );

        Console.WriteLine(IsRedBlack(validTree));
        Console.WriteLine(IsRedBlack(invalidTree));
    }
}