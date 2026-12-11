using System.Collections.Generic;
using ClosedXML.Excel;
using Domain.Entities;
using Domain.Interfaces;

namespace Data.Reports
{
    public class XlsxReportService : IReportService
    {
        public void GenerateReport(string outputPath, IEnumerable<Movie> data, string title)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Report");

            ws.Cell(1, 1).Value = title;
            ws.Range("A1:E1").Merge().Style.Font.SetBold().Font.SetFontSize(14);

            ws.Cell(3, 1).Value = "Назва";
            ws.Cell(3, 2).Value = "Рік";
            ws.Cell(3, 3).Value = "Рейтинг";
            ws.Cell(3, 4).Value = "Тривалість (хв)";
            ws.Cell(3, 5).Value = "Касові збори ($M)";

            var headerRange = ws.Range("A3:E3");
            headerRange.Style.Font.SetBold();
            headerRange.Style.Fill.SetBackgroundColor(XLColor.LightGray);

            int row = 4;
            foreach (var m in data)
            {
                ws.Cell(row, 1).Value = m.Title;
                ws.Cell(row, 2).Value = m.Year;
                ws.Cell(row, 3).Value = m.Rating;
                ws.Cell(row, 4).Value = m.RuntimeMinutes;
                ws.Cell(row, 5).Value = m.RevenueMillions ?? 0;
                row++;
            }

            ws.Columns().AdjustToContents();
            workbook.SaveAs(outputPath);
        }
    }
}