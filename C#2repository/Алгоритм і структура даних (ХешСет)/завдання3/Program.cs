using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string input = Console.ReadLine();

        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("NONE");
            return;
        }

        var counts = new Dictionary<char, int>();
        foreach (char c in input)
        {
            counts[c] = counts.GetValueOrDefault(c) + 1;
        }
        foreach (char c in input)
        {
            if (counts[c] == 1)
            {
                Console.WriteLine(c);
                return;
            }
        }
        Console.WriteLine("NONE");
    }
}