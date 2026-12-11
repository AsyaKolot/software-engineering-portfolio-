Random random = new Random();

while (true)
{
    Console.WriteLine("\n=== MY GAMES ===");
    Console.WriteLine("1. Guess the number");
    Console.WriteLine("2. Guess the password");
    Console.WriteLine("3. Exit");
    Console.Write("Choose game (1-3): ");

    int mychoose = int.Parse(Console.ReadLine());

    if (mychoose == 1)
    {
        int game = random.Next(1, 11);
        int a = 3;

        Console.WriteLine("Guess the number from 1 to 10. You have 3 chances:");
        int me = int.Parse(Console.ReadLine());

        while (game != me && a > 1)
        {
            a--;
            Console.WriteLine($"Incorrect! Chances left: {a}");

            if (me < game)
            {
                Console.WriteLine("Hint: The number is bigger!");
            }
            else
            {
                Console.WriteLine("Hint: The number is smaller!");
            }

            me = int.Parse(Console.ReadLine()); 
        }

        if (me == game)
        {
            Console.WriteLine("Yap! You win!");
        }
        else
        {
            Console.WriteLine($"Out of chances! The number was {game}.");
        }
    }
    else if (mychoose == 2)
    {
        int correctpassword = 1234;
        Console.WriteLine("Enter secret password:");
        int mypassword = int.Parse(Console.ReadLine());

        while (mypassword != correctpassword)
        {
            Console.WriteLine("Wrong password! Try again:");
            mypassword = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Yap! Password correct, access granted!");
    }
    else if (mychoose == 3)
    {
        Console.WriteLine("Bye bye!");
        break; 
    }
    else
    {
        Console.WriteLine("Unknown option! Choose 1, 2 or 3.");
    }
}