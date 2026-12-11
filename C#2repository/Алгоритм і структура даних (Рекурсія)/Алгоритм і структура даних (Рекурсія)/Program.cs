using System;

Console.WriteLine(DigitCount(0));          
Console.WriteLine(DigitCount(7));         
Console.WriteLine(DigitCount(42));         
Console.WriteLine(DigitCount(1050));       
Console.WriteLine(DigitCount(2147483647)); 

static int DigitCount(int n)
{
    if (n < 10)
    {
        return 1;
    }
    return 1 + DigitCount(n / 10);
}