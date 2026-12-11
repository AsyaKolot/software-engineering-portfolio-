using System;
using System.Collections.Generic;
using System.IO; // Need for wor with File

namespace FileSystem;

class File
{
    static void Main()
    {


        // STRING


        //    string word = "Hello";
        //    word = "))(((";

        //    char [] words = {'n' , 'e'};

        //    Console.WriteLine(String.Compare(word, "jdibeie" ));
        //}


        //    string people = "Bob, Bib, Gog";
        //    string[] names = people.Split(","); // cut our line
        //    people = String.Join("|", names);// back to first Line 
        //    Console.WriteLine(people.Trim());// write what we need 
        //}


        //FILEWORK


        Console.WriteLine("Enter text :");
        string text = Console.ReadLine();
        using (FileStream stream = new FileStream("info.txt", FileMode.OpenOrCreate))
        {
            byte[] array = System.Text.Encoding.Default.GetBytes(text);
            stream.Write(array);
        }
        // and we can write cod and read File
    }
}