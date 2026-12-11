using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace Practicum8;

class Practicum8
{
    static void Main()
    {
        //Function
        Print("Hello");

        int sum = Sum(8, 10);
        Console.WriteLine(sum);

        int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8 };
        int summa = Sumelements(nums);
        Console.WriteLine(summa);
    }

    public static void Print(string word)
    {
        Console.WriteLine($"{word}");
    }

    public static int Sum(int num, int num2)
    {
        int res = num + num2;
        return res;
    }

    public static int Sumelements(int[]numbers)
    {
        int sumel = 0;
        foreach (int n in numbers)
        {
            sumel += n;
        }
       return sumel;
    }

}