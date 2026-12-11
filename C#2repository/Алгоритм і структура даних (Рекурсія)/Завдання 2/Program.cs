using System;
using System.Numerics;

int[] values = { 2, -3, 5 };

Console.WriteLine(Sum(values, 0));            
Console.WriteLine(Sum(values, 1));            
Console.WriteLine(Sum(values, 3));             
Console.WriteLine(Sum(Array.Empty<int>(), 0)); 

double[] fractions = { 1.5, -0.5, 2.0 };
Console.WriteLine(Sum(fractions, 0));          

static T Sum<T>(T[] values, int index) where T : INumber<T>
{
    if (index >= values.Length)
    {
        return T.Zero;
    }
    return values[index] + Sum(values, index + 1);
}