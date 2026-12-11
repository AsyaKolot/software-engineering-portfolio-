using System;
namespace Try;

class TryCatch
{
    static void Main()
    {
        //try
        //{
        //    int num = Convert.ToInt32(Console.ReadLine());
        //    Console.WriteLine(num);
        //}
        //catch(FormatException)
        //{
        //    Console.WriteLine("Your number not a number");
        //}

        bool isrun = true;
        while (isrun)
        {
            try
            {
                Console.Write("Enter nuber :");
                int num = int.Parse(Console.ReadLine());

                int res = 100 / num;
                Console.WriteLine(res);
                isrun = false;
            }
            catch (FormatException)
            {
                Console.WriteLine("Your number not a number");
            }
            catch(DivideByZeroException)
            {
                Console.WriteLine("Your number id null , its fall");
            }
            
        }
        }
}