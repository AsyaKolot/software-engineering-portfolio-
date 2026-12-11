using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
        {
            Console.WriteLine(0);
            return;
        }
        var numbers = Console.ReadLine()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToHashSet();

        int maxLength = 0;

        foreach (int num in numbers)
        {
            if (!numbers.Contains(num - 1))
            {
                int currentNum = num;
                int currentLength = 1;
                while (numbers.Contains(currentNum + 1))
                {
                    currentNum++;
                    currentLength++;
                }

                maxLength = Math.Max(maxLength, currentLength);
            }
        }

        Console.WriteLine(maxLength);
    }
}