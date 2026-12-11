using System.Collections.Generic;
using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IReportService
    {
        void GenerateReport(string outputPath, IEnumerable<Movie> data, string title);
    }
}