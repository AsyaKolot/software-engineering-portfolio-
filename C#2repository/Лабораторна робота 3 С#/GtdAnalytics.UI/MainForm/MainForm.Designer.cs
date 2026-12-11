namespace GtdAnalytics.UI.MainForm
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControlMain = new TabControl();
            tabIncidents = new TabPage();
            dateTimePickerResolutionDate = new DateTimePicker();
            label11 = new Label();
            numericUpDownWounded = new NumericUpDown();
            label10 = new Label();
            numericUpDownKilled = new NumericUpDown();
            label9 = new Label();
            textBoxGroups = new TextBox();
            label8 = new Label();
            comboBoxTargetType = new ComboBox();
            label7 = new Label();
            buttonDelete = new Button();
            buttonUpdate = new Button();
            numericUpDownDay = new NumericUpDown();
            label6 = new Label();
            label5 = new Label();
            numericUpDownMonth = new NumericUpDown();
            buttonAdd = new Button();
            dataGridView1 = new DataGridView();
            buttonClean = new Button();
            buttonFind = new Button();
            label4 = new Label();
            checkBoxShortAttack = new CheckBox();
            checkBoxLongAttack = new CheckBox();
            label3 = new Label();
            numericUpDownYear = new NumericUpDown();
            label2 = new Label();
            comboBoxAttackType = new ComboBox();
            label1 = new Label();
            comboBoxCountry = new ComboBox();
            tabImport = new TabPage();
            textBoxFilePathCSV = new TextBox();
            label12 = new Label();
            tabReferences = new TabPage();
            tabPage1 = new TabPage();
            buttonBrowse = new Button();
            label13 = new Label();
            numericUpDownImportLimit = new NumericUpDown();
            checkBoxClearBeforeImport = new CheckBox();
            buttonStartImport = new Button();
            progressBarImport = new ProgressBar();
            label14 = new Label();
            richTextBoxImportLog = new RichTextBox();
            label15 = new Label();
            comboBoxDirectoryСhoice = new ComboBox();
            dataGridViewDirectory = new DataGridView();
            label16 = new Label();
            comboBoxCountryRegoin = new ComboBox();
            textBoxName = new TextBox();
            label17 = new Label();
            buttonAddDirectory = new Button();
            buttonUpdateDirectory = new Button();
            buttonDeleteDirectory = new Button();
            label18 = new Label();
            button1 = new Button();
            comboBoxAnalitStatistic = new ComboBox();
            dataGridView2 = new DataGridView();
            labelresults = new Label();
            labelKilled = new Label();
            labelWounded = new Label();
            tabControlMain.SuspendLayout();
            tabIncidents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWounded).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownKilled).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMonth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownYear).BeginInit();
            tabImport.SuspendLayout();
            tabReferences.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownImportLimit).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDirectory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabIncidents);
            tabControlMain.Controls.Add(tabImport);
            tabControlMain.Controls.Add(tabReferences);
            tabControlMain.Controls.Add(tabPage1);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Location = new Point(0, 0);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1462, 510);
            tabControlMain.TabIndex = 0;
            // 
            // tabIncidents
            // 
            tabIncidents.Controls.Add(dateTimePickerResolutionDate);
            tabIncidents.Controls.Add(label11);
            tabIncidents.Controls.Add(numericUpDownWounded);
            tabIncidents.Controls.Add(label10);
            tabIncidents.Controls.Add(numericUpDownKilled);
            tabIncidents.Controls.Add(label9);
            tabIncidents.Controls.Add(textBoxGroups);
            tabIncidents.Controls.Add(label8);
            tabIncidents.Controls.Add(comboBoxTargetType);
            tabIncidents.Controls.Add(label7);
            tabIncidents.Controls.Add(buttonDelete);
            tabIncidents.Controls.Add(buttonUpdate);
            tabIncidents.Controls.Add(numericUpDownDay);
            tabIncidents.Controls.Add(label6);
            tabIncidents.Controls.Add(label5);
            tabIncidents.Controls.Add(numericUpDownMonth);
            tabIncidents.Controls.Add(buttonAdd);
            tabIncidents.Controls.Add(dataGridView1);
            tabIncidents.Controls.Add(buttonClean);
            tabIncidents.Controls.Add(buttonFind);
            tabIncidents.Controls.Add(label4);
            tabIncidents.Controls.Add(checkBoxShortAttack);
            tabIncidents.Controls.Add(checkBoxLongAttack);
            tabIncidents.Controls.Add(label3);
            tabIncidents.Controls.Add(numericUpDownYear);
            tabIncidents.Controls.Add(label2);
            tabIncidents.Controls.Add(comboBoxAttackType);
            tabIncidents.Controls.Add(label1);
            tabIncidents.Controls.Add(comboBoxCountry);
            tabIncidents.Location = new Point(4, 29);
            tabIncidents.Name = "tabIncidents";
            tabIncidents.Padding = new Padding(3);
            tabIncidents.Size = new Size(1454, 477);
            tabIncidents.TabIndex = 0;
            tabIncidents.Text = "Інциденти безпеки";
            tabIncidents.UseVisualStyleBackColor = true;
            // 
            // dateTimePickerResolutionDate
            // 
            dateTimePickerResolutionDate.Format = DateTimePickerFormat.Short;
            dateTimePickerResolutionDate.Location = new Point(1245, 233);
            dateTimePickerResolutionDate.Name = "dateTimePickerResolutionDate";
            dateTimePickerResolutionDate.ShowCheckBox = true;
            dateTimePickerResolutionDate.ShowUpDown = true;
            dateTimePickerResolutionDate.Size = new Size(128, 27);
            dateTimePickerResolutionDate.TabIndex = 28;
  
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label11.Location = new Point(1103, 237);
            label11.Name = "label11";
            label11.Size = new Size(136, 23);
            label11.TabIndex = 27;
            label11.Text = "Resolution Date";
            // 
            // numericUpDownWounded
            // 
            numericUpDownWounded.Location = new Point(1350, 306);
            numericUpDownWounded.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDownWounded.Name = "numericUpDownWounded";
            numericUpDownWounded.Size = new Size(81, 27);
            numericUpDownWounded.TabIndex = 26;
            numericUpDownWounded.Value = new decimal(new int[] { 31, 0, 0, 0 });
     
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label10.Location = new Point(1251, 310);
            label10.Name = "label10";
            label10.Size = new Size(86, 23);
            label10.TabIndex = 25;
            label10.Text = "Wounded";
            // 
            // numericUpDownKilled
            // 
            numericUpDownKilled.Location = new Point(1164, 310);
            numericUpDownKilled.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDownKilled.Name = "numericUpDownKilled";
            numericUpDownKilled.Size = new Size(81, 27);
            numericUpDownKilled.TabIndex = 24;
            numericUpDownKilled.Value = new decimal(new int[] { 31, 0, 0, 0 });
        
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label9.Location = new Point(1103, 314);
            label9.Name = "label9";
            label9.Size = new Size(55, 23);
            label9.TabIndex = 23;
            label9.Text = "Killed";
            // 
            // textBoxGroups
            // 
            textBoxGroups.Location = new Point(1234, 135);
            textBoxGroups.Name = "textBoxGroups";
            textBoxGroups.Size = new Size(212, 27);
            textBoxGroups.TabIndex = 22;
       
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label8.Location = new Point(1116, 135);
            label8.Name = "label8";
            label8.Size = new Size(66, 23);
            label8.TabIndex = 21;
            label8.Text = "Groups";
            // 
            // comboBoxTargetType
            // 
            comboBoxTargetType.FormattingEnabled = true;
            comboBoxTargetType.Location = new Point(1234, 98);
            comboBoxTargetType.Name = "comboBoxTargetType";
            comboBoxTargetType.Size = new Size(212, 28);
            comboBoxTargetType.TabIndex = 20;
          
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label7.Location = new Point(1116, 98);
            label7.Name = "label7";
            label7.Size = new Size(105, 23);
            label7.TabIndex = 19;
            label7.Text = "Target Type";
            // 
            // buttonDelete
            // 
            buttonDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonDelete.Location = new Point(1234, 440);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(94, 29);
            buttonDelete.TabIndex = 18;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonUpdate.Location = new Point(1354, 389);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(94, 29);
            buttonUpdate.TabIndex = 17;
            buttonUpdate.Text = "Update";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // numericUpDownDay
            // 
            numericUpDownDay.Location = new Point(1395, 172);
            numericUpDownDay.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            numericUpDownDay.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownDay.Name = "numericUpDownDay";
            numericUpDownDay.Size = new Size(53, 27);
            numericUpDownDay.TabIndex = 16;
            numericUpDownDay.Value = new decimal(new int[] { 31, 0, 0, 0 });
           
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label6.Location = new Point(1350, 176);
            label6.Name = "label6";
            label6.Size = new Size(42, 23);
            label6.TabIndex = 15;
            label6.Text = "Day";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label5.Location = new Point(1227, 176);
            label5.Name = "label5";
            label5.Size = new Size(61, 23);
            label5.TabIndex = 14;
            label5.Text = "Month";
            // 
            // numericUpDownMonth
            // 
            numericUpDownMonth.Location = new Point(1290, 172);
            numericUpDownMonth.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numericUpDownMonth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownMonth.Name = "numericUpDownMonth";
            numericUpDownMonth.Size = new Size(54, 27);
            numericUpDownMonth.TabIndex = 13;
            numericUpDownMonth.Value = new decimal(new int[] { 12, 0, 0, 0 });
      
            // 
            // buttonAdd
            // 
            buttonAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonAdd.Location = new Point(1354, 440);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(94, 29);
            buttonAdd.TabIndex = 12;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(6, 6);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1091, 463);
            dataGridView1.TabIndex = 11;
            // 
            // buttonClean
            // 
            buttonClean.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonClean.Location = new Point(1116, 440);
            buttonClean.Name = "buttonClean";
            buttonClean.Size = new Size(94, 29);
            buttonClean.TabIndex = 10;
            buttonClean.Text = "Clean";
            buttonClean.UseVisualStyleBackColor = true;
            buttonClean.Click += buttonClean_Click;
            // 
            // buttonFind
            // 
            buttonFind.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonFind.Location = new Point(1116, 389);
            buttonFind.Name = "buttonFind";
            buttonFind.Size = new Size(94, 29);
            buttonFind.TabIndex = 9;
            buttonFind.Text = "Find";
            buttonFind.UseVisualStyleBackColor = true;
            buttonFind.Click += buttonFind_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label4.Location = new Point(1103, 269);
            label4.Name = "label4";
            label4.Size = new Size(135, 23);
            label4.TabIndex = 8;
            label4.Text = "Attack duration";
            // 
            // checkBoxShortAttack
            // 
            checkBoxShortAttack.AutoSize = true;
            checkBoxShortAttack.Location = new Point(1354, 268);
            checkBoxShortAttack.Name = "checkBoxShortAttack";
            checkBoxShortAttack.Size = new Size(65, 24);
            checkBoxShortAttack.TabIndex = 7;
            checkBoxShortAttack.Text = "<24h";
            checkBoxShortAttack.UseVisualStyleBackColor = true;
            checkBoxShortAttack.CheckedChanged += checkBoxShortAttack_CheckedChanged;
            // 
            // checkBoxLongAttack
            // 
            checkBoxLongAttack.AutoSize = true;
            checkBoxLongAttack.Location = new Point(1263, 268);
            checkBoxLongAttack.Name = "checkBoxLongAttack";
            checkBoxLongAttack.Size = new Size(65, 24);
            checkBoxLongAttack.TabIndex = 6;
            checkBoxLongAttack.Text = ">24h";
            checkBoxLongAttack.UseVisualStyleBackColor = true;
            checkBoxLongAttack.CheckedChanged += checkBoxLongAttack_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label3.Location = new Point(1103, 176);
            label3.Name = "label3";
            label3.Size = new Size(46, 23);
            label3.TabIndex = 5;
            label3.Text = "Year";
            // 
            // numericUpDownYear
            // 
            numericUpDownYear.Location = new Point(1154, 172);
            numericUpDownYear.Maximum = new decimal(new int[] { 2017, 0, 0, 0 });
            numericUpDownYear.Minimum = new decimal(new int[] { 1970, 0, 0, 0 });
            numericUpDownYear.Name = "numericUpDownYear";
            numericUpDownYear.Size = new Size(67, 27);
            numericUpDownYear.TabIndex = 4;
            numericUpDownYear.Value = new decimal(new int[] { 1970, 0, 0, 0 });
           
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label2.Location = new Point(1116, 55);
            label2.Name = "label2";
            label2.Size = new Size(112, 23);
            label2.TabIndex = 3;
            label2.Text = "Attack(Type)";
            // 
            // comboBoxAttackType
            // 
            comboBoxAttackType.FormattingEnabled = true;
            comboBoxAttackType.Location = new Point(1234, 50);
            comboBoxAttackType.Name = "comboBoxAttackType";
            comboBoxAttackType.Size = new Size(212, 28);
            comboBoxAttackType.TabIndex = 2;
        
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.Location = new Point(1116, 11);
            label1.Name = "label1";
            label1.Size = new Size(73, 23);
            label1.TabIndex = 1;
            label1.Text = "Country";
            // 
            // comboBoxCountry
            // 
            comboBoxCountry.FormattingEnabled = true;
            comboBoxCountry.Location = new Point(1234, 6);
            comboBoxCountry.Name = "comboBoxCountry";
            comboBoxCountry.Size = new Size(212, 28);
            comboBoxCountry.TabIndex = 0;
         
            // 
            // tabImport
            // 
            tabImport.Controls.Add(richTextBoxImportLog);
            tabImport.Controls.Add(label14);
            tabImport.Controls.Add(progressBarImport);
            tabImport.Controls.Add(buttonStartImport);
            tabImport.Controls.Add(checkBoxClearBeforeImport);
            tabImport.Controls.Add(numericUpDownImportLimit);
            tabImport.Controls.Add(label13);
            tabImport.Controls.Add(buttonBrowse);
            tabImport.Controls.Add(textBoxFilePathCSV);
            tabImport.Controls.Add(label12);
            tabImport.Location = new Point(4, 29);
            tabImport.Name = "tabImport";
            tabImport.Padding = new Padding(3);
            tabImport.Size = new Size(1454, 477);
            tabImport.TabIndex = 1;
            tabImport.Text = "Імпорт";
            tabImport.UseVisualStyleBackColor = true;
            // 
            // textBoxFilePathCSV
            // 
            textBoxFilePathCSV.Location = new Point(203, 12);
            textBoxFilePathCSV.Name = "textBoxFilePathCSV";
            textBoxFilePathCSV.ReadOnly = true;
            textBoxFilePathCSV.Size = new Size(401, 27);
            
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label12.Location = new Point(6, 13);
            label12.Name = "label12";
            label12.Size = new Size(179, 23);
            label12.TabIndex = 0;
            label12.Text = "CSV файл бази GTD:";
            // 
            // tabReferences
            // 
            tabReferences.Controls.Add(label18);
            tabReferences.Controls.Add(buttonDeleteDirectory);
            tabReferences.Controls.Add(buttonUpdateDirectory);
            tabReferences.Controls.Add(buttonAddDirectory);
            tabReferences.Controls.Add(label17);
            tabReferences.Controls.Add(textBoxName);
            tabReferences.Controls.Add(comboBoxCountryRegoin);
            tabReferences.Controls.Add(label16);
            tabReferences.Controls.Add(dataGridViewDirectory);
            tabReferences.Controls.Add(comboBoxDirectoryСhoice);
            tabReferences.Controls.Add(label15);
            tabReferences.Location = new Point(4, 29);
            tabReferences.Name = "tabReferences";
            tabReferences.Size = new Size(1454, 477);
            tabReferences.TabIndex = 2;
            tabReferences.Text = "Довідники";
            tabReferences.UseVisualStyleBackColor = true;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(labelWounded);
            tabPage1.Controls.Add(labelKilled);
            tabPage1.Controls.Add(labelresults);
            tabPage1.Controls.Add(dataGridView2);
            tabPage1.Controls.Add(comboBoxAnalitStatistic);
            tabPage1.Controls.Add(button1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Size = new Size(1454, 477);
            tabPage1.TabIndex = 3;
            tabPage1.Text = "Аналітика та статистика";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // buttonBrowse
            // 
            buttonBrowse.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            buttonBrowse.Location = new Point(626, 10);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Size = new Size(94, 29);
            buttonBrowse.TabIndex = 2;
            buttonBrowse.Text = "Browse...";
            buttonBrowse.UseVisualStyleBackColor = true;
            buttonBrowse.Click += buttonBrowse_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label13.Location = new Point(6, 61);
            label13.Name = "label13";
            label13.Size = new Size(131, 23);
            label13.TabIndex = 3;
            label13.Text = "Ліміт записів:";
            // 
            // numericUpDownImportLimit
            // 
            numericUpDownImportLimit.Location = new Point(164, 57);
            numericUpDownImportLimit.Maximum = new decimal(new int[] { 200000, 0, 0, 0 });
            numericUpDownImportLimit.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            numericUpDownImportLimit.Name = "numericUpDownImportLimit";
            numericUpDownImportLimit.Size = new Size(150, 27);
            numericUpDownImportLimit.TabIndex = 4;
            numericUpDownImportLimit.Value = new decimal(new int[] { 5000, 0, 0, 0 });
  
            // 
            // checkBoxClearBeforeImport
            // 
            checkBoxClearBeforeImport.AutoSize = true;
            checkBoxClearBeforeImport.Location = new Point(342, 58);
            checkBoxClearBeforeImport.Name = "checkBoxClearBeforeImport";
            checkBoxClearBeforeImport.Size = new Size(186, 24);
            checkBoxClearBeforeImport.TabIndex = 5;
            checkBoxClearBeforeImport.Text = "Clear DB before import";
            checkBoxClearBeforeImport.UseVisualStyleBackColor = true;
            
            // 
            // buttonStartImport
            // 
            buttonStartImport.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            buttonStartImport.Location = new Point(8, 167);
            buttonStartImport.Name = "buttonStartImport";
            buttonStartImport.Size = new Size(145, 29);
            buttonStartImport.TabIndex = 6;
            buttonStartImport.Text = "Start Import";
            buttonStartImport.UseVisualStyleBackColor = true;
            buttonStartImport.Click += buttonStartImport_Click;
            // 
            // progressBarImport
            // 
            progressBarImport.Location = new Point(6, 114);
            progressBarImport.Name = "progressBarImport";
            progressBarImport.Size = new Size(598, 29);
            progressBarImport.TabIndex = 7;
       
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label14.Location = new Point(747, 13);
            label14.Name = "label14";
            label14.Size = new Size(102, 23);
            label14.TabIndex = 8;
            label14.Text = "Import Log:";
            // 
            // richTextBoxImportLog
            // 
            richTextBoxImportLog.Location = new Point(880, 23);
            richTextBoxImportLog.Name = "richTextBoxImportLog";
            richTextBoxImportLog.ReadOnly = true;
            richTextBoxImportLog.Size = new Size(538, 446);
            richTextBoxImportLog.TabIndex = 9;
            richTextBoxImportLog.Text = "";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label15.Location = new Point(8, 11);
            label15.Name = "label15";
            label15.Size = new Size(144, 23);
            label15.TabIndex = 0;
            label15.Text = "Вибір довідника";
            // 
            // comboBoxDirectoryСhoice
            // 
            comboBoxDirectoryСhoice.FormattingEnabled = true;
            comboBoxDirectoryСhoice.Items.AddRange(new object[] { "Countries", "Regions", "AttackTypes", "TargetTypes", "PerpetratorGroups" });
            comboBoxDirectoryСhoice.Location = new Point(173, 10);
            comboBoxDirectoryСhoice.Name = "comboBoxDirectoryСhoice";
            comboBoxDirectoryСhoice.Size = new Size(279, 28);
            comboBoxDirectoryСhoice.TabIndex = 1;
            comboBoxDirectoryСhoice.SelectedIndexChanged += comboBoxDirectoryСhoice_SelectedIndexChanged;
            // 
            // dataGridViewDirectory
            // 
            dataGridViewDirectory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDirectory.Location = new Point(756, 10);
            dataGridViewDirectory.Name = "dataGridViewDirectory";
            dataGridViewDirectory.RowHeadersWidth = 51;
            dataGridViewDirectory.Size = new Size(664, 458);
            dataGridViewDirectory.TabIndex = 2;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label16.Location = new Point(605, 15);
            label16.Name = "label16";
            label16.Size = new Size(133, 23);
            label16.TabIndex = 3;
            label16.Text = "Cписок записів";
            // 
            // comboBoxCountryRegoin
            // 
            comboBoxCountryRegoin.FormattingEnabled = true;
            comboBoxCountryRegoin.Location = new Point(432, 57);
            comboBoxCountryRegoin.Name = "comboBoxCountryRegoin";
            comboBoxCountryRegoin.Size = new Size(225, 28);
            comboBoxCountryRegoin.TabIndex = 4;
           
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(79, 57);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(196, 27);
            textBoxName.TabIndex = 5;
      
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label17.Location = new Point(290, 61);
            label17.Name = "label17";
            label17.Size = new Size(136, 23);
            label17.TabIndex = 6;
            label17.Text = "Country/Region";
            // 
            // buttonAddDirectory
            // 
            buttonAddDirectory.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            buttonAddDirectory.Location = new Point(31, 142);
            buttonAddDirectory.Name = "buttonAddDirectory";
            buttonAddDirectory.Size = new Size(94, 29);
            buttonAddDirectory.TabIndex = 7;
            buttonAddDirectory.Text = "Add";
            buttonAddDirectory.UseVisualStyleBackColor = true;
            buttonAddDirectory.Click += buttonAddDirectory_Click;
            // 
            // buttonUpdateDirectory
            // 
            buttonUpdateDirectory.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            buttonUpdateDirectory.Location = new Point(145, 142);
            buttonUpdateDirectory.Name = "buttonUpdateDirectory";
            buttonUpdateDirectory.Size = new Size(94, 29);
            buttonUpdateDirectory.TabIndex = 8;
            buttonUpdateDirectory.Text = "Update";
            buttonUpdateDirectory.UseVisualStyleBackColor = true;
            buttonUpdateDirectory.Click += buttonUpdateDirectory_Click;
            // 
            // buttonDeleteDirectory
            // 
            buttonDeleteDirectory.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            buttonDeleteDirectory.Location = new Point(260, 142);
            buttonDeleteDirectory.Name = "buttonDeleteDirectory";
            buttonDeleteDirectory.Size = new Size(94, 29);
            buttonDeleteDirectory.TabIndex = 9;
            buttonDeleteDirectory.Text = "Delete";
            buttonDeleteDirectory.UseVisualStyleBackColor = true;
            buttonDeleteDirectory.Click += buttonDeleteDirectory_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label18.Location = new Point(8, 57);
            label18.Name = "label18";
            label18.Size = new Size(60, 23);
            label18.TabIndex = 10;
            label18.Text = "Назва";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            button1.Location = new Point(8, 16);
            button1.Name = "button1";
            button1.Size = new Size(108, 29);
            button1.TabIndex = 0;
            button1.Text = "Показати";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comboBoxAnalitStatistic
            // 
            comboBoxAnalitStatistic.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxAnalitStatistic.FormattingEnabled = true;
            comboBoxAnalitStatistic.Items.AddRange(new object[] { "ТОП-10 країн ", "Активність угрупувань", "Динаміка по роках", "Незакриті тривалі події" });
            comboBoxAnalitStatistic.Location = new Point(158, 21);
            comboBoxAnalitStatistic.Name = "comboBoxAnalitStatistic";
            comboBoxAnalitStatistic.Size = new Size(299, 28);
            comboBoxAnalitStatistic.TabIndex = 1;
      
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(605, 3);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(817, 466);
            dataGridView2.TabIndex = 2;
            // 
            // labelresults
            // 
            labelresults.AutoSize = true;
            labelresults.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            labelresults.Location = new Point(8, 127);
            labelresults.Name = "labelresults";
            labelresults.Size = new Size(87, 23);
            labelresults.TabIndex = 3;
            labelresults.Text = "Підсумки";
         
            // 
            // labelKilled
            // 
            labelKilled.AutoSize = true;
            labelKilled.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            labelKilled.Location = new Point(8, 169);
            labelKilled.Name = "labelKilled";
            labelKilled.Size = new Size(73, 23);
            labelKilled.TabIndex = 4;
            labelKilled.Text = "Загиблі";
        
            // 
            // labelWounded
            // 
            labelWounded.AutoSize = true;
            labelWounded.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            labelWounded.Location = new Point(8, 213);
            labelWounded.Name = "labelWounded";
            labelWounded.Size = new Size(92, 23);
            labelWounded.TabIndex = 5;
            labelWounded.Text = "Поранені ";
          
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 64, 0);
            ClientSize = new Size(1462, 510);
            Controls.Add(tabControlMain);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GTD Analytics";
            tabControlMain.ResumeLayout(false);
            tabIncidents.ResumeLayout(false);
            tabIncidents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWounded).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownKilled).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMonth).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownYear).EndInit();
            tabImport.ResumeLayout(false);
            tabImport.PerformLayout();
            tabReferences.ResumeLayout(false);
            tabReferences.PerformLayout();
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownImportLimit).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDirectory).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControlMain;
        private TabPage tabIncidents;
        private TabPage tabImport;
        private TabPage tabReferences;
        private Label label3;
        private NumericUpDown numericUpDownYear;
        private Label label2;
        private ComboBox comboBoxAttackType;
        private Label label1;
        private ComboBox comboBoxCountry;
        private Button buttonFind;
        private Label label4;
        private CheckBox checkBoxShortAttack;
        private CheckBox checkBoxLongAttack;
        private Button buttonClean;
        private DataGridView dataGridView1;
        private Button buttonAdd;
        private TabPage tabPage1;
        private NumericUpDown numericUpDownDay;
        private Label label6;
        private Label label5;
        private NumericUpDown numericUpDownMonth;
        private Button buttonDelete;
        private Button buttonUpdate;
        private ComboBox comboBoxTargetType;
        private Label label7;
        private TextBox textBoxGroups;
        private Label label8;
        private NumericUpDown numericUpDownKilled;
        private Label label9;
        private NumericUpDown numericUpDownWounded;
        private Label label10;
        private Label label11;
        private DateTimePicker dateTimePickerResolutionDate;
        private Label label12;
        private TextBox textBoxFilePathCSV;
        private Label label13;
        private Button buttonBrowse;
        private Button buttonStartImport;
        private CheckBox checkBoxClearBeforeImport;
        private NumericUpDown numericUpDownImportLimit;
        private RichTextBox richTextBoxImportLog;
        private Label label14;
        private ProgressBar progressBarImport;
        private Label label15;
        private ComboBox comboBoxDirectoryСhoice;
        private DataGridView dataGridViewDirectory;
        private Label label17;
        private TextBox textBoxName;
        private ComboBox comboBoxCountryRegoin;
        private Label label16;
        private Button buttonAddDirectory;
        private Button buttonDeleteDirectory;
        private Button buttonUpdateDirectory;
        private Label label18;
        private ComboBox comboBoxAnalitStatistic;
        private Button button1;
        private Label labelWounded;
        private Label labelKilled;
        private Label labelresults;
        private DataGridView dataGridView2;
    }
}