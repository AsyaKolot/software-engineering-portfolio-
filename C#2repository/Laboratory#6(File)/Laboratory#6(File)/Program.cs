class Movie
{
    public string Title;
    public string Director;
    public string Genre;
    public int Year;
    public double Rating;
}
class Program
{
    static async System.Threading.Tasks.Task Main()
    {
        System.Console.OutputEncoding = System.Text.Encoding.UTF8;
        string filePath = "movies.csv";
        string[] lines = await System.IO.File.ReadAllLinesAsync(filePath);
        int count = 0;
        for (int i = 1; i < lines.Length; i++)
        {
            if (!System.String.IsNullOrWhiteSpace(lines[i])) count++;
        }
        Movie[] movies = new Movie[count];
        int index = 0;
        for (int i = 1; i < lines.Length; i++)
        {
            if (System.String.IsNullOrWhiteSpace(lines[i])) continue;

            string[] parts = ParseCsvLine(lines[i]);
            if (parts.Length >= 5)
            {
                Movie m = new Movie();
                m.Title = parts[0];
                m.Director = parts[1];
                int.TryParse(parts[2], out m.Year);

                string[] ratingValues = parts[3].Split(' ');
                double sum = 0;
                int validRatings = 0;
                for (int r = 0; r < ratingValues.Length; r++)
                {
                    if (double.TryParse(ratingValues[r].Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double val))
                    {
                        sum += val;
                        validRatings++;
                    }
                }
                m.Rating = validRatings > 0 ? (sum / validRatings) : 0;
                m.Genre = parts[4];

                movies[index++] = m;
            }
        }
        System.Array.Resize(ref movies, index);
        for (int i = 0; i < movies.Length; i++)
        {
            System.Console.WriteLine($"{movies[i].Title} ({movies[i].Director}). Рейтинг: {movies[i].Rating:F1}");
        }
        SortByRating(movies);
        System.Console.WriteLine("\nТоп-3 фільми з найвищим рейтингом:");
        for (int i = 0; i < 3 && i < movies.Length; i++)
        {
            System.Console.WriteLine($" {i + 1}. {movies[i].Title} - {movies[i].Rating:F1}");
        }
        System.Console.WriteLine("\nТоп-3 фільми з найнижчим рейтингом:");
        for (int i = 0; i < 3 && i < movies.Length; i++)
        {
            Movie m = movies[movies.Length - 1 - i];
            System.Console.WriteLine($" {i + 1}. {m.Title} - {m.Rating:F1}");
        }
        SortMultiField(movies);
        System.Console.WriteLine("\nТоп-3 фільми за кожним жанром :");
        string currentGenre = "";
        int rankInGenre = 0;
        for (int i = 0; i < movies.Length; i++)
        {
            if (System.String.Compare(movies[i].Genre, currentGenre, true) != 0)
            {
                currentGenre = movies[i].Genre;
                rankInGenre = 0;
                System.Console.WriteLine($"\n Жанр: {currentGenre}");
            }
            if (rankInGenre < 3)
            {
                rankInGenre++;
                System.Console.WriteLine($" {rankInGenre}. {movies[i].Title} ({movies[i].Year}) - {movies[i].Rating:F1}");
            }
        }
    }

    static string[] ParseCsvLine(string line)
    {
        System.Collections.Generic.List<string> result = new System.Collections.Generic.List<string>();
        bool inQuotes = false;
        string current = "";
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(current.Trim(' ', '"'));
                current = "";
            }
            else
            {
                current += c;
            }
        }
        result.Add(current.Trim(' ', '"'));
        return result.ToArray();
    }
    static void SortByRating(Movie[] list)
    {
        for (int i = 0; i < list.Length - 1; i++)
        {
            for (int j = 0; j < list.Length - i - 1; j++)
            {
                if (list[j].Rating < list[j + 1].Rating)
                {
                    Movie temp = list[j];
                    list[j] = list[j + 1];
                    list[j + 1] = temp;
                }
            }
        }
    }
    static void SortMultiField(Movie[] list)
    {
        for (int i = 0; i < list.Length - 1; i++)
        {
            for (int j = 0; j < list.Length - i - 1; j++)
            {
                if (CompareMovies(list[j], list[j + 1]) > 0)
                {
                    Movie temp = list[j];
                    list[j] = list[j + 1];
                    list[j + 1] = temp;
                }
            }
        }
    }
    static int CompareMovies(Movie a, Movie b)
    {
        int genreCmp = System.String.Compare(a.Genre, b.Genre, System.StringComparison.OrdinalIgnoreCase);
        if (genreCmp != 0) return genreCmp;
        if (b.Rating > a.Rating) return 1;
        if (b.Rating < a.Rating) return -1;
        return b.Year - a.Year;
    }
}