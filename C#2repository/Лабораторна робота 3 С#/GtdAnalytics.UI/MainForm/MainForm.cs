using GtdAnalytics.Data.Entities;
using GtdAnalytics.Services.DTOs;
using GtdAnalytics.Services.Implementations;
using GtdAnalytics.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace GtdAnalytics.UI.MainForm
{
    public partial class MainForm : Form
    {
        private readonly IIncidentService _incidentService;
        private readonly IImportService _importService;
        private readonly IAnalyticsService _analyticsService;
        private DataGridView? _dgvIncidents;
        private DataGridView? _dgvDictionaries;
        private DataGridView? _dgvAnalytics;
        private Control? _importLogControl;
        private long? _selectedIncidentEventId = null;
        private int? _selectedDictionaryItemId = null;
        private bool _isInternalChange = false;
        public MainForm()
        {
            InitializeComponent();
            _incidentService = new IncidentService();
            _importService = new CsvImportService();
            _analyticsService = new AnalyticsService();
            KeyPreview = true;
            KeyDown += MainForm_KeyDown;
            Load += MainForm_Load;
        }
        private void MainForm_Load(object? sender, EventArgs e)
        {
            try
            {
                FindDynamicControls();
                ConfigureDataGridView(_dgvIncidents, DgvIncidents_SelectionChanged);
                ConfigureDataGridView(_dgvDictionaries, DgvDictionaries_SelectionChanged);
                ConfigureDataGridView(_dgvAnalytics, null);
                _incidentService.EnsureDatabaseCreated();
                SetupControlsInitialState();
                ReloadAllLookups();
                LoadIncidentsTable();
                LoadDictionaryTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка ініціалізації програми:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FindDynamicControls()
        {
            var tabControl = Controls.OfType<TabControl>().FirstOrDefault();
            if (tabControl == null) return;
            if (tabControl.TabPages.Count > 0)
                _dgvIncidents = FindControlRecursive<DataGridView>(tabControl.TabPages[0]);
            if (tabControl.TabPages.Count > 1)
            {
                _importLogControl = FindControlRecursive<ListBox>(tabControl.TabPages[1]);
                if (_importLogControl == null)
                    _importLogControl = FindControlRecursive<RichTextBox>(tabControl.TabPages[1]);
                if (_importLogControl == null)
                    _importLogControl = FindControlRecursive<TextBox>(tabControl.TabPages[1], t => t.Multiline);
            }
            if (tabControl.TabPages.Count > 2)
                _dgvDictionaries = FindControlRecursive<DataGridView>(tabControl.TabPages[2]);
            if (tabControl.TabPages.Count > 3)
                _dgvAnalytics = FindControlRecursive<DataGridView>(tabControl.TabPages[3]);
        }
        private static T? FindControlRecursive<T>(Control parent, Func<T, bool>? predicate = null) where T : Control
        {
            foreach (Control c in parent.Controls)
            {
                if (c is T typed && (predicate == null || predicate(typed))) return typed;
                var found = FindControlRecursive(c, predicate);
                if (found != null) return found;
            }
            return null;
        }
        private void ConfigureDataGridView(DataGridView? dgv, EventHandler? selectionChangedHandler)
        {
            if (dgv == null) return;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ScrollBars = ScrollBars.Both;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 250);
            dgv.MouseEnter += (s, e) => { if (!dgv.Focused) dgv.Focus(); };
            if (selectionChangedHandler != null) dgv.SelectionChanged += selectionChangedHandler;
        }
        private void SetupControlsInitialState()
        {
            numericUpDownYear.Minimum = 0;
            numericUpDownYear.Maximum = 2030;
            numericUpDownMonth.Minimum = 0;
            numericUpDownMonth.Maximum = 12;
            numericUpDownDay.Minimum = 0;
            numericUpDownDay.Maximum = 31;
            numericUpDownKilled.Minimum = 0;
            numericUpDownKilled.Maximum = 100000;
            numericUpDownWounded.Minimum = 0;
            numericUpDownWounded.Maximum = 100000;
            SetupSmartNumeric(numericUpDownYear, 2024);
            SetupSmartNumeric(numericUpDownMonth, 1);
            SetupSmartNumeric(numericUpDownDay, 1);
            SetupSmartNumeric(numericUpDownKilled, 0);
            SetupSmartNumeric(numericUpDownWounded, 0);
            dateTimePickerResolutionDate.ShowCheckBox = true;
            dateTimePickerResolutionDate.Checked = false;
            dateTimePickerResolutionDate.Enabled = false;
            numericUpDownImportLimit.Minimum = 100;
            numericUpDownImportLimit.Maximum = 200000;
            if (numericUpDownImportLimit.Value < 500) numericUpDownImportLimit.Value = 5000;
            comboBoxDirectoryСhoice.Items.Clear();
            comboBoxDirectoryСhoice.Items.AddRange(new object[]
            {
                "Країни (Countries)",
                "Макрорегіони (Regions)",
                "Типи атак (AttackTypes)",
                "Типи цілей (TargetTypes)",
                "Угруповання (PerpetratorGroups)"
            });
            comboBoxDirectoryСhoice.SelectedIndex = 0;
            var cleanAnalyticItems = comboBoxAnalitStatistic.Items.Cast<object>()
                .Select(x => x?.ToString()?.Trim() ?? "")
                .Where(s => !string.IsNullOrEmpty(s)).ToArray();
            comboBoxAnalitStatistic.Items.Clear();
            if (cleanAnalyticItems.Length > 0) comboBoxAnalitStatistic.Items.AddRange(cleanAnalyticItems);
            else comboBoxAnalitStatistic.Items.AddRange(new object[] { "ТОП-10 країн", "Активність угруповань", "Динаміка по роках", "Незакриті тривалі події" });
            comboBoxAnalitStatistic.SelectedIndex = 0;
            ClearIncidentInputs();
        }
        private void SetupSmartNumeric(NumericUpDown num, decimal defaultOnEnter)
        {
            num.Enter += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(num.Text))
                {
                    num.Value = defaultOnEnter;
                    num.Text = defaultOnEnter.ToString();
                }
            };
        }
        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            var tabControl = Controls.OfType<TabControl>().FirstOrDefault();
            if (tabControl == null) return;
            e.Handled = true;
            e.SuppressKeyPress = true;
            switch (tabControl.SelectedIndex)
            {
                case 0: buttonFind_Click(sender!, EventArgs.Empty); break;
                case 1: buttonStartImport_Click(sender!, EventArgs.Empty); break;
                case 2: buttonAddDirectory_Click(sender!, EventArgs.Empty); break;
                case 3: button1_Click(sender!, EventArgs.Empty); break;
            }
        }
        private void ReloadAllLookups()
        {
            var countries = _incidentService.GetCountries();
            var countryList = new List<Country> { new Country { Id = 0, Name = "-- Усі країни --" } };
            countryList.AddRange(countries);
            comboBoxCountry.DataSource = countryList;
            comboBoxCountry.DisplayMember = "Name";
            comboBoxCountry.ValueMember = "Id";
            var attacks = _incidentService.GetAttackTypes();
            var attackList = new List<AttackType> { new AttackType { Id = 0, Name = "-- Усі типи атак --" } };
            attackList.AddRange(attacks);
            comboBoxAttackType.DataSource = attackList;
            comboBoxAttackType.DisplayMember = "Name";
            comboBoxAttackType.ValueMember = "Id";
            var targets = _incidentService.GetTargetTypes();
            var targetList = new List<TargetType> { new TargetType { Id = 0, Name = "-- Усі типи цілей --" } };
            targetList.AddRange(targets);
            comboBoxTargetType.DataSource = targetList;
            comboBoxTargetType.DisplayMember = "Name";
            comboBoxTargetType.ValueMember = "Id";
            comboBoxCountryRegoin.DataSource = _incidentService.GetRegions();
            comboBoxCountryRegoin.DisplayMember = "Name";
            comboBoxCountryRegoin.ValueMember = "Id";        }

        private void LoadIncidentsTable(List<Incident>? customList = null)
        {
            if (_dgvIncidents == null) return;
            var incidents = customList ?? _incidentService.GetAllIncidents();
            var viewData = incidents.Select(i => new
            {
                EventId = i.EventId,
                Дата = $"{i.Year:D4}-{i.Month:D2}-{i.Day:D2}",
                Країна = i.Country?.Name ?? "-",
                Регіон = i.Country?.Region?.Name ?? "-",
                Тип_атаки = i.AttackType?.Name ?? "-",
                Тип_цілі = i.TargetType?.Name ?? "-",
                Угруповання = i.Group?.Name ?? "Unknown",
                Понад_24год = i.IsExtended ? "Так (>24h)" : "Ні (<24h)",
                Дата_завершення = i.ResolutionDate?.ToString("dd.MM.yyyy") ?? "-",
                Загиблі = i.KilledCount,
                Поранені = i.WoundedCount,
                RawYear = i.Year,
                RawMonth = i.Month,
                RawDay = i.Day,
                RawCountryId = i.CountryId,
                RawAttackTypeId = i.AttackTypeId,
                RawTargetTypeId = i.TargetTypeId,
                RawIsExtended = i.IsExtended,
                RawResolutionDate = i.ResolutionDate
            }).ToList();

            _isInternalChange = true;
            _dgvIncidents.DataSource = viewData;
            string[] hiddenCols = { "RawYear", "RawMonth", "RawDay", "RawCountryId", "RawAttackTypeId", "RawTargetTypeId", "RawIsExtended", "RawResolutionDate" };
            foreach (var colName in hiddenCols)
                if (_dgvIncidents.Columns[colName] != null) _dgvIncidents.Columns[colName]!.Visible = false;
            _dgvIncidents.ClearSelection();
            _isInternalChange = false;
        }
        private void DgvIncidents_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isInternalChange || _dgvIncidents == null || _dgvIncidents.CurrentRow == null) return;
            var row = _dgvIncidents.CurrentRow;
            if (row.Cells["EventId"]?.Value == null) return;
            _isInternalChange = true;
            try
            {
                _selectedIncidentEventId = Convert.ToInt64(row.Cells["EventId"].Value);
                comboBoxCountry.SelectedValue = Convert.ToInt32(row.Cells["RawCountryId"].Value);
                comboBoxAttackType.SelectedValue = Convert.ToInt32(row.Cells["RawAttackTypeId"].Value);
                comboBoxTargetType.SelectedValue = Convert.ToInt32(row.Cells["RawTargetTypeId"].Value);
                textBoxGroups.Text = row.Cells["Угруповання"].Value?.ToString() ?? "";
                int y = Convert.ToInt32(row.Cells["RawYear"].Value);
                int m = Convert.ToInt32(row.Cells["RawMonth"].Value);
                int d = Convert.ToInt32(row.Cells["RawDay"].Value);
                numericUpDownYear.Value = Math.Clamp(y, 0, 2030);
                numericUpDownYear.Text = y.ToString();
                numericUpDownMonth.Value = Math.Clamp(m, 0, 12);
                numericUpDownMonth.Text = m.ToString();
                numericUpDownDay.Value = Math.Clamp(d, 0, 31);
                numericUpDownDay.Text = d.ToString();
                bool isExt = Convert.ToBoolean(row.Cells["RawIsExtended"].Value);
                checkBoxLongAttack.Checked = isExt;
                checkBoxShortAttack.Checked = !isExt;
                dateTimePickerResolutionDate.Enabled = isExt;
                var resObj = row.Cells["RawResolutionDate"].Value;
                if (resObj != null && resObj != DBNull.Value && DateTime.TryParse(resObj.ToString(), out DateTime resDt))
                {
                    dateTimePickerResolutionDate.Value = resDt;
                    dateTimePickerResolutionDate.Checked = true;
                }
                else dateTimePickerResolutionDate.Checked = false;
                var kVal = row.Cells["Загиблі"].Value;
                if (kVal != null && kVal != DBNull.Value)
                {
                    int k = Convert.ToInt32(kVal);
                    numericUpDownKilled.Value = Math.Max(0, k);
                    numericUpDownKilled.Text = k.ToString();
                }
                else numericUpDownKilled.Text = "";
                var wVal = row.Cells["Поранені"].Value;
                if (wVal != null && wVal != DBNull.Value)
                {
                    int w = Convert.ToInt32(wVal);
                    numericUpDownWounded.Value = Math.Max(0, w);
                    numericUpDownWounded.Text = w.ToString();
                }
                else numericUpDownWounded.Text = "";
            }
            finally { _isInternalChange = false; }
        }
        private void ClearIncidentInputs()
        {
            _isInternalChange = true;
            _selectedIncidentEventId = null;
            if (comboBoxCountry.Items.Count > 0) comboBoxCountry.SelectedIndex = 0;
            if (comboBoxAttackType.Items.Count > 0) comboBoxAttackType.SelectedIndex = 0;
            if (comboBoxTargetType.Items.Count > 0) comboBoxTargetType.SelectedIndex = 0;
            textBoxGroups.Clear();
            numericUpDownYear.Text = "";
            numericUpDownMonth.Text = "";
            numericUpDownDay.Text = "";
            numericUpDownKilled.Text = "";
            numericUpDownWounded.Text = "";
            checkBoxLongAttack.Checked = false;
            checkBoxShortAttack.Checked = false;
            dateTimePickerResolutionDate.Checked = false;
            dateTimePickerResolutionDate.Enabled = false;
            _dgvIncidents?.ClearSelection();
            _isInternalChange = false;
        }
        private void buttonFind_Click(object sender, EventArgs e)
        {
            try
            {
                bool? isExtendedFilter = null;
                if (checkBoxLongAttack.Checked && !checkBoxShortAttack.Checked) isExtendedFilter = true;
                else if (checkBoxShortAttack.Checked && !checkBoxLongAttack.Checked) isExtendedFilter = false;

                var filter = new IncidentFilterDto
                {
                    CountryId = comboBoxCountry.SelectedValue is int cId && cId > 0 ? cId : null,
                    AttackTypeId = comboBoxAttackType.SelectedValue is int aId && aId > 0 ? aId : null,
                    TargetTypeId = comboBoxTargetType.SelectedValue is int tId && tId > 0 ? tId : null,
                    GroupNamePart = string.IsNullOrWhiteSpace(textBoxGroups.Text) ? null : textBoxGroups.Text.Trim(),
                    Year = !string.IsNullOrWhiteSpace(numericUpDownYear.Text) && numericUpDownYear.Value > 0 ? (int)numericUpDownYear.Value : null,
                    Month = !string.IsNullOrWhiteSpace(numericUpDownMonth.Text) && numericUpDownMonth.Value > 0 ? (int)numericUpDownMonth.Value : null,
                    Day = !string.IsNullOrWhiteSpace(numericUpDownDay.Text) && numericUpDownDay.Value > 0 ? (int)numericUpDownDay.Value : null,
                    IsExtended = isExtendedFilter
                };
                LoadIncidentsTable(_incidentService.SearchIncidents(filter));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка під час пошуку:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void buttonClean_Click(object sender, EventArgs e)
        {
            ClearIncidentInputs();
            LoadIncidentsTable();
        }
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var incident = BuildIncidentFromInputs();
                _incidentService.AddIncident(incident, textBoxGroups.Text);
                MessageBox.Show($"Новий інцидент зареєстровано!\nEventId: {incident.EventId}", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadAllLookups();
                ClearIncidentInputs();
                LoadIncidentsTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не вдалося додати інцидент:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedIncidentEventId == null)
                {
                    MessageBox.Show("Оберіть рядок інциденту в таблиці для редагування.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                var incident = BuildIncidentFromInputs();
                incident.EventId = _selectedIncidentEventId.Value;
                _incidentService.UpdateIncident(incident, textBoxGroups.Text);
                MessageBox.Show("Дані інциденту оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ReloadAllLookups();
                LoadIncidentsTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не вдалося оновити інцидент:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedIncidentEventId == null)
                {
                    MessageBox.Show("Оберіть рядок інциденту в таблиці для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show($"Видалити інцидент №{_selectedIncidentEventId}?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                _incidentService.DeleteIncident(_selectedIncidentEventId.Value);
                MessageBox.Show("Інцидент видалено.", "Видалено", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearIncidentInputs();
                LoadIncidentsTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка видалення:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private Incident BuildIncidentFromInputs()
        {
            int countryId = comboBoxCountry.SelectedValue is int c ? c : 0;
            int attackId = comboBoxAttackType.SelectedValue is int a ? a : 0;
            int targetId = comboBoxTargetType.SelectedValue is int t ? t : 0;
            if (countryId <= 0) throw new InvalidOperationException("Оберіть конкретну країну зі списку.");
            if (attackId <= 0) throw new InvalidOperationException("Оберіть конкретний тип атаки зі списку.");
            if (targetId <= 0) throw new InvalidOperationException("Оберіть конкретний тип цілі зі списку.");

            int year = string.IsNullOrWhiteSpace(numericUpDownYear.Text) ? 0 : (int)numericUpDownYear.Value;
            int month = string.IsNullOrWhiteSpace(numericUpDownMonth.Text) ? 0 : (int)numericUpDownMonth.Value;
            int day = string.IsNullOrWhiteSpace(numericUpDownDay.Text) ? 0 : (int)numericUpDownDay.Value;
            bool isExtended = checkBoxLongAttack.Checked;
            DateTime? resolutionDate = (isExtended && dateTimePickerResolutionDate.Checked) ? dateTimePickerResolutionDate.Value.Date : null;
            int? killed = string.IsNullOrWhiteSpace(numericUpDownKilled.Text) ? null : (int)numericUpDownKilled.Value;
            int? wounded = string.IsNullOrWhiteSpace(numericUpDownWounded.Text) ? null : (int)numericUpDownWounded.Value;
            return new Incident
            {
                Year = year,
                Month = month,
                Day = day,
                IsExtended = isExtended,
                ResolutionDate = resolutionDate,
                CountryId = countryId,
                AttackTypeId = attackId,
                TargetTypeId = targetId,
                KilledCount = killed,
                WoundedCount = wounded
            };
        }
        private void checkBoxLongAttack_CheckedChanged(object sender, EventArgs e)
        {
            if (_isInternalChange) return;
            _isInternalChange = true;
            if (checkBoxLongAttack.Checked)
            {
                checkBoxShortAttack.Checked = false;
                dateTimePickerResolutionDate.Enabled = true;
            }
            else
            {
                dateTimePickerResolutionDate.Checked = false;
                dateTimePickerResolutionDate.Enabled = false;
            }
            _isInternalChange = false;
        }
        private void checkBoxShortAttack_CheckedChanged(object sender, EventArgs e)
        {
            if (_isInternalChange) return;
            _isInternalChange = true;
            if (checkBoxShortAttack.Checked)
            {
                checkBoxLongAttack.Checked = false;
                dateTimePickerResolutionDate.Checked = false;
                dateTimePickerResolutionDate.Enabled = false;
            }
            _isInternalChange = false;
        }
        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Title = "Оберіть файл GTD (CSV)", Filter = "CSV файли (*.csv)|*.csv|Усі файли (*.*)|*.*" };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                textBoxFilePathCSV.Text = dialog.FileName;
                AppendImportLog($"Обрано файл: {dialog.FileName}");
            }
        }
        private async void buttonStartImport_Click(object sender, EventArgs e)
        {
            string filePath = textBoxFilePathCSV.Text.Trim();
            if (string.IsNullOrWhiteSpace(filePath))
            {
                MessageBox.Show("Оберіть CSV-файл через «Browse...».", "Файл не обрано", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            buttonStartImport.Enabled = false;
            buttonBrowse.Enabled = false;
            progressBarImport.Value = 0;
            ClearImportLog();
            AppendImportLog("Початок імпорту даних у SQLite...");
            try
            {
                int limit = (int)numericUpDownImportLimit.Value;
                bool clearBefore = checkBoxClearBeforeImport.Checked;
                var progress = new Progress<int>(pct => progressBarImport.Value = Math.Clamp(pct, 0, 100));
                var result = await _importService.ImportFromCsvAsync(filePath, limit, clearBefore, progress);
                foreach (var line in result.Logs) AppendImportLog(line);
                AppendImportLog("Імпорт успішно завершено!");
                ReloadAllLookups();
                LoadIncidentsTable();
                LoadDictionaryTable();
                MessageBox.Show($"Імпорт завершено!\nЗавантажено інцидентів: {result.IncidentsAdded}", "Імпорт GTD", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                AppendImportLog($"ПОМИЛКА: {ex.Message}");
                MessageBox.Show($"Помилка імпорту CSV:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                buttonStartImport.Enabled = true;
                buttonBrowse.Enabled = true;
            }
        }
        private void ClearImportLog()
        {
            if (_importLogControl is ListBox lb) lb.Items.Clear();
            else if (_importLogControl is TextBoxBase tb) tb.Clear();
        }
        private void AppendImportLog(string message)
        {
            string line = $"[{DateTime.Now:HH:mm:ss}] {message}";
            if (_importLogControl is ListBox lb) { lb.Items.Add(line); lb.TopIndex = lb.Items.Count - 1; }
            else if (_importLogControl is TextBoxBase tb) tb.AppendText(line + Environment.NewLine);
        }
        private void comboBoxDirectoryСhoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedDictionaryItemId = null;
            textBoxName.Clear();
            LoadDictionaryTable();
        }
        private void LoadDictionaryTable()
        {
            if (_dgvDictionaries == null) return;
            int dictIndex = comboBoxDirectoryСhoice.SelectedIndex;
            comboBoxCountryRegoin.Enabled = dictIndex == 0;
            _isInternalChange = true;
            switch (dictIndex)
            {
                case 0:
                    _dgvDictionaries.DataSource = _incidentService.GetCountries()
                        .Select(c => new { Id = c.Id, Назва = c.Name, Макрорегіон = c.Region?.Name ?? "-", RawRegionId = c.RegionId }).ToList();
                    if (_dgvDictionaries.Columns["RawRegionId"] != null) _dgvDictionaries.Columns["RawRegionId"]!.Visible = false;
                    break;
                case 1:
                    _dgvDictionaries.DataSource = _incidentService.GetRegions().Select(r => new { Id = r.Id, Назва = r.Name }).ToList();
                    break;
                case 2:
                    _dgvDictionaries.DataSource = _incidentService.GetAttackTypes().Select(a => new { Id = a.Id, Назва = a.Name }).ToList();
                    break;
                case 3:
                    _dgvDictionaries.DataSource = _incidentService.GetTargetTypes().Select(t => new { Id = t.Id, Назва = t.Name }).ToList();
                    break;
                case 4:
                    _dgvDictionaries.DataSource = _incidentService.GetGroups().Select(g => new { Id = g.Id, Назва = g.Name }).ToList();
                    break;
            }
            _dgvDictionaries.ClearSelection();
            _isInternalChange = false;
        }
        private void DgvDictionaries_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isInternalChange || _dgvDictionaries == null || _dgvDictionaries.CurrentRow == null) return;
            var row = _dgvDictionaries.CurrentRow;
            if (row.Cells["Id"]?.Value == null) return;
            _selectedDictionaryItemId = Convert.ToInt32(row.Cells["Id"].Value);
            textBoxName.Text = row.Cells["Назва"].Value?.ToString() ?? "";
            if (comboBoxDirectoryСhoice.SelectedIndex == 0 && row.Cells["RawRegionId"]?.Value != null)
                comboBoxCountryRegoin.SelectedValue = Convert.ToInt32(row.Cells["RawRegionId"].Value);
        }
        private void buttonAddDirectory_Click(object sender, EventArgs e)
        {
            try
            {
                string name = textBoxName.Text;
                switch (comboBoxDirectoryСhoice.SelectedIndex)
                {
                    case 0:
                        int regId = comboBoxCountryRegoin.SelectedValue is int r ? r : 0;
                        _incidentService.AddCountry(name, regId);
                        break;
                    case 1: _incidentService.AddRegion(name); break;
                    case 2: _incidentService.AddAttackType(name); break;
                    case 3: _incidentService.AddTargetType(name); break;
                    case 4: _incidentService.AddGroup(name); break;
                }
                textBoxName.Clear();
                ReloadAllLookups();
                LoadDictionaryTable();
                MessageBox.Show("Запис додано до довідника!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DbUpdateException)
            {
                MessageBox.Show("Запис із такою назвою вже існує (UNIQUE).", "Дублікат", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка додавання:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void buttonUpdateDirectory_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedDictionaryItemId == null)
                {
                    MessageBox.Show("Оберіть запис у таблиці для редагування.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string name = textBoxName.Text;
                int id = _selectedDictionaryItemId.Value;
                switch (comboBoxDirectoryСhoice.SelectedIndex)
                {
                    case 0:
                        int regId = comboBoxCountryRegoin.SelectedValue is int r ? r : 0;
                        _incidentService.UpdateCountry(id, name, regId);
                        break;
                    case 1: _incidentService.UpdateRegion(id, name); break;
                    case 2: _incidentService.UpdateAttackType(id, name); break;
                    case 3: _incidentService.UpdateTargetType(id, name); break;
                    case 4: _incidentService.UpdateGroup(id, name); break;
                }
                ReloadAllLookups();
                LoadDictionaryTable();
                LoadIncidentsTable();
                MessageBox.Show("Запис довідника оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DbUpdateException)
            {
                MessageBox.Show("Запис із такою назвою вже існує (UNIQUE).", "Дублікат", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка оновлення:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void buttonDeleteDirectory_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedDictionaryItemId == null)
                {
                    MessageBox.Show("Оберіть запис у таблиці для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show("Видалити обраний запис із довідника?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                int id = _selectedDictionaryItemId.Value;
                switch (comboBoxDirectoryСhoice.SelectedIndex)
                {
                    case 0: _incidentService.DeleteCountry(id); break;
                    case 1: _incidentService.DeleteRegion(id); break;
                    case 2: _incidentService.DeleteAttackType(id); break;
                    case 3: _incidentService.DeleteTargetType(id); break;
                    case 4: _incidentService.DeleteGroup(id); break;
                }
                _selectedDictionaryItemId = null;
                textBoxName.Clear();
                ReloadAllLookups();
                LoadDictionaryTable();
                MessageBox.Show("Запис видалено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Видалення заблоковано:\n{ex.Message}", "Захист цілісності", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (_dgvAnalytics == null) return;
                AnalyticsReportResult report = comboBoxAnalitStatistic.SelectedIndex switch
                {
                    0 => _analyticsService.GetTop10CountriesReport(),
                    1 => _analyticsService.GetGroupActivityReport(),
                    2 => _analyticsService.GetYearlyDynamicsReport(),
                    3 => _analyticsService.GetUnresolvedExtendedIncidentsReport(),
                    _ => _analyticsService.GetTop10CountriesReport()
                };
                _dgvAnalytics.DataSource = report.DataSource;
                _dgvAnalytics.ClearSelection();
                labelresults.Text = $"Підсумки (інцидентів): {report.TotalIncidents}";
                labelKilled.Text = $"Загиблі: {report.TotalKilled}";
                labelWounded.Text = $"Поранені: {report.TotalWounded}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка звіту:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }       
    }
}