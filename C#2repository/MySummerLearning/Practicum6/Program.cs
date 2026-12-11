using System;
using System.Diagnostics.CodeAnalysis;
namespace Practicum6;

class Practicum6
{
    static void Main()
    {
        //Masiv  Array


        //int[] num = new int[20];
        //num[0] = 1;
        //num[1] =2;
        //num[2] = 3;
        //num[3] = 4;
        //Console.WriteLine(num[0]);
        //int[] nums = {4,5,6};
        //nums[0] = 77;
        //Console.WriteLine(nums[0]);

        //for(int i=0; i<nums.Length; i++)
        //{
        //    i = nums[i];
        //    Console.WriteLine($" your elemrnts: {i}");
        //}



        //int[] num = new int[10];
        //int sum = 0;

        //Random random = new Random();
        //for (int i = 0; i < num.Length; i++)
        //{
        //    num[i] = random.Next( -50, 50) ;
        //    Console.WriteLine($"El: {num[i]}");
        //    sum += num[i] ;
        //}
        //Console.WriteLine($"{sum}");



        // Multi Array


        char[,] symb = new char[2, 5];
        symb[0, 0] = 'a';
        Console.WriteLine(symb[0, 0]);


        int[,] index = { { 5, 7 }, { 6, 8 }, { 7, 9 } };

        Console.WriteLine(index[2, 0] );
        Console.WriteLine(index[1, 0]);
    }
}