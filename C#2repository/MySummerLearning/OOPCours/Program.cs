using System;
namespace OOPcours;

class Robot
{
    //public string name;
    //public int weight;
    //public byte[] coordinates;


    private string name;
    private int weight;
    private byte[] coordinates;


    public Robot()
    {

    }
    public Robot(string _name)
    {
        name = _name;
    }

    public Robot(string _name, int _waight, byte[] _coordinates)
    {
        //Console.WriteLine( "Obgect create ");
        setValues(name, _waight, _coordinates);
        pritValues();
    }

    public void setValues(string _name, int _weight , byte[] _coordinates)
    {
        name = _name;
        weight = _weight;
        coordinates = _coordinates;

    }


    public void pritValues()
    {
        Console.WriteLine($"{name} weight: {weight} , coordinates : {coordinates}");
        foreach(byte el in coordinates)
        {
            Console.WriteLine( el + "-");
        }
    }



}



// Another file "MAIN"
class Program
{
    static void Main()
    {
        //Robot bot = new Robot();
        //bot.name = "Bot";
        //bot.weight= 1;
        //bot.coordinates = new byte[] {0, 0, 0};

        //Console.WriteLine(bot.name + bot.weight);


        //Robot kil = new Robot();
        //bot.name = "kil";

        //Console.WriteLine(kil.name );




        //LEVEL 2

        Robot bot = new Robot("Bot", 4, new byte[] { 1, 2, 3 });

        Robot kil = new Robot("
      

        ;
    }
}