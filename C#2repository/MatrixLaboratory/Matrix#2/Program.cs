Console.WriteLine($"Медіана = {Median(new[] { 1, 3 }, new[] { 2 })}");
Console.WriteLine($"Медіана = {Median(new[] { 1, 2 }, new[] { 3, 4 })}");
Console.WriteLine($"Медіана = {Median(new[] { 1, 5, 9, 13 }, new[] { 2, 3, 4, 6, 7, 8, 10, 11 })}");
Console.WriteLine($"Медіана = {Median(new int[0], new[] { 4, 8 })}");

static double Median(int[] a, int[] b)
{
    int total = a.Length + b.Length;
    int targetIndex = total / 2;

    int i = 0, j = 0;
    int prev = 0, curr = 0;

    for (int step = 0; step <= targetIndex; step++)
    {
        prev = curr;

        if (i < a.Length && (j >= b.Length || a[i] <= b[j]))
        {
            curr = a[i];
            i++;
        }
        else
        {
            curr = b[j];
            j++;
        }
    }

    if (total % 2 == 0)
        return (prev + curr) / 2.0;

    return curr;
}