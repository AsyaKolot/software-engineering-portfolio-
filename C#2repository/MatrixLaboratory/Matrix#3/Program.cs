Console.WriteLine($"Відсутнє: {FirstMissingPositive(new[] { 3, 4, -1, 1 })}");
Console.WriteLine($"Відсутнє: {FirstMissingPositive(new[] { 1, 2, 0 })}");
Console.WriteLine($"Відсутнє: {FirstMissingPositive(new[] { 7, 8, 9, 11, 12 })}");
Console.WriteLine($"Відсутнє: {FirstMissingPositive(new[] { 1, 1, 2, 2, 3 })}");

static int FirstMissingPositive(int[] numbers)
{
    int n = numbers.Length;

    for (int i = 0; i < n; i++)
    {
        while (numbers[i] > 0 && numbers[i] <= n && numbers[numbers[i] - 1] != numbers[i])
        {
            int targetIndex = numbers[i] - 1;
            int temp = numbers[i];
            numbers[i] = numbers[targetIndex];
            numbers[targetIndex] = temp;
        }
    }

    for (int i = 0; i < n; i++)
    {
        if (numbers[i] != i + 1)
            return i + 1;
    }

    return n + 1;
}