//Level 1.1

//int myAge = 19;
//int myFriendAge = 18;
//myFriendAge += 5;

//Console.WriteLine($"My age {myAge} and my friend {myFriendAge}");


//Level 1.2


//int [] Score = {1, 2, 3 };
//int[] me = Score;
//me [2] = 8;
//Console.WriteLine($"{me[2]}");


//Level 1.3

//int[] randomNumers= {111, 333, 546 };
//int[] copy = randomNumers;

//for(int i = 0; i< 3; i++)
//{
//    copy[i] = copy[i] - (copy[i] / 10);

//}
//foreach (int b in randomNumers) 
//    {
//    Console.WriteLine(b);
//    }

//Level 1.4 

int[] text = { 555, 546, 999 };

int[] copy = text;

foreach (int item in copy)
{
    Console.WriteLine(item);
}