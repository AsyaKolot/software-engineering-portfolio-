using System.Collections.Generic;
using Domain.Entities;
using System;

namespace Domain.Interfaces
{
    public interface IDataProvider
    {
        List<Movie> LoadData(string filePath);
        void SaveData(string filePath, List<Movie> movies);
    }
}