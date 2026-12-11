while (true)
{
    Console.WriteLine("\n--- Оберіть дію ---");
    Console.WriteLine("1. Додавання");
    Console.WriteLine("2. Віднімання");
    Console.WriteLine("3. Множення");
    Console.WriteLine("4. Ділення");
    Console.WriteLine("5. Вийти з калькулятора");
    Console.Write("Обери варіант (1-5): ");

    int myChoise = int.Parse(Console.ReadLine());

    if (myChoise == 5)
    {
        Console.WriteLine("Bye bye!");
        break; 
    }

    if (myChoise >= 1 && myChoise <= 4)
    {
        Console.Write("Введи перше число: ");
        double first = double.Parse(Console.ReadLine());

        Console.Write("Введи друге число: ");
        double second = double.Parse(Console.ReadLine());

        if (myChoise == 1)
        {
            Console.WriteLine($"{first} + {second} = {first + second}");
        }
        else if (myChoise == 2)
        {
            Console.WriteLine($"{first} - {second} = {first - second}");
        }
        else if (myChoise == 3)
        {
            Console.WriteLine($"{first} * {second} = {first * second}");
        }
        else if (myChoise == 4)
        {
            if (second == 0)
            {
                Console.WriteLine("Помилка! На нуль ділити не можна.");
            }
            else
            {
                Console.WriteLine($"{first} / {second} = {first / second}");
            }
        }
    }
    else
    {
        Console.WriteLine("Некоректний вибір! Оберіть число від 1 до 5.");
    }
}