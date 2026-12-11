using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
using Domain.Entities;
using Domain.Interfaces;

namespace Data.Providers
{
    public class XlsxDataProvider : IDataProvider
    {
        public List<Movie> LoadData(string filePath)
        {
            var movies = new List<Movie>();
            using var workbook = new XLWorkbook(filePath);
            var worksheet = workbook.Worksheet(1);
            var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

            foreach (var row in rows)
            {
                movies.Add(new Movie
                {
                    Id = row.Cell(1).GetValue<int>(),
                    Title = row.Cell(2).GetValue<string>(),
                    Year = row.Cell(3).GetValue<int>(),
                    Rating = row.Cell(4).GetValue<double>(),
                    RuntimeMinutes = row.Cell(5).GetValue<int>()
                });
            }
            return movies;
        }

        public void SaveData(string filePath, List<Movie> movies)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Movies");

            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "Title";
            worksheet.Cell(1, 3).Value = "Year";
            worksheet.Cell(1, 4).Value = "Rating";
            worksheet.Cell(1, 5).Value = "Runtime";

            for (int i = 0; i < movies.Count; i++)
            {
                worksheet.Cell(i + 2, 1).Value = movies[i].Id;
                worksheet.Cell(i + 2, 2).Value = movies[i].Title;
                worksheet.Cell(i + 2, 3).Value = movies[i].Year;
                worksheet.Cell(i + 2, 4).Value = movies[i].Rating;
                worksheet.Cell(i + 2, 5).Value = movies[i].RuntimeMinutes;
            }

            workbook.SaveAs(filePath);
        }
    }
}