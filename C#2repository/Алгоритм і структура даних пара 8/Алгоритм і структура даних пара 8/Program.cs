using System;
using System.Collections.Generic;

public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;

    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
public class Program
{
    public static void Preorder(TreeNode root, List<int> result)
    {
        if (root == null) return;

        result.Add(root.val);
        Preorder(root.left, result);
        Preorder(root.right, result);
    }
    public static void Inorder(TreeNode root, List<int> result)
    {
        if (root == null) return;

        Inorder(root.left, result);
        result.Add(root.val);
        Inorder(root.right, result);
    }
    public static void Postorder(TreeNode root, List<int> result)
    {
        if (root == null) return;

        Postorder(root.left, result);
        Postorder(root.right, result);
        result.Add(root.val);
    }
    public static void Main()
    {
        TreeNode root = new TreeNode(1);
        root.left = new TreeNode(2);
        root.right = new TreeNode(3);
        root.left.left = new TreeNode(4);
        root.left.right = new TreeNode(5);

        List<int> resPre = new List<int>();
        Preorder(root, resPre);

        List<int> resIn = new List<int>();
        Inorder(root, resIn);

        List<int> resPost = new List<int>();
        Postorder(root, resPost);

        Console.WriteLine("Preorder:  [" + string.Join(", ", resPre) + "]");
        Console.WriteLine("Inorder:   [" + string.Join(", ", resIn) + "]");
        Console.WriteLine("Postorder: [" + string.Join(", ", resPost) + "]");
    }
}