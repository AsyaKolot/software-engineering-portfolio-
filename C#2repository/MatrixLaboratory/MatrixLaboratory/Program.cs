int[,] matrix =
{
    { 1, 2, 3, 4 },
    { 5, 6, 7, 8 },
    { 9, 10, 11, 12 },
    { 13, 14, 15, 16 }
};

Console.WriteLine("До:");
Print(matrix);

RotateClockwise(matrix);

Console.WriteLine("Після:");
Print(matrix);

static void RotateClockwise(int[,] matrix)
{
    int n = matrix.GetLength(0);
    int temp;

    for (int i = 0; i < n; i++)
    {
        for (int j = i + 1; j < n; j++)
        {
            temp = matrix[i, j];
            matrix[i, j] = matrix[j, i];
            matrix[j, i] = temp;
        }
    }
    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < n / 2; j++)
        {
            temp = matrix[i, j];
            matrix[i, j] = matrix[i, n - 1 - j];
            matrix[i, n - 1 - j] = temp;
        }
    }
}

static void Print(int[,] matrix)
{
    for (int i = 0; i < matrix.GetLength(0); i++)
    {
        for (int j = 0; j < matrix.GetLength(1); j++)
            Console.Write($"{matrix[i, j],4}");
        Console.WriteLine();
    }
}