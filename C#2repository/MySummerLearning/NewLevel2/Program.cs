//Level 2.1

//const double pi = 3.14;
//double R = int.Parse(Console.ReadLine());
//double s = pi * R * R;
//Console.WriteLine($"S = {s}");

//Level 2.2
//int ttt = 0;
//for (int i = 0; i < 10; i++)
//{
//    int bonus = 15;
//    ttt += bonus;

//    Console.WriteLine($"{ttt}" );
//}

//Level2.3

using System;
namespace GameC
{
    class Game
    {
        public const string gametitle = "C#";
        public readonly int MaxLevel;

        public Game(int maxLevel)
        {
            MaxLevel = maxLevel;
        }

    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine($"Назва гри: {Game.gametitle}");

            Game config = new Game(100);

            Console.WriteLine($"Максимальний рівень: {config.MaxLevel}");
        }
    }

}

