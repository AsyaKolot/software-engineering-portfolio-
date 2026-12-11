Console.WriteLine("Введіть ваше ім'я та вік :)");
string name = Console.ReadLine();
int age = int.Parse(Console.ReadLine());
Console.WriteLine($"Ваші дані : {name}, {age}");

if (age > 0 && age < 18)
{
    Console.WriteLine("Ви не повнолітній , тому ми не можемо продемонструвати вам контент ");
}
else
{
    Console.WriteLine("Чи є у вас студентський ? (так | ні)");
    string answer = Console.ReadLine ();
    if ( answer == "так" )
    {
        Console.WriteLine($"Ласкаво просимо, {name}! Для студентів діє знижка 50%.");
        }    
    if ( answer == "ні")
    {
        Console.WriteLine($"Ласкаво просимо, {name}!");
            }    
}
