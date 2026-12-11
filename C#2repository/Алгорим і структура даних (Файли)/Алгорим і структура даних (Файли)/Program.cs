using System;
using System.Collections.Generic;
using System.IO;

namespace MovieSorter
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "movies.csv";

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Файл {filePath} не знайдено!");
                return;
            }

            List<Movie> movies = CsvReader.ReadMovies(filePath);

            Console.WriteLine("--- Зчитані записи фільмів ---");
            foreach (var m in movies)
            {
                Console.WriteLine($"{m.Title} ({m.Director}). Середній рейтинг: {m.AverageRating:F1}");
            }
            Console.WriteLine();

            Sorter.MergeSort(movies, 0, movies.Count - 1, (a, b) => a.AverageRating > b.AverageRating);
            Console.WriteLine("Топ-3 фільми з найвищим рейтингом:");
            for (int i = 0; i < 3 && i < movies.Count; i++)
            {
                Console.WriteLine($" {i + 1}. {movies[i].Title} - {movies[i].AverageRating:F1}");
            }
            Console.WriteLine();

            Sorter.MergeSort(movies, 0, movies.Count - 1, (a, b) => a.AverageRating < b.AverageRating);
            Console.WriteLine("Топ-3 фільми з найнижчим рейтингом:");
            for (int i = 0; i < 3 && i < movies.Count; i++)
            {
                Console.WriteLine($" {i + 1}. {movies[i].Title} - {movies[i].AverageRating:F1}");
            }
            Console.WriteLine();

            Sorter.MergeSort(movies, 0, movies.Count - 1, Sorter.CompareMultiField);

            Console.WriteLine("Топ-3 фільми за кожним жанром (відсортовані за рейтингом):");
            string currentGenre = "";
            int countInGenre = 0;

            foreach (var m in movies)
            {
                if (m.Genre != currentGenre)
                {
                    currentGenre = m.Genre;
                    countInGenre = 0;
                    Console.WriteLine($"\n  Жанр: {currentGenre}");
                }

                if (countInGenre < 3)
                {
                    countInGenre++;
                    Console.WriteLine($" {countInGenre}. {m.Title} ({m.Year}) - {m.AverageRating:F1}");
                }
            }
        }
    }
}