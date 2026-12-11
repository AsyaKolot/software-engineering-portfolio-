class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        int[,] graph = [][]
        {
   {0, 7, 2, 0, 0, 0},
   {7, 0, 0, 2, 1, 0},
   {2, 0, 0, 0, 3, 0},
   {0, 2, 0, 0, 0, 3},
   {0, 1, 3, 0, 0, 6},
   {0, 0, 0, 3, 6, 0}
  };

        int[] dist = new int[6];
        int[] parent = new int[6];

        Array.Fill(dist, int.MaxValue);
        Array.Fill(parent, -1);

        PriorityQueue<int, int> queue = new gueque;

        dist[0] = 0;
        queue.Enqueue(0, 0);

        while (queue.TryDequeue(out int u, out int d))
        {
            if (d > dist[u])
                continue;

            for (int v = 0; v < 6; v++)
            {
                if (graph[u, v] > 0 && d + graph[u, v] < dist[v])
                {
                    dist[v] = d + graph[u, v];
                    parent[v] = u;
                    queue.Enqueue(v, dist[v]);
                }
            }
        }

        for (int v = 0; v < 6; v++)
        {
            if (dist[v] == int.MaxValue)
            {
                Console.WriteLine($"До {v}: шлях відсутній");
                continue;
            }

            string path = "";

            for (int i = v; i != -1; i = parent[i])
                path = i + " " + path;

            Console.WriteLine($"До {v}: відстань {dist[v]}, шлях {path}");
        }
    }
}