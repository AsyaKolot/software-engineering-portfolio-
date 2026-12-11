using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace MovieSorter
{
    public static class CsvReader
    {
        public static List<Movie> ReadMovies(string path)
        {
            List<Movie> list = new List<Movie>();
            string[] lines = File.ReadAllLines(path);

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                List<string> fields = ParseCsvLine(lines[i]);
                if (fields.Count >= 5)
                {
                    Movie m = new Movie
                    {
                        Title = fields[0].Trim(),
                        Director = fields[1].Trim(),
                        Year = int.Parse(fields[2].Trim()),
                        AverageRating = CalculateAverageRating(fields[3].Trim()),
                        Genre = fields[4].Trim()
                    };
                    list.Add(m);
                }
            }
            return list;
        }

        private static double CalculateAverageRating(string ratingsString)
        {
            string[] parts = ratingsString.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return 0.0;

            double sum = 0;
            int count = 0;

            foreach (var part in parts)
            {
                if (double.TryParse(part, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
                {
                    sum += val;
                    count++;
                }
            }

            return count > 0 ? sum / count : 0.0;
        }

        private static List<string> ParseCsvLine(string line)
        {
            List<string> result = new List<string>();
            string current = "";
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(current);
                    current = "";
                }
                else
                {
                    current += c;
                }
            }
            result.Add(current);
            return result;
        }
    }
}