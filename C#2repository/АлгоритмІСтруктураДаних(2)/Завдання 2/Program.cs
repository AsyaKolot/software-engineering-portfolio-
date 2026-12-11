class Program
{
    static int[][] graph = 
    {
  new int[] {1, 2},
  new int[] {0, 3, 4},
  new int[] {0, 4},
  new int[] {1, 5},
  new int[] {1, 2, 5},
  new int[] {3, 4}
 };

    static bool[] visited = new bool[6];
    static int[] parent = new int[6];
    static int[] tin = new int[6];
    static int[] tout = new int[6];

    static int timer = 0;

    static void DFS(int u)
    {
        visited[u] = true;
        tin[u] = timer++;

        Console.Write(u + " ");

        foreach (int v in graph[u])
        {
            if (!visited[v])
            {
                parent[v] = u;
                DFS(v);
            }
        }

        tout[u] = timer++;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Array.Fill(parent, -1);

        Console.Write("DFS: ");
        DFS(0);

        Console.WriteLine();

        for (int i = 0; i < 6; i++)
        {
            Console.WriteLine($"Вершина {i}: вхід {tin[i]}, вихід {tout[i]}, батько {parent[i]}");
        }

        bool ancestor = tin[1] <= tin[4] && tout[4] <= tout[1];

        Console.WriteLine("1 є предком 4: " + ancestor);
    }
}