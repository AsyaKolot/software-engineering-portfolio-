using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Data.Logging;
using Data.Providers;
using Data.Reports;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Validation;
using Laboratory_1__2_.Charts;

namespace Laboratory_1__2_
{
    public partial class Form1 : Form
    {
        private List<Movie> _movies = new List<Movie>();
        private List<Movie> _filteredMovies = new List<Movie>();
        private readonly ILogger _logger = new FileLogger("application.log");
        private int _currentPage = 1;
        private int _pageSize = 20;
        private string _currentFilePath = string.Empty;
        private string _lastVisitedFilePath = string.Empty;
        public Form1()
        {
            InitializeComponent();
            SetupControls();
            AttachEvents();
            KeyPreview = true;
            KeyDown += Form1_KeyDown;
        }
        private void AttachEvents()
        {
            if (dataGridViewSearchAndInformation != null)
            {
                dataGridViewSearchAndInformation.CellEndEdit += DataGridViewSearchAndInformation_CellEndEdit;
                dataGridViewSearchAndInformation.DataError += DataGridViewSearchAndInformation_DataError;
            }
            if (textBoxQuickSearch != null)
            {
                textBoxQuickSearch.TextChanged += textBoxQuickSearch_TextChanged;
            }
            if (dataGridViewSearchDirect != null)
            {
                dataGridViewSearchDirect.SelectionChanged += dataGridViewSearchDirect_SelectionChanged;
                dataGridViewSearchDirect.CellClick += dataGridViewSearchDirect_SelectionChanged;
            }
            if (dataGridViewSearchActors != null)
            {
                dataGridViewSearchActors.SelectionChanged += dataGridViewSearchActors_SelectionChanged;
                dataGridViewSearchActors.CellClick += dataGridViewSearchActors_SelectionChanged;
            }
            if (dataGridViewSearchGeners != null)
            {
                dataGridViewSearchGeners.SelectionChanged += dataGridViewSearchGeners_SelectionChanged;
                dataGridViewSearchGeners.CellClick += dataGridViewSearchGeners_SelectionChanged;
            }
        }
        private void DataGridViewSearchAndInformation_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }
        private void ConfigureGridColumns(DataGridView grid)
        {
            if (grid == null) return;

            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.ValueType == typeof(Director) ||
                    col.ValueType == typeof(List<Genre>) ||
                    col.ValueType == typeof(List<Actor>))
                {
                    col.ReadOnly = true;
                }
            }
        }
        private void DataGridViewSearchAndInformation_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewSearchAndInformation.Rows[e.RowIndex].DataBoundItem is Movie editedMovie)
            {
                if (!MovieValidator.Validate(editedMovie, out string error))
                {
                    MessageBox.Show(error, "Помилка валідації", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    RefreshGrid();
                    return;
                }
            }
            UpdateChart();
            ApplyReferenceSearch();
            SaveChanges();
            _logger.LogInfo("Дані фільму відредаговано в таблиці та збережено у файл.");
        }
        private void SaveChanges()
        {
            if (string.IsNullOrEmpty(_currentFilePath) || !File.Exists(_currentFilePath)) return;

            try
            {
                IDataProvider provider = Path.GetExtension(_currentFilePath).ToLower() switch
                {
                    ".json" => new JsonDataProvider(),
                    ".xml" => new XmlDataProvider(),
                    ".xlsx" => new XlsxDataProvider(),
                    _ => new CsvDataProvider()
                };
                provider.SaveData(_currentFilePath, _movies);
                _logger.LogInfo($"Зміни успішно збережено у файл: {_currentFilePath}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Помилка збереження у файл: {_currentFilePath}", ex);
                MessageBox.Show($"Не вдалося зберегти зміни у файл: {ex.Message}", "Помилка збереження", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SetupControls()
        {
            if (comboBoxPagesChoose != null)
            {
                comboBoxPagesChoose.Items.Clear();
                comboBoxPagesChoose.Items.AddRange(new object[] { "10", "20", "25", "50", "100" });
                comboBoxPagesChoose.SelectedIndex = 1;
            }
            if (comboBoxGrafType != null && comboBoxGrafType.Items.Count == 0)
            {
                comboBoxGrafType.Items.AddRange(new object[] { "Кругова діаграма", "Стовпчаста", "Лінійний" });
                comboBoxGrafType.SelectedIndex = 0;
            }
            if (comboBoxX != null && comboBoxX.Items.Count == 0)
            {
                comboBoxX.Items.AddRange(new object[] { "Жанр", "Рік", "Режисер" });
                comboBoxX.SelectedIndex = 0;
            }
            if (comboBoxY != null && comboBoxY.Items.Count == 0)
            {
                comboBoxY.Items.AddRange(new object[] { "Кількість", "Середній рейтинг", "Сумарний дохід" });
                comboBoxY.SelectedIndex = 0;
            }
            if (comboBoxGroupBy != null && comboBoxGroupBy.Items.Count == 0)
            {
                comboBoxGroupBy.Items.AddRange(new object[] { "Жанр", "Режисер", "Рік" });
                comboBoxGroupBy.SelectedIndex = 0;
            }
            if (comboBoxAgregatFile != null && comboBoxAgregatFile.Items.Count == 0)
            {
                comboBoxAgregatFile.Items.AddRange(new object[] { "Кількість", "Середнє значення", "Сума", "Максимум", "Мінімум" });
                comboBoxAgregatFile.SelectedIndex = 0;
            }

            if (comboBoxCaculationParametrs != null && comboBoxCaculationParametrs.Items.Count == 0)
            {
                comboBoxCaculationParametrs.Items.AddRange(new object[] { "Рейтинг", "Дохід", "Тривалість" });
                comboBoxCaculationParametrs.SelectedIndex = 0;
            }
            if (comboBoxSaveFormat != null && comboBoxSaveFormat.Items.Count == 0)
            {
                comboBoxSaveFormat.Items.AddRange(new object[] { "docx", "xlsx" });
                comboBoxSaveFormat.SelectedIndex = 0;
            }
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                ApplyReferenceSearch();
            }
        }
        private void RefreshGrid()
        {
            ApplyFilters();
        }
        private void ApplyFilters()
        {
            var result = _movies.AsEnumerable();

            string search = textBoxQuickSearch?.Text.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(search))
            {
                result = result.Where(m =>
                    (m.Title != null && m.Title.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (m.Director != null && m.Director.name != null && m.Director.name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (m.Actors != null && m.Actors.Any(a => a.name != null && a.name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)) ||
                    (m.Genres != null && m.Genres.Any(g => g.name != null && g.name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0))
                );
            }

            if (comboBoxGenreSearchAndInfo != null && comboBoxGenreSearchAndInfo.SelectedItem != null)
            {
                string selectedGenre = comboBoxGenreSearchAndInfo.SelectedItem.ToString();
                if (!string.IsNullOrEmpty(selectedGenre) && selectedGenre != "Усі жанри")
                {
                    result = result.Where(m => m.Genres != null && m.Genres.Any(g => g.name.Equals(selectedGenre, StringComparison.OrdinalIgnoreCase)));
                }
            }
            if (numericUpDownYearFrom != null && numericUpDownYearFrom.Value > 0)
            {
                int year = (int)numericUpDownYearFrom.Value;
                result = result.Where(m => m.Year == year);
            }
            _filteredMovies = result.ToList();
            UpdatePagination();
        }
        private void UpdatePagination()
        {
            int totalRecords = _filteredMovies.Count;
            int totalPages = (int)Math.Ceiling((double)totalRecords / _pageSize);
            if (totalPages == 0) totalPages = 1;
            if (_currentPage > totalPages) _currentPage = totalPages;
            if (_currentPage < 1) _currentPage = 1;
            if (numericUpDownPages != null)
            {
                numericUpDownPages.Value = _currentPage;
            }
            var pageData = _filteredMovies
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();
            if (dataGridViewSearchAndInformation != null)
            {
                dataGridViewSearchAndInformation.DataSource = null;
                dataGridViewSearchAndInformation.DataSource = pageData;
                dataGridViewSearchAndInformation.ReadOnly = false;
                ConfigureGridColumns(dataGridViewSearchAndInformation);
            }
        }
        private void LoadFileByExtension(string filePath)
        {
            try
            {
                if (!string.IsNullOrEmpty(_currentFilePath))
                {
                    _lastVisitedFilePath = _currentFilePath;
                }

                _currentFilePath = filePath;

                IDataProvider provider = Path.GetExtension(filePath).ToLower() switch
                {
                    ".json" => new JsonDataProvider(),
                    ".xml" => new XmlDataProvider(),
                    ".xlsx" => new XlsxDataProvider(),
                    _ => new CsvDataProvider()
                };

                _movies = provider.LoadData(filePath);

                if (_movies.Any())
                {
                    int minYear = _movies.Min(m => m.Year);
                    int maxYear = _movies.Max(m => m.Year);

                    if (numericUpDownYearFrom != null)
                    {
                        numericUpDownYearFrom.Minimum = Math.Min(0, minYear);
                        numericUpDownYearFrom.Maximum = Math.Max(3000, maxYear);
                        numericUpDownYearFrom.Value = minYear;
                    }
                }

                if (comboBoxGenreSearchAndInfo != null)
                {
                    comboBoxGenreSearchAndInfo.Items.Clear();
                    comboBoxGenreSearchAndInfo.Items.Add("Усі жанри");
                    var genres = _movies.SelectMany(m => m.Genres ?? new List<Genre>())
                                        .Where(g => g != null && !string.IsNullOrEmpty(g.name))
                                        .Select(g => g.name)
                                        .Distinct()
                                        .OrderBy(g => g);
                    foreach (var g in genres) comboBoxGenreSearchAndInfo.Items.Add(g);
                    comboBoxGenreSearchAndInfo.SelectedIndex = 0;
                }

                _currentPage = 1;
                RefreshGrid();
                UpdateChart();
                LoadReferenceGuides();

                _logger.LogInfo($"Успішно завантажено {_movies.Count} записів з файлу: {filePath}");
                MessageBox.Show($"Завантажено {_movies.Count} записів!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Помилка відкриття файлу: {filePath}", ex);
                MessageBox.Show($"Помилка читання файлу: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenFileDialogHandler()
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Усі підтримувані (*.csv;*.json;*.xml;*.xlsx)|*.csv;*.json;*.xml;*.xlsx|CSV (*.csv)|*.csv|JSON (*.json)|*.json|XML (*.xml)|*.xml|Excel (*.xlsx)|*.xlsx"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                LoadFileByExtension(ofd.FileName);
            }
        }

        private void SaveAsByExtension(string ext, string filter)
        {
            if (!_movies.Any())
            {
                MessageBox.Show("Немає даних для збереження!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var sfd = new SaveFileDialog { Filter = filter, FileName = $"ExportData{ext}" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    IDataProvider provider = ext.ToLower() switch
                    {
                        ".json" => new JsonDataProvider(),
                        ".xml" => new XmlDataProvider(),
                        ".xlsx" => new XlsxDataProvider(),
                        _ => new CsvDataProvider()
                    };

                    provider.SaveData(sfd.FileName, _movies);
                    _currentFilePath = sfd.FileName;
                    _logger.LogInfo($"Збережено файл у форматі {ext}: {sfd.FileName}");
                    MessageBox.Show("Файл успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Помилка збереження {ext}: {sfd.FileName}", ex);
                    MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e) => OpenFileDialogHandler();
        private void cSVToolStripMenuItem_Click(object sender, EventArgs e) => SaveAsByExtension(".csv", "CSV (*.csv)|*.csv");
        private void jSONToolStripMenuItem_Click(object sender, EventArgs e) => SaveAsByExtension(".json", "JSON (*.json)|*.json");
        private void xMLToolStripMenuItem_Click(object sender, EventArgs e) => SaveAsByExtension(".xml", "XML (*.xml)|*.xml");
        private void xLSXToolStripMenuItem_Click(object sender, EventArgs e) => SaveAsByExtension(".xlsx", "Excel (*.xlsx)|*.xlsx");
        private void exitToolStripMenuItem_Click(object sender, EventArgs e) => Close();

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveAsByExtension(".csv", "CSV (*.csv)|*.csv|JSON (*.json)|*.json|XML (*.xml)|*.xml|Excel (*.xlsx)|*.xlsx");
        }

        private void lastFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_lastVisitedFilePath) && File.Exists(_lastVisitedFilePath))
            {
                LoadFileByExtension(_lastVisitedFilePath);
            }
            else
            {
                MessageBox.Show("Попередній файл не знайдено або він ще не відкривався.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void importSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Конфігураційні файли (*.json;*.ini;*.xml)|*.json;*.ini;*.xml|Усі файли (*.*)|*.*",
                Title = "Імпорт налаштувань"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _logger.LogInfo($"Імпортовано налаштування з: {ofd.FileName}");
                MessageBox.Show("Налаштування успішно імпортовано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ShowInfoData()
        {
            if (_movies == null || !_movies.Any())
            {
                MessageBox.Show("Файл ще не відкритий або дані відсутні.", "Загальна інформація (InfoDATA)", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine("=== ЗАГАЛЬНА ІНФОРМАЦІЯ ПРО ДАНІ ===");
            sb.AppendLine($"Поточний файл: {(_currentFilePath != "" ? _currentFilePath : "Не вказано")}");
            if (File.Exists(_currentFilePath))
            {
                var fi = new FileInfo(_currentFilePath);
                sb.AppendLine($"Розмір файлу: {fi.Length / 1024.0:F2} KB");
                sb.AppendLine($"Дата останньої зміни: {fi.LastWriteTime}");
            }
            sb.AppendLine();
            sb.AppendLine($"Всього фільмів у базі: {_movies.Count}");
            sb.AppendLine($"Унікальних режисерів: {_movies.Where(m => m.Director != null && !string.IsNullOrEmpty(m.Director.name)).Select(m => m.Director.name).Distinct().Count()}");
            sb.AppendLine($"Унікальних акторів: {_movies.SelectMany(m => m.Actors ?? new List<Actor>()).Where(a => a != null && !string.IsNullOrEmpty(a.name)).Select(a => a.name).Distinct().Count()}");
            sb.AppendLine($"Унікальних жанрів: {_movies.SelectMany(m => m.Genres ?? new List<Genre>()).Where(g => g != null && !string.IsNullOrEmpty(g.name)).Select(g => g.name).Distinct().Count()}");
            sb.AppendLine();
            sb.AppendLine($"Діапазон років: {(_movies.Any() ? _movies.Min(m => m.Year) : 0)} - {(_movies.Any() ? _movies.Max(m => m.Year) : 0)}");
            sb.AppendLine($"Середній рейтинг: {(_movies.Any() ? Math.Round(_movies.Average(m => m.Rating), 2) : 0)}");
            sb.AppendLine($"Загальний дохід: {(_movies.Any() ? Math.Round(_movies.Sum(m => m.RevenueMillions ?? 0), 2) : 0)} млн $");

            MessageBox.Show(sb.ToString(), "Інформація про файл (InfoDATA)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowProblemsRows()
        {
            if (_movies == null || !_movies.Any())
            {
                MessageBox.Show("Немає завантажених даних для перевірки.", "Перевірка проблемних рядків", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var problemList = new List<string>();

            for (int i = 0; i < _movies.Count; i++)
            {
                var m = _movies[i];
                if (!MovieValidator.Validate(m, out string error))
                {
                    problemList.Add($"Рядок {i + 1} (ID: {m.Id}, Title: '{m.Title}'): {error}");
                }
            }

            if (!problemList.Any())
            {
                MessageBox.Show("Усі рядки файлу є коректними та не містять помилок!", "Проблемні рядки (Problems Rows)", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string message = $"Знайдено проблемних рядків: {problemList.Count}\n\n" + string.Join("\n", problemList.Take(15));
                if (problemList.Count > 15)
                {
                    message += $"\n\n...та ще {problemList.Count - 15} некоректних записів.";
                }

                MessageBox.Show(message, "Проблемні рядки (Problems Rows)", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void infoDataToolStripMenuItem_Click(object sender, EventArgs e) => ShowInfoData();
        private void problemsRowsToolStripMenuItem_Click(object sender, EventArgs e) => ShowProblemsRows();

        private void infoDATAToolStripMenuItem_Click_1(object sender, EventArgs e) => ShowInfoData();
        private void problemsRowsToolStripMenuItem_Click_1(object sender, EventArgs e) => ShowProblemsRows();

        private void buttonApplyFilters_Click(object sender, EventArgs e) => ApplyFilters();

        private void buttonResetFilters_Click(object sender, EventArgs e)
        {
            if (textBoxQuickSearch != null) textBoxQuickSearch.Clear();
            if (textBoxSearchDirect != null) textBoxSearchDirect.Clear();
            if (textBoxActorsSearch != null) textBoxActorsSearch.Clear();
            if (textBoxSearchGeners != null) textBoxSearchGeners.Clear();

            if (comboBoxGenreSearchAndInfo != null && comboBoxGenreSearchAndInfo.Items.Count > 0) comboBoxGenreSearchAndInfo.SelectedIndex = 0;
            if (_movies.Any() && numericUpDownYearFrom != null)
            {
                numericUpDownYearFrom.Value = numericUpDownYearFrom.Minimum;
            }
            ApplyFilters();
            ApplyReferenceSearch();
        }

        private void LoadReferenceGuides() => ApplyReferenceSearch();

        private void ApplyReferenceSearch()
        {
            if (_movies == null || !_movies.Any()) return;

            string directSearch = textBoxSearchDirect?.Text.Trim();
            if (string.IsNullOrEmpty(directSearch)) directSearch = textBoxQuickSearch?.Text.Trim() ?? "";

            string actorSearch = textBoxActorsSearch?.Text.Trim();
            if (string.IsNullOrEmpty(actorSearch)) actorSearch = textBoxQuickSearch?.Text.Trim() ?? "";

            string genreSearch = textBoxSearchGeners?.Text.Trim();
            if (string.IsNullOrEmpty(genreSearch)) genreSearch = textBoxQuickSearch?.Text.Trim() ?? "";

            if (dataGridViewSearchDirect != null)
            {
                var directors = _movies
                    .Where(m => m.Director != null && !string.IsNullOrEmpty(m.Director.name))
                    .Select(m => m.Director.name.Trim())
                    .Distinct()
                    .Where(d => string.IsNullOrEmpty(directSearch) || d.IndexOf(directSearch, StringComparison.OrdinalIgnoreCase) >= 0)
                    .Select(d => new { Режисер = d })
                    .ToList();

                dataGridViewSearchDirect.DataSource = null;
                dataGridViewSearchDirect.DataSource = directors;
            }

            if (dataGridViewSearchActors != null)
            {
                var actors = _movies
                    .SelectMany(m => m.Actors ?? new List<Actor>())
                    .Where(a => a != null && !string.IsNullOrEmpty(a.name))
                    .Select(a => a.name.Trim())
                    .Distinct()
                    .Where(a => string.IsNullOrEmpty(actorSearch) || a.IndexOf(actorSearch, StringComparison.OrdinalIgnoreCase) >= 0)
                    .Select(a => new { Актор = a })
                    .ToList();

                dataGridViewSearchActors.DataSource = null;
                dataGridViewSearchActors.DataSource = actors;
            }

            if (dataGridViewSearchGeners != null)
            {
                var genres = _movies
                    .SelectMany(m => m.Genres ?? new List<Genre>())
                    .Where(g => g != null && !string.IsNullOrEmpty(g.name))
                    .Select(g => g.name.Trim())
                    .Distinct()
                    .Where(g => string.IsNullOrEmpty(genreSearch) || g.IndexOf(genreSearch, StringComparison.OrdinalIgnoreCase) >= 0)
                    .Select(g => new { Жанр = g })
                    .ToList();

                dataGridViewSearchGeners.DataSource = null;
                dataGridViewSearchGeners.DataSource = genres;
            }
        }

        private void dataGridViewSearchDirect_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewSearchDirect?.CurrentRow == null || dataGridViewSearchDirect.CurrentRow.Cells.Count == 0) return;
            string selected = dataGridViewSearchDirect.CurrentRow.Cells[0].Value?.ToString()?.Trim();

            if (!string.IsNullOrEmpty(selected) && dataGridViewFilmsThisDirect != null)
            {
                var filtered = _movies
                    .Where(m => m.Director != null && m.Director.name != null &&
                                m.Director.name.Trim().Equals(selected, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                dataGridViewFilmsThisDirect.DataSource = null;
                dataGridViewFilmsThisDirect.DataSource = filtered;
            }
        }

        private void dataGridViewSearchActors_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewSearchActors?.CurrentRow == null || dataGridViewSearchActors.CurrentRow.Cells.Count == 0) return;
            string selected = dataGridViewSearchActors.CurrentRow.Cells[0].Value?.ToString()?.Trim();

            if (!string.IsNullOrEmpty(selected) && dataGridViewFilmsThisActor != null)
            {
                var filtered = _movies
                    .Where(m => m.Actors != null && m.Actors.Any(a => a.name != null &&
                                a.name.Trim().Equals(selected, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                dataGridViewFilmsThisActor.DataSource = null;
                dataGridViewFilmsThisActor.DataSource = filtered;
            }
        }

        private void dataGridViewSearchGeners_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewSearchGeners?.CurrentRow == null || dataGridViewSearchGeners.CurrentRow.Cells.Count == 0) return;
            string selected = dataGridViewSearchGeners.CurrentRow.Cells[0].Value?.ToString()?.Trim();

            if (!string.IsNullOrEmpty(selected) && dataGridViewGener != null)
            {
                var filtered = _movies
                    .Where(m => m.Genres != null && m.Genres.Any(g => g.name != null &&
                                g.name.Trim().Equals(selected, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                dataGridViewGener.DataSource = null;
                dataGridViewGener.DataSource = filtered;
            }
        }

        private void buttonAddFilm_Click(object sender, EventArgs e)
        {
            var newMovie = new Movie
            {
                Id = _movies.Any() ? _movies.Max(m => m.Id) + 1 : 1,
                Title = "Новий фільм",
                Year = DateTime.Now.Year,
                Rating = 0.0,
                RuntimeMinutes = 120
            };

            _movies.Add(newMovie);

            int totalRecords = _movies.Count;
            _currentPage = (int)Math.Ceiling((double)totalRecords / _pageSize);

            RefreshGrid();
            UpdateChart();
            SaveChanges();

            if (dataGridViewSearchAndInformation != null && dataGridViewSearchAndInformation.Rows.Count > 0)
            {
                int lastRowIndex = dataGridViewSearchAndInformation.Rows.Count - 1;
                int columnIndex = dataGridViewSearchAndInformation.Columns.Count > 1 ? 1 : 0;

                dataGridViewSearchAndInformation.CurrentCell = dataGridViewSearchAndInformation.Rows[lastRowIndex].Cells[columnIndex];
                dataGridViewSearchAndInformation.BeginEdit(true);
            }

            _logger.LogInfo($"Додано новий фільм ID: {newMovie.Id}");
        }

        private void buttonEditFilm_Click(object sender, EventArgs e)
        {
            if (dataGridViewSearchAndInformation?.CurrentRow != null)
            {
                dataGridViewSearchAndInformation.BeginEdit(true);
            }
            else
            {
                MessageBox.Show("Оберіть рядок у таблиці для редагування!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonDeleteFilm_Click(object sender, EventArgs e)
        {
            if (dataGridViewSearchAndInformation?.CurrentRow?.DataBoundItem is Movie selected)
            {
                if (MessageBox.Show($"Ви дійсно бажаєте видалити '{selected.Title}'?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _movies.Remove(selected);
                    RefreshGrid();
                    UpdateChart();
                    SaveChanges();
                    _logger.LogInfo($"Видалено фільм ID: {selected.Id}");
                }
            }
        }

        private void textBoxQuickSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
            ApplyReferenceSearch();
        }

        private void comboBoxGenreSearchAndInfo_SelectedIndexChanged(object sender, EventArgs e) => RefreshGrid();
        private void numericUpDownYearFrom_ValueChanged(object sender, EventArgs e) => RefreshGrid();

        private void buttonFirstPage_Click(object sender, EventArgs e) { _currentPage = 1; UpdatePagination(); }
        private void buttonPrevPage_Click(object sender, EventArgs e) { if (_currentPage > 1) _currentPage--; UpdatePagination(); }
        private void buttonNextPage_Click(object sender, EventArgs e) { _currentPage++; UpdatePagination(); }
        private void buttonLastPage_Click(object sender, EventArgs e)
        {
            int totalPages = (int)Math.Ceiling((double)_filteredMovies.Count / _pageSize);
            _currentPage = totalPages > 0 ? totalPages : 1;
            UpdatePagination();
        }

        private void numericUpDownPages_ValueChanged(object sender, EventArgs e)
        {
            _currentPage = (int)numericUpDownPages.Value;
            UpdatePagination();
        }

        private void comboBoxPagesChoose_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(comboBoxPagesChoose.SelectedItem?.ToString(), out int size))
            {
                _pageSize = size;
                _currentPage = 1;
                UpdatePagination();
            }
        }

        private void UpdateChart()
        {
            if (formsPlotMain != null && _movies != null && _movies.Any())
            {
                string chartType = comboBoxGrafType?.SelectedItem?.ToString() ?? "Кругова діаграма";
                string xField = comboBoxX?.SelectedItem?.ToString() ?? "Жанр";
                string yField = comboBoxY?.SelectedItem?.ToString() ?? "Кількість";

                ChartService.BuildCustomChart(formsPlotMain, _movies, chartType, xField, yField);
            }
        }

        private void buttonBuildChart_Click(object sender, EventArgs e) => UpdateChart();
        private void comboBoxGrafType_SelectedIndexChanged(object sender, EventArgs e) => UpdateChart();
        private void comboBoxX_SelectedIndexChanged(object sender, EventArgs e) => UpdateChart();
        private void comboBoxY_SelectedIndexChanged(object sender, EventArgs e) => UpdateChart();

        private void buttonSavePng_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "PNG Зображення (*.png)|*.png", FileName = "Chart.png" };
            if (sfd.ShowDialog() == DialogResult.OK && formsPlotMain != null)
            {
                formsPlotMain.Plot.SavePng(sfd.FileName, 800, 600);
                MessageBox.Show("Графік успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonCaculateGroup_Click(object sender, EventArgs e)
        {
            if (!_movies.Any()) return;

            string category = comboBoxGroupBy?.SelectedItem?.ToString() ?? "Жанр";

            if (category == "Жанр")
            {
                var grouped = _movies
                    .SelectMany(m => m.Genres ?? new List<Genre>(), (m, g) => new { Movie = m, GenreName = g.name })
                    .GroupBy(x => x.GenreName)
                    .Select(g => new
                    {
                        Жанр = g.Key,
                        Кількість = g.Count(),
                        СереднійРейтинг = Math.Round(g.Average(x => x.Movie.Rating), 2),
                        ЗагальнийДохід = Math.Round(g.Sum(x => x.Movie.RevenueMillions ?? 0), 2)
                    })
                    .ToList();

                if (dataGridViewResultGroup != null) dataGridViewResultGroup.DataSource = grouped;
            }
            else if (category == "Режисер")
            {
                var grouped = _movies
                    .Where(m => m.Director != null)
                    .GroupBy(m => m.Director.name)
                    .Select(g => new
                    {
                        Режисер = g.Key,
                        Кількість = g.Count(),
                        СереднійРейтинг = Math.Round(g.Average(x => x.Rating), 2),
                        ЗагальнийДохід = Math.Round(g.Sum(x => x.RevenueMillions ?? 0), 2)
                    })
                    .ToList();

                if (dataGridViewResultGroup != null) dataGridViewResultGroup.DataSource = grouped;
            }
        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            string format = comboBoxSaveFormat?.SelectedItem?.ToString() ?? "xlsx";
            if (format.Equals("xlsx", StringComparison.OrdinalIgnoreCase))
            {
                GenerateReport(new XlsxReportService(), "Excel (*.xlsx)|*.xlsx", "Report.xlsx");
            }
            else
            {
                GenerateReport(new DocxReportService(), "Word (*.docx)|*.docx", "Report.docx");
            }
        }

        private void mToolStripMenuItemMakeRapXLSX_Click(object sender, EventArgs e) => GenerateReport(new XlsxReportService(), "Excel (*.xlsx)|*.xlsx", "Report.xlsx");
        private void makeRaportDOCXToolStripMenuItem_Click(object sender, EventArgs e) => GenerateReport(new DocxReportService(), "Word (*.docx)|*.docx", "Report.docx");

        private void GenerateReport(IReportService reportService, string filter, string defaultName)
        {
            using var sfd = new SaveFileDialog { Filter = filter, FileName = defaultName };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    reportService.GenerateReport(sfd.FileName, _filteredMovies, "Каталог Фільмів");
                    _logger.LogInfo($"Згенеровано звіт: {sfd.FileName}");
                    MessageBox.Show("Звіт створено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    _logger.LogError("Помилка при створенні звіту", ex);
                    MessageBox.Show($"Помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void buttonRefreshLog_Click(object sender, EventArgs e)
        {
            if (richTextBox1 != null) richTextBox1.Lines = _logger.GetLogs();
        }
        private void buttonClearLog_Click(object sender, EventArgs e)
        {
            _logger.ClearLogs();
            if (richTextBox1 != null) richTextBox1.Clear();
        }
        private void buttonOpenFileLog_Click(object sender, EventArgs e)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "application.log");
            if (File.Exists(path))
            {
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
            else
            {
                MessageBox.Show("Файл логів ще не створено.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }        private void aboutProgramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Лабораторна робота №1 (#2)\nКаталог фільмів IMDB\nВерсія 1.0", "Про програму", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void textBoxSearchDirect_TextChanged(object sender, EventArgs e) => ApplyReferenceSearch();
        private void textBoxActorsSearch_TextChanged(object sender, EventArgs e) => ApplyReferenceSearch();
        private void textBoxSearchGeners_TextChanged(object sender, EventArgs e) => ApplyReferenceSearch();

        private void dataGridViewSearchAndInformation_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void comboBoxGroupBy_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBoxAgregatFile_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBoxCaculationParametrs_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBoxSaveFormat_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dataGridViewResultGroup_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridViewSearchDirect_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridViewFilmsThisDirect_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridViewSearchActors_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridViewFilmsThisActor_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridViewSearchGeners_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridViewGener_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}