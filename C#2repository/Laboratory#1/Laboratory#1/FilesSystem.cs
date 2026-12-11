using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SkiaSharp;
using System;
using System.IO;
using System.Windows.Forms;

namespace Laboratory_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupListView();
            listViewInfo.DoubleClick += listViewInfo_DoubleClick;
            DrivesService.PopulateDrives(DriversComboBox, comboBoxDrivesGraf);
        }

        private void SetupListView()
        {
            listViewInfo.View = View.Details;
            listViewInfo.FullRowSelect = true;
            listViewInfo.GridLines = true;
            listViewInfo.Columns.Clear();
            listViewInfo.Columns.Add("Назва", 220);
            listViewInfo.Columns.Add("Розмір", 100);
            listViewInfo.Columns.Add("Тип файлу", 100);
        }

        private void DriversComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DriversComboBox.SelectedItem == null) return;
            string drive = DriversComboBox.SelectedItem.ToString();

            FileManagerService.BuildFolderTree(drive, treeViewMyFolders);
            LoadFolderContent(drive);
        }

        private void comboBoxDrivesGraf_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxDrivesGraf.SelectedItem == null) return;

            string selectedDrive = comboBoxDrivesGraf.SelectedItem.ToString();

            var (usedGb, freeGb) = DrivesService.GetDiskSpaceGb(selectedDrive);

            pieChart1.Series = new ISeries[]
            {
                new PieSeries<double> { Values = new double[] { usedGb }, Name = $"Used ({usedGb} GB)", Fill = new SolidColorPaint(SKColors.DodgerBlue) },
                new PieSeries<double> { Values = new double[] { freeGb }, Name = $"Free ({freeGb} GB)", Fill = new SolidColorPaint(SKColors.WhiteSmoke) }
            };
            var analysis = FileManagerService.AnalyzeFolder(selectedDrive);

            cartesianChart1.Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "MB",
                    Values = new double[]
                    {
                        Math.Round(analysis.VideoMb, 1),
                        Math.Round(analysis.AudioMb, 1),
                        Math.Round(analysis.ImagesMb, 1),
                        Math.Round(analysis.DocsMb, 1),
                        Math.Round(analysis.ExecutablesMb, 1),
                        Math.Round(analysis.OtherMb, 1)
                    },
                    Fill = new SolidColorPaint(SKColors.DodgerBlue)
                }
            };

            cartesianChart1.XAxes = new[] { new Axis { Labels = new[] { "Video", "Audio", "Images", "Docs", "Apps/Sys", "Other" } } };
            cartesianChart1.YAxes = new[] { new Axis { MinLimit = 0 } };

            ListRecommendations.Items.Clear();
            foreach (var item in analysis.Recommendations)
                ListRecommendations.Items.Add(item);
        }

        private void treeViewMyFolders_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag != null)
                LoadFolderContent(e.Node.Tag.ToString());
        }

        private void LoadFolderContent(string path)
        {
            if (!Directory.Exists(path)) return;

            textBoxPath.Text = path;
            listViewInfo.Items.Clear();

            DirectoryInfo dir = new DirectoryInfo(path);

            try
            {
                foreach (var d in dir.GetDirectories())
                {
                    var item = new ListViewItem(d.Name) { Tag = d.FullName };
                    item.SubItems.Add("<Папка>");
                    item.SubItems.Add("Папка");
                    listViewInfo.Items.Add(item);
                }

                foreach (var f in dir.GetFiles())
                {
                    double sizeMb = f.Length / (1024.0 * 1024.0);
                    string ext = string.IsNullOrEmpty(f.Extension) ? "Файл" : f.Extension.ToUpper();

                    var item = new ListViewItem(f.Name) { Tag = f.FullName };
                    item.SubItems.Add($"{sizeMb:F2} MB");
                    item.SubItems.Add(ext);
                    listViewInfo.Items.Add(item);
                }
            }
            catch { }

            var analysis = FileManagerService.AnalyzeFolder(path);
            if (labelWeightFile != null)
                labelWeightFile.Text = $"{analysis.TotalSizeMb / 1024.0:F2} GB ({analysis.TotalSizeMb:F0} MB)";

            ListRecommendations.Items.Clear();
            foreach (var item in analysis.Recommendations)
                ListRecommendations.Items.Add(item);

            cartesianChart1.Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "MB",
                    Values = new double[]
                    {
                        Math.Round(analysis.VideoMb, 1),
                        Math.Round(analysis.AudioMb, 1),
                        Math.Round(analysis.ImagesMb, 1),
                        Math.Round(analysis.DocsMb, 1),
                        Math.Round(analysis.ExecutablesMb, 1),
                        Math.Round(analysis.OtherMb, 1)
                    },
                    Fill = new SolidColorPaint(SKColors.DodgerBlue)
                }
            };
            cartesianChart1.XAxes = new[] { new Axis { Labels = new[] { "Video", "Audio", "Images", "Docs", "Apps/Sys", "Other" } } };
            cartesianChart1.YAxes = new[] { new Axis { MinLimit = 0 } };
        }

        private void listViewInfo_DoubleClick(object sender, EventArgs e)
        {
            if (listViewInfo.SelectedItems.Count > 0 && listViewInfo.SelectedItems[0].Tag != null)
            {
                string selectedPath = listViewInfo.SelectedItems[0].Tag.ToString();

                if (Directory.Exists(selectedPath))
                {
                    LoadFolderContent(selectedPath);
                }
            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxPath.Text)) return;
            DirectoryInfo currentDir = new DirectoryInfo(textBoxPath.Text);
            if (currentDir.Parent != null) LoadFolderContent(currentDir.Parent.FullName);
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (listViewInfo.SelectedItems.Count == 0) return;
            string path = listViewInfo.SelectedItems[0].Tag?.ToString();

            if (!string.IsNullOrEmpty(path) && TrashBinService.DeletePath(path))
            {
                MessageBox.Show("Успішно видалено!", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFolderContent(textBoxPath.Text);
            }
        }

        private void buttonTrashCan_Click(object sender, EventArgs e)
        {
            if (TrashBinService.DeletedItems.Count == 0)
            {
                MessageBox.Show("Корзина порожня!", "Корзина", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string items = string.Join("\n", TrashBinService.DeletedItems);
            if (MessageBox.Show($"Видалені елементи:\n\n{items}\n\nОчистити корзину?", "Корзина", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                TrashBinService.ClearTrash();
                MessageBox.Show("Корзину очищено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonDeleteFile_Click(object sender, EventArgs e)
        {
            if (ListRecommendations.SelectedItem == null) return;

            string fileName = ListRecommendations.SelectedItem.ToString().Split('(')[0].Trim();
            string currentPath = !string.IsNullOrEmpty(textBoxPath.Text)
                ? textBoxPath.Text
                : comboBoxDrivesGraf.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(currentPath)) return;

            string fullPath = Path.Combine(currentPath, fileName);

            if (TrashBinService.DeletePath(fullPath))
            {
                MessageBox.Show("Файл видалено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (Directory.Exists(textBoxPath.Text))
                    LoadFolderContent(textBoxPath.Text);
                else if (comboBoxDrivesGraf.SelectedItem != null)
                    comboBoxDrivesGraf_SelectedIndexChanged(null, null);
            }
        }

        private void buttonDeleteAllRec_Click(object sender, EventArgs e)
        {
            if (ListRecommendations.Items.Count == 0) return;

            string currentPath = !string.IsNullOrEmpty(textBoxPath.Text)
                ? textBoxPath.Text
                : comboBoxDrivesGraf.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(currentPath)) return;

            if (MessageBox.Show("Видалити всі рекомендовані файли?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                for (int i = ListRecommendations.Items.Count - 1; i >= 0; i--)
                {
                    string fileName = ListRecommendations.Items[i].ToString().Split('(')[0].Trim();
                    string fullPath = Path.Combine(currentPath, fileName);
                    TrashBinService.DeletePath(fullPath);
                }

                MessageBox.Show("Усі рекомендовані файли видалено!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (Directory.Exists(textBoxPath.Text))
                    LoadFolderContent(textBoxPath.Text);
                else if (comboBoxDrivesGraf.SelectedItem != null)
                    comboBoxDrivesGraf_SelectedIndexChanged(null, null);
            }
        }
    }
}