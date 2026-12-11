using System;
class Practicum
{
    static void Main()
    {
        int number = 10;
        Console.WriteLine(number);
        number = 5;
        Console.WriteLine(number);
        // 
        //
        uint num1 = 1; // just 0 < number 
        byte num2 = 0;
        short num3 = 32560;
        int num4 = 0;
        long num5 = 0;


        // whith dot 

        float num6 = 0.347f;
        double num7 = 0.743567;

        // Other 

        string word = " Hello";
        char sym = 'A'; // only one symbol
        bool isHappy = true;
        bool notHappy = false;


        //Mini program
        int user1, user2;
        user1 = Convert.ToInt32(Console.ReadLine());
        user2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"{user1} {user2}");
    }
}
