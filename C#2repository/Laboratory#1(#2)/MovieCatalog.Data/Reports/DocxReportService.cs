using System.Collections.Generic;
using Domain.Entities;
using Domain.Interfaces;
using Xceed.Words.NET;

namespace Data.Reports
{
    public class DocxReportService : IReportService
    {
        public void GenerateReport(string outputPath, IEnumerable<Movie> data, string title)
        {
            using var doc = DocX.Create(outputPath);
            doc.InsertParagraph(title).FontSize(16).Bold().SpacingAfter(10);

            var list = new List<Movie>(data);
            var table = doc.AddTable(list.Count + 1, 4);

            table.Rows[0].Cells[0].Paragraphs[0].Append("Назва").Bold();
            table.Rows[0].Cells[1].Paragraphs[0].Append("Рік").Bold();
            table.Rows[0].Cells[2].Paragraphs[0].Append("Рейтинг").Bold();
            table.Rows[0].Cells[3].Paragraphs[0].Append("Тривалість").Bold();

            for (int i = 0; i < list.Count; i++)
            {
                table.Rows[i + 1].Cells[0].Paragraphs[0].Append(list[i].Title);
                table.Rows[i + 1].Cells[1].Paragraphs[0].Append(list[i].Year.ToString());
                table.Rows[i + 1].Cells[2].Paragraphs[0].Append(list[i].Rating.ToString("F1"));
                table.Rows[i + 1].Cells[3].Paragraphs[0].Append(list[i].RuntimeMinutes + " хв");
            }

            doc.InsertTable(table);
            doc.Save();
        }
    }
}