using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Domain.Entities;
using Domain.Interfaces;

namespace Data.Providers
{
    public class JsonDataProvider : IDataProvider
    {
        public List<Movie> LoadData(string filePath)
        {
            if (!File.Exists(filePath)) return new List<Movie>();

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Movie>>(json) ?? new List<Movie>();
        }

        public void SaveData(string filePath, List<Movie> movies)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(movies, options);
            File.WriteAllText(filePath, json);
        }
    }
}