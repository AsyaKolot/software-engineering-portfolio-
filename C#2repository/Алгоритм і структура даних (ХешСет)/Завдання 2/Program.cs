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
        var counts = new Dictionary<int, int>();
        var numbers = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (var s in numbers)
        {
            int num = int.Parse(s);
            counts[num] = counts.GetValueOrDefault(num) + 0 + 1;
        }
        Console.WriteLine(counts.Count);
        foreach (var pair in counts.OrderBy(kv => kv.Key))
        {
            Console.WriteLine($"{pair.Key} {pair.Value}");
        }
    }
}