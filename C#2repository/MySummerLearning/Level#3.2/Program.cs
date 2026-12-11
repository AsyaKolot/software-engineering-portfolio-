
Console.WriteLine("Вкажіть ваше повне ПІБ :");
string PIB = Console.ReadLine();

Console.WriteLine("Вкажіть вашу оцінку :");
int rating = int.Parse(Console.ReadLine());

if (rating < 60 && rating > 0)
{
    Console.WriteLine($"{PIB} не склав");
}
else if (rating > 60 && rating <= 100)
        {
    if (rating > 60 && rating <= 75) 
    {
        Console.WriteLine($"{PIB} склав/ла у тебе 3. Вітаю!");
    }
    else if(rating > 75 && rating <=90) 
    {
        Console.WriteLine($"{PIB} склав/ла у тебе 4. Вітаю!");
    }
     else if (rating > 90 && rating <=100) 
    {
        Console.WriteLine($"{PIB}склав/ла у тебе 5. Вітаю!");
    }

}
