using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Domain.Entities;
using Domain.Interfaces;

namespace Data.Providers
{
    public class CsvDataProvider : IDataProvider
    {
        public List<Movie> LoadData(string filePath)
        {
            var movies = new List<Movie>();

            FileStream fileStream = null;
            try
            {
                fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.None);
            }
            catch (IOException)
            {
                throw new Exception("Файл зараз використовується іншою програмою (наприклад, Excel). Закрийте його та спробуйте знову!");
            }

            using (var reader = new StreamReader(fileStream, Encoding.Latin1))
            {
                string headerLine = reader.ReadLine();

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] parts = line.Split(';');
                    if (parts.Length < 12) continue;

                    var movie = new Movie();

                    if (int.TryParse(parts[0], out int id)) movie.Id = id;

                    movie.Title = parts[1].Trim();

                    string[] genreNames = parts[2].Split(',');
                    movie.Genres = new List<Genre>();
                    foreach (var gName in genreNames)
                    {
                        if (!string.IsNullOrWhiteSpace(gName))
                            movie.Genres.Add(new Genre { name = gName.Trim() });
                    }

                    movie.Description = parts[3].Trim();
                    movie.Director = new Director { name = parts[4].Trim() };

                    if (int.TryParse(parts[6], out int year)) movie.Year = year;
                    if (int.TryParse(parts[7], out int runtime)) movie.RuntimeMinutes = runtime;

                    movie.Rating = ParseSafeDouble(parts[8].Trim());

                    if (int.TryParse(parts[9], out int votes)) movie.Votes = votes;

                    movie.RevenueMillions = (int)ParseSafeDouble(parts[10]);

                    if (int.TryParse(parts[11], out int meta)) movie.Metascore = meta;

                    movies.Add(movie);
                }
            }

            return movies;
        }

        public void SaveData(string filePath, List<Movie> movies)
        {
            FileStream fileStream = null;
            try
            {
                fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
            }
            catch (IOException)
            {
                throw new Exception("Не вдалося зберегти файл. Він використовується іншою програмою!");
            }

            using (var writer = new StreamWriter(fileStream, Encoding.UTF8))
            {
                writer.WriteLine("Rank;Title;Genre;Description;Director;Actors;Year;Runtime (Minutes);Rating;Votes;Revenue (Millions);Metascore");

                foreach (var m in movies)
                {
                    string genres = m.Genres != null ? string.Join(",", m.Genres.ConvertAll(g => g.name)) : "";
                    string director = m.Director?.name ?? "";
                    string actors = m.Actors != null ? string.Join(",", m.Actors.ConvertAll(a => a.name)) : "";

                    string rating = m.Rating.ToString(CultureInfo.InvariantCulture) ?? "";
                    string revenue = m.RevenueMillions?.ToString(CultureInfo.InvariantCulture) ?? "";

                    string line = $"{m.Id};{m.Title};{genres};{m.Description};{director};{actors};{m.Year};{m.RuntimeMinutes};{rating};{m.Votes};{revenue};{m.Metascore}";
                    writer.WriteLine(line);
                }
            }
        }

        private double ParseSafeDouble(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return 0.0;

            StringBuilder clean = new StringBuilder();
            foreach (char c in input)
            {
                if (char.IsDigit(c) || c == '.' || c == ',')
                    clean.Append(c);
                else break;
            }

            string str = clean.ToString().Replace(',', '.');
            if (double.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
            {
                return val;
            }
            return 0.0;
        }
    }
}