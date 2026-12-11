Console.WriteLine("Вгадай число від 1 до 10");
Random random = new Random();
int secretNumer = random.Next(0, 11);
int myNumber = int.Parse(Console.ReadLine());

while (secretNumer != myNumber)
{
    if (secretNumer > myNumber) { Console.WriteLine("Число , більше за загадане спробуй ще"); }
    else { Console.WriteLine("Число менше за загадане спробуй ще"); }
    myNumber = int.Parse(Console.ReadLine());
}
Console.WriteLine("Ви вгадали Ураааа");