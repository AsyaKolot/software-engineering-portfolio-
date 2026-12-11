using System;
using System.Collections.Generic;
namespace Practicum6;

    class Practicum6
{
    static void Main()
    {
        //FOREACH

        //int[,] nums = { {6, 7, 8 }, { 9, 9, 0 } };
        //foreach (int a in nums)
        //    Console.WriteLine(a);


        //Colections / Generics

        List<int> nums = new List<int> { 1, 2, 3, 4};
        nums.Add(5);
        nums.Add(6);
        nums.Add(7);


        nums.Remove(6);
        nums.Sort();
        nums.Reverse();

        nums[0] = 9;

        foreach (int a in nums)
        {
            Console.WriteLine(a);
        }
    }
}