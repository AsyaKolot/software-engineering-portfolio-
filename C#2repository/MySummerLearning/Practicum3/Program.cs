using System;
namespace practicum;

class practicum3
{
    static void Main()
    {
        Console.WriteLine("Enter number :");
        int user = Convert.ToInt32(Console.ReadLine());
        bool hascar = true;

        if(user >= 5 || !hascar)
        {
            if (!hascar)
            {
                Console.WriteLine("True");
            }
Console.WriteLine("number 5");
        }
        else if( user == 1 && !hascar)
        {
            Console.WriteLine("your number 1");
        }
        else
        {
            Console.WriteLine("Other");
        }
        
    }
}
