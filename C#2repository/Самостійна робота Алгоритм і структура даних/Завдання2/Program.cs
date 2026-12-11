using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    class CharCount
    {
        public char Character;
        public int Count;

        public CharCount(char character, int count)
        {
            Character = character;
            Count = count;
        }
    }
    static void Main()
    {
        string s = Console.ReadLine() ?? "";
        string kInput = Console.ReadLine();

        if (!int.TryParse(kInput, out int k) || k < 2)
        {
            return;
        }
        Stack<CharCount> stack = new Stack<CharCount>();

        foreach (char c in s)
        {
            if (stack.Count > 0 && stack.Peek().Character == c)
            {
                stack.Peek().Count++;
                if (stack.Peek().Count == k)
                {
                    stack.Pop();
                }
            }
            else
            {
                stack.Push(new CharCount(c, 1));
            }
        }
        StringBuilder resultBuilder = new StringBuilder();
        var items = stack.ToArray();
        Array.Reverse(items);

        foreach (var item in items)
        {
            resultBuilder.Append(item.Character, item.Count);
        }
        Console.WriteLine($"\"{resultBuilder}\"");
    }
}