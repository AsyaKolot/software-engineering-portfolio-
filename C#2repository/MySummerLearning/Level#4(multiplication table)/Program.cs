Console.WriteLine("Введіть своє число і ми напишемо для нього табличку множення");
int mychoise = int.Parse(Console.ReadLine());

for (int i = 0 ; i <= 10 ; i++)
{
    int a = mychoise * i;
    Console.WriteLine($"Ваше число {mychoise} * {i} = {a}");
        }