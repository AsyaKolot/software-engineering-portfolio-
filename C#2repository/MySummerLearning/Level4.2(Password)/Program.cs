Console.WriteLine("Привіт користувачу давай увійдемо в систему , введи пароль");
string mypassword = "aaaaaa8888";
string password = Console.ReadLine();
while (mypassword != password)
{
    Console.WriteLine("Повторіть спробу парольне вірний ");
     password = Console.ReadLine();
}
Console.WriteLine("Вітаю ви увійшли !");