using System;
namespace practicum;
class practicum2
{
    static void Main()
    {
        Console.Write("Enter number:");
        float r = float.Parse(Console.ReadLine());
        double area = Math.PI * Math.Pow(r, 2);
        
        //result = r + 10f;
        //result += 5f;
        //result--;
        Console.WriteLine($"Result:{area} ");
        
    }
}
