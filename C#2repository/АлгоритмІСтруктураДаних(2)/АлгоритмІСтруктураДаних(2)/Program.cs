class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        int[][] graph =
        {
   new int[] {1, 2},
   new int[] {0, 3, 4},
   new int[] {0, 4},
   new int[] {1, 5},
   new int[] {1, 2, 5},
   new int[] {3, 4}
  };

        int[] distance = new int[6];
        int[] parent = new int[6];

        Array.Fill(distance, -1);
        Array.Fill(parent, -1);

        Queue<int> queue = new Queue<int>();

        distance[0] = 0;
        queue.Enqueue(0);

        Console.Write("BFS: ");

        while (queue.Count > 0)
        {
            int u = queue.Dequeue();
            Console.Write(u + " ");

            foreach (int v in graph[u])
            {
                if (distance[v] == -1)
                {
                    distance[v] = distance[u] + 1;
                    parent[v] = u;
                    queue.Enqueue(v);
                }
            }
        }

        Console.WriteLine();

        for (int i = 0; i < 6; i++)
        {
            Console.WriteLine($"Вершина {i}: відстань {distance[i]}, батько {parent[i]}");
        }

        List<int> path = new List<int>();

        if (distance[5] != -1)
        {
            for (int i = 5; i != -1; i = parent[i])
                path.Add(i);

            path.Reverse();

            Console.WriteLine("Шлях: " + string.Join(" -> ", path));
        }
    }
}