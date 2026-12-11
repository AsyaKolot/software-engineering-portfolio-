namespace Laboratory_1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            LiveChartsCore.Drawing.Padding padding1 = new LiveChartsCore.Drawing.Padding();
            LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
            LiveChartsCore.Drawing.Padding padding2 = new LiveChartsCore.Drawing.Padding();
            LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend2 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
            LiveChartsCore.Drawing.Padding padding3 = new LiveChartsCore.Drawing.Padding();
            LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip2 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
            LiveChartsCore.Drawing.Padding padding4 = new LiveChartsCore.Drawing.Padding();
            tabControlMyFunction = new TabControl();
            Work = new TabPage();
            labelWeightFile = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            buttonDelete = new Button();
            listViewInfo = new ListView();
            textBoxPath = new TextBox();
            label1 = new Label();
            treeViewMyFolders = new TreeView();
            buttonTrashCan = new Button();
            labelDrivers = new Label();
            DriversComboBox = new ComboBox();
            buttonBack = new Button();
            tabPage2 = new TabPage();
            label10 = new Label();
            label9 = new Label();
            cartesianChart1 = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            label8 = new Label();
            label7 = new Label();
            comboBoxDrivesGraf = new ComboBox();
            buttonDeleteFile = new Button();
            buttonDeleteAllRec = new Button();
            ListRecommendations = new ListBox();
            label6 = new Label();
            label5 = new Label();
            pieChart1 = new LiveChartsCore.SkiaSharpView.WinForms.PieChart();
            tabControlMyFunction.SuspendLayout();
            Work.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // tabControlMyFunction
            // 
            tabControlMyFunction.AccessibleName = "Work";
            tabControlMyFunction.Controls.Add(Work);
            tabControlMyFunction.Controls.Add(tabPage2);
            tabControlMyFunction.Location = new Point(-4, 0);
            tabControlMyFunction.Name = "tabControlMyFunction";
            tabControlMyFunction.SelectedIndex = 0;
            tabControlMyFunction.Size = new Size(1185, 519);
            tabControlMyFunction.TabIndex = 0;
            // 
            // Work
            // 
            Work.Controls.Add(labelWeightFile);
            Work.Controls.Add(label4);
            Work.Controls.Add(label3);
            Work.Controls.Add(label2);
            Work.Controls.Add(buttonDelete);
            Work.Controls.Add(listViewInfo);
            Work.Controls.Add(textBoxPath);
            Work.Controls.Add(label1);
            Work.Controls.Add(treeViewMyFolders);
            Work.Controls.Add(buttonTrashCan);
            Work.Controls.Add(labelDrivers);
            Work.Controls.Add(DriversComboBox);
            Work.Controls.Add(buttonBack);
            Work.ForeColor = Color.FromArgb(0, 192, 0);
            Work.Location = new Point(4, 29);
            Work.Name = "Work";
            Work.Padding = new Padding(3);
            Work.Size = new Size(1177, 486);
            Work.TabIndex = 0;
            Work.Text = "Work";
            Work.UseVisualStyleBackColor = true;
            // 
            // labelWeightFile
            // 
            labelWeightFile.AutoSize = true;
            labelWeightFile.Location = new Point(1056, 114);
            labelWeightFile.Name = "labelWeightFile";
            labelWeightFile.Size = new Size(18, 20);
            labelWeightFile.TabIndex = 15;
            labelWeightFile.Text = "...";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(876, 157);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(991, 114);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 13;
            label3.Text = "Weight:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(375, 39);
            label2.Name = "label2";
            label2.Size = new Size(40, 20);
            label2.TabIndex = 12;
            label2.Text = "Path:";
            // 
            // buttonDelete
            // 
            buttonDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            buttonDelete.Location = new Point(809, 395);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(178, 39);
            buttonDelete.TabIndex = 11;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // listViewInfo
            // 
            listViewInfo.Location = new Point(375, 96);
            listViewInfo.Name = "listViewInfo";
            listViewInfo.Size = new Size(612, 279);
            listViewInfo.TabIndex = 10;
            listViewInfo.UseCompatibleStateImageBehavior = false;
            listViewInfo.View = View.Details;
            // 
            // textBoxPath
            // 
            textBoxPath.Location = new Point(421, 39);
            textBoxPath.Name = "textBoxPath";
            textBoxPath.Size = new Size(566, 27);
            textBoxPath.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 73);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 8;
            label1.Text = "Folders";
            // 
            // treeViewMyFolders
            // 
            treeViewMyFolders.Location = new Point(15, 96);
            treeViewMyFolders.Name = "treeViewMyFolders";
            treeViewMyFolders.Size = new Size(337, 365);
            treeViewMyFolders.TabIndex = 6;
            treeViewMyFolders.AfterSelect += treeViewMyFolders_AfterSelect;
            // 
            // buttonTrashCan
            // 
            buttonTrashCan.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            buttonTrashCan.Location = new Point(586, 395);
            buttonTrashCan.Name = "buttonTrashCan";
            buttonTrashCan.Size = new Size(181, 39);
            buttonTrashCan.TabIndex = 5;
            buttonTrashCan.Text = "trash can";
            buttonTrashCan.UseVisualStyleBackColor = true;
            buttonTrashCan.Click += buttonTrashCan_Click;
            // 
            // labelDrivers
            // 
            labelDrivers.AutoSize = true;
            labelDrivers.Location = new Point(15, 7);
            labelDrivers.Name = "labelDrivers";
            labelDrivers.Size = new Size(55, 20);
            labelDrivers.TabIndex = 4;
            labelDrivers.Text = "Drivers";
            // 
            // DriversComboBox
            // 
            DriversComboBox.FormattingEnabled = true;
            DriversComboBox.Location = new Point(12, 36);
            DriversComboBox.Name = "DriversComboBox";
            DriversComboBox.Size = new Size(313, 28);
            DriversComboBox.TabIndex = 3;
            DriversComboBox.SelectedIndexChanged += DriversComboBox_SelectedIndexChanged;
            // 
            // buttonBack
            // 
            buttonBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            buttonBack.Location = new Point(375, 395);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(178, 39);
            buttonBack.TabIndex = 0;
            buttonBack.Text = "Back";
            buttonBack.UseVisualStyleBackColor = true;
            buttonBack.Click += buttonBack_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(cartesianChart1);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(comboBoxDrivesGraf);
            tabPage2.Controls.Add(buttonDeleteFile);
            tabPage2.Controls.Add(buttonDeleteAllRec);
            tabPage2.Controls.Add(ListRecommendations);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(pieChart1);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1177, 486);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Graf";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label10.ForeColor = SystemColors.HotTrack;
            label10.Location = new Point(407, 107);
            label10.Name = "label10";
            label10.Size = new Size(95, 23);
            label10.TabIndex = 12;
            label10.Text = "Categories";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label9.ForeColor = SystemColors.HotTrack;
            label9.Location = new Point(9, 107);
            label9.Name = "label9";
            label9.Size = new Size(57, 23);
            label9.TabIndex = 11;
            label9.Text = "Space";
            // 
            // cartesianChart1
            // 
            cartesianChart1.AutoUpdateEnabled = true;
            cartesianChart1.ChartTheme = null;
            skDefaultLegend1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
            skDefaultLegend1.Content = null;
            skDefaultLegend1.IsValid = false;
            skDefaultLegend1.Opacity = 1F;
            padding1.Bottom = 0F;
            padding1.Left = 0F;
            padding1.Right = 0F;
            padding1.Top = 0F;
            skDefaultLegend1.Padding = padding1;
            skDefaultLegend1.RemoveOnCompleted = false;
            skDefaultLegend1.RotateTransform = 0F;
            skDefaultLegend1.X = 0F;
            skDefaultLegend1.Y = 0F;
            cartesianChart1.Legend = skDefaultLegend1;
            cartesianChart1.Location = new Point(407, 130);
            cartesianChart1.MatchAxesScreenDataRatio = false;
            cartesianChart1.Name = "cartesianChart1";
            cartesianChart1.Size = new Size(370, 350);
            cartesianChart1.TabIndex = 10;
            skDefaultTooltip1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
            skDefaultTooltip1.Content = null;
            skDefaultTooltip1.IsValid = false;
            skDefaultTooltip1.Opacity = 1F;
            padding2.Bottom = 0F;
            padding2.Left = 0F;
            padding2.Right = 0F;
            padding2.Top = 0F;
            skDefaultTooltip1.Padding = padding2;
            skDefaultTooltip1.RemoveOnCompleted = false;
            skDefaultTooltip1.RotateTransform = 0F;
            skDefaultTooltip1.Wedge = 10;
            skDefaultTooltip1.X = 0F;
            skDefaultTooltip1.Y = 0F;
            cartesianChart1.Tooltip = skDefaultTooltip1;
            cartesianChart1.TooltipFindingStrategy = LiveChartsCore.Measure.TooltipFindingStrategy.Automatic;
            cartesianChart1.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label8.ForeColor = SystemColors.HotTrack;
            label8.Location = new Point(9, 62);
            label8.Name = "label8";
            label8.Size = new Size(60, 23);
            label8.TabIndex = 9;
            label8.Text = "Drives";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = SystemColors.HotTrack;
            label7.Location = new Point(31, 61);
            label7.Name = "label7";
            label7.Size = new Size(0, 20);
            label7.TabIndex = 8;
            // 
            // comboBoxDrivesGraf
            // 
            comboBoxDrivesGraf.FormattingEnabled = true;
            comboBoxDrivesGraf.Location = new Point(75, 61);
            comboBoxDrivesGraf.Name = "comboBoxDrivesGraf";
            comboBoxDrivesGraf.Size = new Size(237, 28);
            comboBoxDrivesGraf.TabIndex = 7;
            comboBoxDrivesGraf.SelectedIndexChanged += comboBoxDrivesGraf_SelectedIndexChanged;
            // 
            // buttonDeleteFile
            // 
            buttonDeleteFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            buttonDeleteFile.ForeColor = SystemColors.HotTrack;
            buttonDeleteFile.Location = new Point(909, 404);
            buttonDeleteFile.Name = "buttonDeleteFile";
            buttonDeleteFile.Size = new Size(178, 39);
            buttonDeleteFile.TabIndex = 6;
            buttonDeleteFile.Text = "Delete file";
            buttonDeleteFile.UseVisualStyleBackColor = true;
            buttonDeleteFile.Click += buttonDeleteFile_Click;
            // 
            // buttonDeleteAllRec
            // 
            buttonDeleteAllRec.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            buttonDeleteAllRec.ForeColor = SystemColors.HotTrack;
            buttonDeleteAllRec.Location = new Point(909, 311);
            buttonDeleteAllRec.Name = "buttonDeleteAllRec";
            buttonDeleteAllRec.Size = new Size(178, 39);
            buttonDeleteAllRec.TabIndex = 5;
            buttonDeleteAllRec.Text = "Delete all ";
            buttonDeleteAllRec.UseVisualStyleBackColor = true;
            buttonDeleteAllRec.Click += buttonDeleteAllRec_Click;
            // 
            // ListRecommendations
            // 
            ListRecommendations.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            ListRecommendations.ForeColor = SystemColors.HotTrack;
            ListRecommendations.FormattingEnabled = true;
            ListRecommendations.Location = new Point(823, 43);
            ListRecommendations.Name = "ListRecommendations";
            ListRecommendations.Size = new Size(344, 244);
            ListRecommendations.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label6.ForeColor = Color.Teal;
            label6.Location = new Point(743, 15);
            label6.Name = "label6";
            label6.Size = new Size(212, 25);
            label6.TabIndex = 2;
            label6.Text = "Recommended to delete";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Imprint MT Shadow", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.HotTrack;
            label5.Location = new Point(31, 15);
            label5.Name = "label5";
            label5.Size = new Size(130, 27);
            label5.TabIndex = 1;
            label5.Text = "Information";
            // 
            // pieChart1
            // 
            pieChart1.AutoUpdateEnabled = true;
            pieChart1.ChartTheme = null;
            skDefaultLegend2.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
            skDefaultLegend2.Content = null;
            skDefaultLegend2.IsValid = false;
            skDefaultLegend2.Opacity = 1F;
            padding3.Bottom = 0F;
            padding3.Left = 0F;
            padding3.Right = 0F;
            padding3.Top = 0F;
            skDefaultLegend2.Padding = padding3;
            skDefaultLegend2.RemoveOnCompleted = false;
            skDefaultLegend2.RotateTransform = 0F;
            skDefaultLegend2.X = 0F;
            skDefaultLegend2.Y = 0F;
            pieChart1.Legend = skDefaultLegend2;
            pieChart1.Location = new Point(6, 130);
            pieChart1.Name = "pieChart1";
            pieChart1.Size = new Size(350, 350);
            pieChart1.TabIndex = 0;
            skDefaultTooltip2.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
            skDefaultTooltip2.Content = null;
            skDefaultTooltip2.IsValid = false;
            skDefaultTooltip2.Opacity = 1F;
            padding4.Bottom = 0F;
            padding4.Left = 0F;
            padding4.Right = 0F;
            padding4.Top = 0F;
            skDefaultTooltip2.Padding = padding4;
            skDefaultTooltip2.RemoveOnCompleted = false;
            skDefaultTooltip2.RotateTransform = 0F;
            skDefaultTooltip2.Wedge = 10;
            skDefaultTooltip2.X = 0F;
            skDefaultTooltip2.Y = 0F;
            pieChart1.Tooltip = skDefaultTooltip2;
            pieChart1.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.YellowGreen;
            ClientSize = new Size(1179, 515);
            Controls.Add(tabControlMyFunction);
            Name = "Form1";
            Text = "FileSystem";
            tabControlMyFunction.ResumeLayout(false);
            Work.ResumeLayout(false);
            Work.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControlMyFunction;
        private TabPage tabPage2;
        private LiveChartsCore.SkiaSharpView.WinForms.PieChart pieChart1;
        private TabPage Work;
        private Button buttonBack;
        private ComboBox DriversComboBox;
        private Button buttonTrashCan;
        private Label labelDrivers;
        private TreeView treeViewMyFolders;
        private Label label1;
        private TextBox textBoxPath;
        private Button buttonDelete;
        private ListView listViewInfo;
        private Label label2;
        private Label label3;
        private Label labelWeightFile;
        private Label label4;
        private Button buttonDeleteAllRec;
        private ListBox ListRecommendations;
        private Label label6;
        private Label label5;
        private Button buttonDeleteFile;
        private Label label8;
        private Label label7;
        private ComboBox comboBoxDrivesGraf;
        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart cartesianChart1;
        private Label label10;
        private Label label9;
    }
}
