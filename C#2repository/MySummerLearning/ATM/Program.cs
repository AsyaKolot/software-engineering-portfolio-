Console.WriteLine("Введіть ПІН для входу:");
int correctPIN = 8888;
int myChanches = 3;
int exit = int.Parse(Console.ReadLine());

while (correctPIN != exit && myChanches > 1)
{
    myChanches--;
    Console.WriteLine($"Невірний ПІН! Залишилося спроб: {myChanches}");
    exit = int.Parse(Console.ReadLine());
}

if (exit == correctPIN)
{
    Console.WriteLine("Вітаю, ви увійшли!");
}
else
{
    Console.WriteLine("Ваші спроби скінчились. Доступ заблоковано!");
}