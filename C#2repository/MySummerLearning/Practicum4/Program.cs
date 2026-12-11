using System;
namespace practicum4;

class Practicum4
{
    static void Main()
    {
        short user = Convert.ToInt16(Console.ReadLine());

        switch (user)
        {
            case 0:

                Console.WriteLine("Your 0");
                break;
            case 1:
                Console.WriteLine("Your 1");
                break;
            default:
                Console.WriteLine("Null");
                break;
        }
    }
}