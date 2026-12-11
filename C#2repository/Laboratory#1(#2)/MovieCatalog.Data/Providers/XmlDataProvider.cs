using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using Domain.Entities;
using Domain.Interfaces;

namespace Data.Providers
{
    public class XmlDataProvider : IDataProvider
    {
        public List<Movie> LoadData(string filePath)
        {
            if (!File.Exists(filePath)) return new List<Movie>();

            var serializer = new XmlSerializer(typeof(List<Movie>));
            using var stream = new FileStream(filePath, FileMode.Open);
            return (List<Movie>)(serializer.Deserialize(stream) ?? new List<Movie>());
        }

        public void SaveData(string filePath, List<Movie> movies)
        {
            var serializer = new XmlSerializer(typeof(List<Movie>));
            using var stream = new FileStream(filePath, FileMode.Create);
            serializer.Serialize(stream, movies);
        }
    }
}