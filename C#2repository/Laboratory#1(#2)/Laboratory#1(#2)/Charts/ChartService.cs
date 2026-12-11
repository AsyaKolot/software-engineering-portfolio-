using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Entities;
using ScottPlot;
using ScottPlot.WinForms;

namespace Laboratory_1__2_.Charts
{
    public static class ChartService
    {
        public static void BuildCustomChart(FormsPlot formsPlot, List<Movie> movies, string chartType, string xField, string yField)
        {
            formsPlot.Plot.Clear();

            if (movies == null || !movies.Any())
            {
                formsPlot.Refresh();
                return;
            }

            var groupedData = GroupData(movies, xField, yField);
            if (!groupedData.Any())
            {
                formsPlot.Refresh();
                return;
            }

            string[] labels = groupedData.Select(g => g.Key).ToArray();
            double[] values = groupedData.Select(g => g.Value).ToArray();

            var palette = new ScottPlot.Palettes.Category10();
            string type = chartType?.ToLower().Trim() ?? "";

            if (type.Contains("кругов"))
            {
                formsPlot.UserInputProcessor.Disable();

                var slices = new List<PieSlice>();
                for (int i = 0; i < values.Length; i++)
                {
                    slices.Add(new PieSlice
                    {
                        Value = values[i],
                        FillColor = palette.GetColor(i % 10),
                        Label = $"{labels[i]} ({values[i]})"
                    });
                }

                var pie = formsPlot.Plot.Add.Pie(slices);
                pie.ExplodeFraction = 0.03;

                formsPlot.Plot.Axes.Frameless();
                formsPlot.Plot.Axes.SetLimits(-1.4, 1.4, -1.4, 1.4);
            }
            else if (type.Contains("стовпч") || type.Contains("бар"))
            {
                formsPlot.UserInputProcessor.Enable();

                var bars = new List<Bar>();
                for (int i = 0; i < values.Length; i++)
                {
                    bars.Add(new Bar
                    {
                        Position = i,
                        Value = values[i],
                        FillColor = palette.GetColor(i % 10),
                        Size = 0.55
                    });
                }

                formsPlot.Plot.Add.Bars(bars);

                Tick[] ticks = Enumerable.Range(0, labels.Length)
                                         .Select(i => new Tick(i, labels[i]))
                                         .ToArray();
                formsPlot.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
                formsPlot.Plot.Axes.Bottom.TickLabelStyle.Rotation = -30;

                formsPlot.Plot.XLabel(xField);
                formsPlot.Plot.YLabel(yField);
                formsPlot.Plot.Axes.Margins(bottom: 0, top: 0.2, left: 0.08, right: 0.08);
            }
            else
            {
                formsPlot.UserInputProcessor.Enable();

                double[] positions = Enumerable.Range(0, values.Length).Select(i => (double)i).ToArray();
                var scatter = formsPlot.Plot.Add.Scatter(positions, values);
                scatter.LineWidth = 3;
                scatter.MarkerSize = 8;

                Tick[] ticks = Enumerable.Range(0, labels.Length)
                                         .Select(i => new Tick(i, labels[i]))
                                         .ToArray();
                formsPlot.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
                formsPlot.Plot.Axes.Bottom.TickLabelStyle.Rotation = -30;

                formsPlot.Plot.XLabel(xField);
                formsPlot.Plot.YLabel(yField);
                formsPlot.Plot.Axes.Margins(bottom: 0.15, top: 0.2, left: 0.08, right: 0.08);
            }

            formsPlot.Plot.Title($"{yField} за категорією '{xField}'");
            formsPlot.Refresh();
        }

        private static Dictionary<string, double> GroupData(List<Movie> movies, string xField, string yField)
        {
            bool isAverage = yField != null && yField.ToLower().Contains("середн");

            Func<Movie, double> valueSelector = m =>
            {
                if (yField != null && yField.ToLower().Contains("дохід"))
                    return m.RevenueMillions ?? 0;
                if (yField != null && yField.ToLower().Contains("рейтинг"))
                    return m.Rating;
                return 1;
            };

            string x = xField?.ToLower().Trim() ?? "";

            if (x.Contains("жанр"))
            {
                var query = movies.SelectMany(m => m.Genres ?? new List<Genre>(), (m, g) => new { m, GenreName = g.name })
                                  .Where(item => !string.IsNullOrEmpty(item.GenreName))
                                  .GroupBy(item => item.GenreName);

                return query.ToDictionary(
                    g => g.Key,
                    g => isAverage ? Math.Round(g.Average(item => valueSelector(item.m)), 2) : Math.Round(g.Sum(item => valueSelector(item.m)), 2)
                )
                .OrderByDescending(item => item.Value)
                .Take(8)
                .ToDictionary(item => item.Key, item => item.Value);
            }
            else if (x.Contains("рік"))
            {
                var query = movies.Where(m => m.Year > 0)
                                  .GroupBy(m => m.Year.ToString())
                                  .OrderBy(g => g.Key);

                return query.ToDictionary(
                    g => g.Key,
                    g => isAverage ? Math.Round(g.Average(valueSelector), 2) : Math.Round(g.Sum(valueSelector), 2)
                );
            }
            else if (x.Contains("режисер"))
            {
                var query = movies.Where(m => m.Director != null && !string.IsNullOrEmpty(m.Director.name))
                                  .GroupBy(m => m.Director.name);

                return query.ToDictionary(
                    g => g.Key,
                    g => isAverage ? Math.Round(g.Average(valueSelector), 2) : Math.Round(g.Sum(valueSelector), 2)
                )
                .OrderByDescending(item => item.Value)
                .Take(8)
                .ToDictionary(item => item.Key, item => item.Value);
            }

            return new Dictionary<string, double>();
        }
    }
}