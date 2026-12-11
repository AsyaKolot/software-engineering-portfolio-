Console.WriteLine("Привіт як тебе звати ?");
string name = Console.ReadLine();
Console.WriteLine($"Ваше ім'я: {name} ");

Console.WriteLine("Скільки тобі років?");
 int age = int.Parse(Console.ReadLine());
Console.WriteLine($"Ваш вік: {age} ");

int newage = age + 5;

Console.WriteLine("Яка твоя улюблена мова програмування?");
string lenguage = Console.ReadLine();
Console.WriteLine($"Улюблена мова програмування: {lenguage} ");

Console.WriteLine($"Імя {name} , через 5 років тобі буде {newage} , улюблена мова програмування {lenguage} ");



