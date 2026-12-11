using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {        
        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("ERROR: Недостатньо операндів.");
            return;
        }
        string[] tokens = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        Stack<int> stack = new Stack<int>();

        foreach (string token in tokens)
        {
            if (int.TryParse(token, out int number))
            {
                stack.Push(number);
            }           
            else if (token == "+" || token == "-" || token == "*" || token == "/")
            {
                if (stack.Count < 2)
                {
                    Console.WriteLine("ERROR: Недостатньо операндів.");
                    return;
                }
                int b = stack.Pop();
                int a = stack.Pop();

                int result = 0;

                switch (token)
                {
                    case "+":
                        result = a + b;
                        break;
                    case "-":
                        result = a - b;
                        break;
                    case "*":
                        result = a * b;
                        break;
                    case "/":
                       
                        if (b == 0)
                        {
                            Console.WriteLine("ERROR: Ділення на нуль неможливе.");
                            return;
                        }                      
                        result = a / b;
                        break;
                }
                stack.Push(result);
            }
        }

        if (stack.Count == 1)
        {
            Console.WriteLine(stack.Pop());
        }
        else if (stack.Count > 1)
        {
            Console.WriteLine("ERROR: Зайві операнди.");
        }
        else
        {
            Console.WriteLine("ERROR: Недостатньо операндів.");
        }
    }
}