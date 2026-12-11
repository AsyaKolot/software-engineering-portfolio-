using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        int[,] graph = 
        {
            {0, 7, 2, 0, 0, 0},
            {7, 0, 0, 2, 1, 0}, 
            {2, 0, 0, 0, 3, 0}, 
            {0, 2, 0, 0, 0, 3}, 
            {0, 1, 3, 0, 0, 6}, 
            {0, 0, 0, 3, 6, 0} 
        };

        int start = 0; 
        int goal = 5; 

        int[] h = { 10, 4, 8, 3, 5, 0 };
             
        int[] gScore = new int[6];
        int[] parent = new int[6];

        Array.Fill(gScore, int.MaxValue);
        Array.Fill(parent, -1);
               
        PriorityQueue<int, int> openSet = new();

        gScore[start] = 0;        
        openSet.Enqueue(start, gScore[start] + h[start]);

        while (openSet.TryDequeue(out int u, out int f))
        {
            if (u == goal)
                break;
            if (f > gScore[u] + h[u])
                continue;

            for (int v = 0; v < 6; v++)
            {
                if (graph[u, v] > 0 && gScore[u] + graph[u, v] < gScore[v])
                {
                    gScore[v] = gScore[u] + graph[u, v]; 
                    parent[v] = u;                      
                    int fScore = gScore[v] + h[v];       
                    openSet.Enqueue(v, fScore);          
                }
            }
        }

        if (gScore[goal] == int.MaxValue)
        {
            Console.WriteLine($"До {goal}: шлях відсутній");
        }
        else
        {
            string path = "";
            for (int i = goal; i != -1; i = parent[i])
                path = i + " " + path;

            Console.WriteLine($"A* від {start} до {goal}: відстань {gScore[goal]}, шлях {path}");
        }
    }
}