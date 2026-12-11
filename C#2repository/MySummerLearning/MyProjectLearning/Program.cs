Random random = new Random();

while (true)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("========================================================================================");
    Console.WriteLine("My final project (all of my programs) ");
    Console.WriteLine("Choose program");
    Console.WriteLine("1. Caculator");
    Console.WriteLine("2. ATM");
    Console.WriteLine("3. Game_Guess the number");
    Console.WriteLine("4. Student program");
    Console.WriteLine("5. Your favorite programming language ");
    Console.WriteLine("6. multiplication table for a number");
    Console.WriteLine("7. Exit");
    Console.WriteLine("========================================================================================");
    Console.ResetColor();

    int myChoice = int.Parse(Console.ReadLine());


    switch (myChoice)
    {
        case 1:
    while (true)
        {
            Console.WriteLine("Write number:___");        
            Console.WriteLine("Choose your action");
            Console.WriteLine("1. (+)");
            Console.WriteLine("2. (-)");
            Console.WriteLine("3. (*)");
            Console.WriteLine("4. (/)");
            Console.WriteLine("5. Exit");

            int mychoice = int.Parse(Console.ReadLine());

            Console.WriteLine("First number");
            int number1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Second number");
            int number2 = int.Parse(Console.ReadLine());

            if (mychoice == 1)
            {
                int a = number1 + number2;
                Console.WriteLine($"{number1} + {number2} = {a}");
            }
            else if (mychoice == 2)
            {
                int a = number1 - number2;
                Console.WriteLine($"{number1} - {number2} = {a}");
            }
            else if (mychoice == 3)
            {
                int a = number1 * number2;
                Console.WriteLine($"{number1} * {number2} = {a}");
            }
            else if (mychoice == 4)
            {
                int a = number1 / number2;
                Console.WriteLine($"{number1} / {number2} = {a}");
            }
            else if (mychoice == 5)
                {
                    break;
                }              

        }
            break;
        case 2:
            while (true)
            {
                Console.WriteLine("Write your PIN:");
                Console.WriteLine("You have 3");
                Console.WriteLine("You ");
            }
                break;

        case 3:
            while (true)
            {
                Console.WriteLine("Game guess the number");

                Random ran = new Random();
                int ranNumber = ran.Next(0, 11);
                int myNumber = int.Parse(Console.ReadLine());
                if (ranNumber != myNumber)
                { 

                }
            }

            break;
        case 4:


            break;

        case 5:


            break;
        case 6:


            break;
        case 7:


            break;


    }
 }
        