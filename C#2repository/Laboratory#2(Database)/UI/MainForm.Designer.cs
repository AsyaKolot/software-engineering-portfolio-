namespace UI
{
    partial class MainForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panel1 = new Panel();
            label1 = new Label();
            btnRefreshAll = new Button();
            tabControlMain = new TabControl();
            tabPage1 = new TabPage();
            btnBookingDelete = new Button();
            btnBookingSave = new Button();
            btnBookingNew = new Button();
            txtSpecialRequests = new TextBox();
            cmbBookingStatus = new ComboBox();
            numPrepayment = new NumericUpDown();
            dtCheckOut = new DateTimePicker();
            dtCheckIn = new DateTimePicker();
            cmbBookingGuest = new ComboBox();
            cmbBookingCabin = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            gridBookings = new DataGridView();
            tabPage2 = new TabPage();
            txtCabinInventory = new RichTextBox();
            label18 = new Label();
            btnCabinDelete = new Button();
            btnCabinSave = new Button();
            btnCabinNew = new Button();
            cmbCabinStatus = new ComboBox();
            numCabinPrice = new NumericUpDown();
            numCabinCapacity = new NumericUpDown();
            txtCabinName = new TextBox();
            txtCabinCode = new TextBox();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            gridCabins = new DataGridView();
            tabPage3 = new TabPage();
            txtGuestDoc = new TextBox();
            txtGuestPhone = new TextBox();
            txtGuestName = new TextBox();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            btnGuestNew = new Button();
            btnGuestSave = new Button();
            btnGuestDelete = new Button();
            gridGuests = new DataGridView();
            tabPage4 = new TabPage();
            btnLinqTasks = new Button();
            gridLinqResults = new DataGridView();
            lblLinqInfo = new Label();
            button2 = new Button();
            button1 = new Button();
            tabPage5 = new TabPage();
            cmbStaffStatus = new ComboBox();
            cmbStaffShift = new ComboBox();
            cmbStaffRole = new ComboBox();
            txtStaffName = new TextBox();
            label21 = new Label();
            label20 = new Label();
            label19 = new Label();
            btnStaffDelete = new Button();
            btnStaffSave = new Button();
            btnStaffNew = new Button();
            label17 = new Label();
            gridStaff = new DataGridView();
            tabPage6 = new TabPage();
            numServicePrice = new NumericUpDown();
            txtServiceName = new TextBox();
            cmbServiceBooking = new ComboBox();
            label24 = new Label();
            label23 = new Label();
            label22 = new Label();
            btnServiceDelete = new Button();
            btnServiceReturn = new Button();
            btnServiceAdd = new Button();
            gridServices = new DataGridView();
            panel1.SuspendLayout();
            tabControlMain.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPrepayment).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridBookings).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCabinPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCabinCapacity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridCabins).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridGuests).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridLinqResults).BeginInit();
            tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridStaff).BeginInit();
            tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numServicePrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridServices).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Teal;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnRefreshAll);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1182, 55);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(324, 9);
            label1.Name = "label1";
            label1.Size = new Size(482, 31);
            label1.TabIndex = 0;
            label1.Text = "Система управління базою відпочинку";
            // 
            // btnRefreshAll
            // 
            btnRefreshAll.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnRefreshAll.ForeColor = Color.FromArgb(0, 64, 0);
            btnRefreshAll.Location = new Point(983, 10);
            btnRefreshAll.Name = "btnRefreshAll";
            btnRefreshAll.Size = new Size(187, 35);
            btnRefreshAll.TabIndex = 1;
            btnRefreshAll.Text = "Оновити дані з БД";
            btnRefreshAll.UseVisualStyleBackColor = true;
            btnRefreshAll.Click += btnRefreshAll_Click;
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabPage1);
            tabControlMain.Controls.Add(tabPage2);
            tabControlMain.Controls.Add(tabPage3);
            tabControlMain.Controls.Add(tabPage4);
            tabControlMain.Controls.Add(tabPage5);
            tabControlMain.Controls.Add(tabPage6);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            tabControlMain.Location = new Point(0, 55);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1182, 618);
            tabControlMain.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnBookingDelete);
            tabPage1.Controls.Add(btnBookingSave);
            tabPage1.Controls.Add(btnBookingNew);
            tabPage1.Controls.Add(txtSpecialRequests);
            tabPage1.Controls.Add(cmbBookingStatus);
            tabPage1.Controls.Add(numPrepayment);
            tabPage1.Controls.Add(dtCheckOut);
            tabPage1.Controls.Add(dtCheckIn);
            tabPage1.Controls.Add(cmbBookingGuest);
            tabPage1.Controls.Add(cmbBookingCabin);
            tabPage1.Controls.Add(label8);
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(gridBookings);
            tabPage1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            tabPage1.ForeColor = Color.Ivory;
            tabPage1.Location = new Point(4, 32);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1174, 582);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Бронювання";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnBookingDelete
            // 
            btnBookingDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnBookingDelete.ForeColor = Color.FromArgb(0, 64, 0);
            btnBookingDelete.Location = new Point(771, 411);
            btnBookingDelete.Name = "btnBookingDelete";
            btnBookingDelete.Size = new Size(143, 35);
            btnBookingDelete.TabIndex = 16;
            btnBookingDelete.Text = "Видалити";
            btnBookingDelete.UseVisualStyleBackColor = true;
            // 
            // btnBookingSave
            // 
            btnBookingSave.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnBookingSave.ForeColor = Color.FromArgb(0, 64, 0);
            btnBookingSave.Location = new Point(770, 370);
            btnBookingSave.Name = "btnBookingSave";
            btnBookingSave.Size = new Size(144, 35);
            btnBookingSave.TabIndex = 15;
            btnBookingSave.Text = "Зберегти";
            btnBookingSave.UseVisualStyleBackColor = true;
            // 
            // btnBookingNew
            // 
            btnBookingNew.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnBookingNew.ForeColor = Color.FromArgb(0, 64, 0);
            btnBookingNew.Location = new Point(770, 329);
            btnBookingNew.Name = "btnBookingNew";
            btnBookingNew.Size = new Size(144, 35);
            btnBookingNew.TabIndex = 2;
            btnBookingNew.Text = "Новий";
            btnBookingNew.UseVisualStyleBackColor = true;
            btnBookingNew.Click += btnBookingNew_Click;
            // 
            // txtSpecialRequests
            // 
            txtSpecialRequests.Location = new Point(895, 256);
            txtSpecialRequests.Name = "txtSpecialRequests";
            txtSpecialRequests.Size = new Size(212, 30);
            txtSpecialRequests.TabIndex = 14;
            txtSpecialRequests.TextChanged += txtSpecialRequests_TextChanged;
            // 
            // cmbBookingStatus
            // 
            cmbBookingStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBookingStatus.DropDownWidth = 350;
            cmbBookingStatus.FormattingEnabled = true;
            cmbBookingStatus.Location = new Point(895, 217);
            cmbBookingStatus.Name = "cmbBookingStatus";
            cmbBookingStatus.Size = new Size(212, 31);
            cmbBookingStatus.TabIndex = 13;
            cmbBookingStatus.SelectedIndexChanged += cmbBookingStatus_SelectedIndexChanged;
            // 
            // numPrepayment
            // 
            numPrepayment.Location = new Point(967, 176);
            numPrepayment.Maximum = new decimal(new int[] { 500000, 0, 0, 0 });
            numPrepayment.Name = "numPrepayment";
            numPrepayment.Size = new Size(150, 30);
            numPrepayment.TabIndex = 12;
            numPrepayment.ValueChanged += numPrepayment_ValueChanged;
            // 
            // dtCheckOut
            // 
            dtCheckOut.Format = DateTimePickerFormat.Short;
            dtCheckOut.Location = new Point(895, 124);
            dtCheckOut.Name = "dtCheckOut";
            dtCheckOut.Size = new Size(212, 30);
            dtCheckOut.TabIndex = 11;
            dtCheckOut.ValueChanged += dtCheckOut_ValueChanged;
            // 
            // dtCheckIn
            // 
            dtCheckIn.Format = DateTimePickerFormat.Short;
            dtCheckIn.Location = new Point(895, 90);
            dtCheckIn.Name = "dtCheckIn";
            dtCheckIn.Size = new Size(212, 30);
            dtCheckIn.TabIndex = 10;
            dtCheckIn.ValueChanged += dtCheckIn_ValueChanged;
            // 
            // cmbBookingGuest
            // 
            cmbBookingGuest.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBookingGuest.DropDownWidth = 350;
            cmbBookingGuest.FormattingEnabled = true;
            cmbBookingGuest.Location = new Point(895, 45);
            cmbBookingGuest.Name = "cmbBookingGuest";
            cmbBookingGuest.Size = new Size(212, 31);
            cmbBookingGuest.TabIndex = 9;
            cmbBookingGuest.SelectedIndexChanged += cmbBookingGuest_SelectedIndexChanged;
            // 
            // cmbBookingCabin
            // 
            cmbBookingCabin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBookingCabin.DropDownWidth = 350;
            cmbBookingCabin.FormattingEnabled = true;
            cmbBookingCabin.Location = new Point(895, 6);
            cmbBookingCabin.Name = "cmbBookingCabin";
            cmbBookingCabin.Size = new Size(212, 31);
            cmbBookingCabin.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.FromArgb(0, 64, 0);
            label8.Location = new Point(806, 225);
            label8.Name = "label8";
            label8.Size = new Size(83, 23);
            label8.TabIndex = 7;
            label8.Text = "Статус:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.FromArgb(0, 64, 0);
            label7.Location = new Point(770, 131);
            label7.Name = "label7";
            label7.Size = new Size(119, 23);
            label7.TabIndex = 6;
            label7.Text = "Дата виїзду:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(0, 64, 0);
            label6.Location = new Point(771, 178);
            label6.Name = "label6";
            label6.Size = new Size(176, 23);
            label6.TabIndex = 5;
            label6.Text = "Передоплата (грн):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(0, 64, 0);
            label5.Location = new Point(770, 263);
            label5.Name = "label5";
            label5.Size = new Size(119, 23);
            label5.TabIndex = 4;
            label5.Text = "Спецзапити:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(0, 64, 0);
            label4.Location = new Point(771, 97);
            label4.Name = "label4";
            label4.Size = new Size(118, 23);
            label4.TabIndex = 3;
            label4.Text = "Дата заїзду:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(0, 64, 0);
            label3.Location = new Point(828, 53);
            label3.Name = "label3";
            label3.Size = new Size(61, 23);
            label3.TabIndex = 2;
            label3.Text = "Гість:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(0, 64, 0);
            label2.Location = new Point(785, 14);
            label2.Name = "label2";
            label2.Size = new Size(104, 23);
            label2.TabIndex = 1;
            label2.Text = "Будиночок:";
            // 
            // gridBookings
            // 
            gridBookings.AllowUserToAddRows = false;
            gridBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridBookings.BackgroundColor = Color.FromArgb(192, 255, 255);
            gridBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.Ivory;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            gridBookings.DefaultCellStyle = dataGridViewCellStyle1;
            gridBookings.Location = new Point(10, 10);
            gridBookings.MultiSelect = false;
            gridBookings.Name = "gridBookings";
            gridBookings.ReadOnly = true;
            gridBookings.RowHeadersWidth = 51;
            gridBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridBookings.Size = new Size(750, 560);
            gridBookings.TabIndex = 0;
            gridBookings.CellContentClick += gridBookings_CellContentClick;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(txtCabinInventory);
            tabPage2.Controls.Add(label18);
            tabPage2.Controls.Add(btnCabinDelete);
            tabPage2.Controls.Add(btnCabinSave);
            tabPage2.Controls.Add(btnCabinNew);
            tabPage2.Controls.Add(cmbCabinStatus);
            tabPage2.Controls.Add(numCabinPrice);
            tabPage2.Controls.Add(numCabinCapacity);
            tabPage2.Controls.Add(txtCabinName);
            tabPage2.Controls.Add(txtCabinCode);
            tabPage2.Controls.Add(label13);
            tabPage2.Controls.Add(label12);
            tabPage2.Controls.Add(label11);
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(gridCabins);
            tabPage2.Location = new Point(4, 32);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1174, 582);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Будиночки";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtCabinInventory
            // 
            txtCabinInventory.Location = new Point(766, 334);
            txtCabinInventory.Name = "txtCabinInventory";
            txtCabinInventory.ScrollBars = RichTextBoxScrollBars.Vertical;
            txtCabinInventory.Size = new Size(402, 236);
            txtCabinInventory.TabIndex = 14;
            txtCabinInventory.Text = "";
            txtCabinInventory.TextChanged += txtCabinInventory_TextChanged;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label18.ForeColor = Color.FromArgb(0, 64, 0);
            label18.Location = new Point(766, 296);
            label18.Name = "label18";
            label18.Size = new Size(254, 23);
            label18.TabIndex = 13;
            label18.Text = "Карта будиночка (інвентар)";
            // 
            // btnCabinDelete
            // 
            btnCabinDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnCabinDelete.ForeColor = Color.FromArgb(0, 64, 0);
            btnCabinDelete.Location = new Point(1045, 237);
            btnCabinDelete.Name = "btnCabinDelete";
            btnCabinDelete.Size = new Size(121, 35);
            btnCabinDelete.TabIndex = 12;
            btnCabinDelete.Text = "Видалити";
            btnCabinDelete.UseVisualStyleBackColor = true;
            btnCabinDelete.Click += btnCabinDelete_Click;
            // 
            // btnCabinSave
            // 
            btnCabinSave.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnCabinSave.ForeColor = Color.FromArgb(0, 64, 0);
            btnCabinSave.Location = new Point(908, 237);
            btnCabinSave.Name = "btnCabinSave";
            btnCabinSave.Size = new Size(122, 35);
            btnCabinSave.TabIndex = 11;
            btnCabinSave.Text = "Зберегти";
            btnCabinSave.UseVisualStyleBackColor = true;
            btnCabinSave.Click += btnCabinSave_Click;
            // 
            // btnCabinNew
            // 
            btnCabinNew.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnCabinNew.ForeColor = Color.FromArgb(0, 64, 0);
            btnCabinNew.Location = new Point(766, 237);
            btnCabinNew.Name = "btnCabinNew";
            btnCabinNew.Size = new Size(120, 35);
            btnCabinNew.TabIndex = 2;
            btnCabinNew.Text = "Новий";
            btnCabinNew.UseVisualStyleBackColor = true;
            btnCabinNew.Click += btnCabinNew_Click;
            // 
            // cmbCabinStatus
            // 
            cmbCabinStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCabinStatus.FormattingEnabled = true;
            cmbCabinStatus.Items.AddRange(new object[] { "Вільний", "Зайнятий", "Прибирання", "Сушіння сауни" });
            cmbCabinStatus.Location = new Point(971, 183);
            cmbCabinStatus.Name = "cmbCabinStatus";
            cmbCabinStatus.Size = new Size(161, 31);
            cmbCabinStatus.TabIndex = 10;
            cmbCabinStatus.SelectedIndexChanged += cmbCabinStatus_SelectedIndexChanged;
            // 
            // numCabinPrice
            // 
            numCabinPrice.Location = new Point(971, 138);
            numCabinPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numCabinPrice.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            numCabinPrice.Name = "numCabinPrice";
            numCabinPrice.Size = new Size(161, 30);
            numCabinPrice.TabIndex = 9;
            numCabinPrice.Value = new decimal(new int[] { 100, 0, 0, 0 });
            numCabinPrice.ValueChanged += numCabinPrice_ValueChanged;
            // 
            // numCabinCapacity
            // 
            numCabinCapacity.Location = new Point(971, 96);
            numCabinCapacity.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numCabinCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCabinCapacity.Name = "numCabinCapacity";
            numCabinCapacity.Size = new Size(161, 30);
            numCabinCapacity.TabIndex = 8;
            numCabinCapacity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numCabinCapacity.ValueChanged += numCabinCapacity_ValueChanged;
            // 
            // txtCabinName
            // 
            txtCabinName.Location = new Point(971, 54);
            txtCabinName.Name = "txtCabinName";
            txtCabinName.Size = new Size(161, 30);
            txtCabinName.TabIndex = 7;
            txtCabinName.TextChanged += txtCabinName_TextChanged;
            // 
            // txtCabinCode
            // 
            txtCabinCode.Location = new Point(971, 21);
            txtCabinCode.Name = "txtCabinCode";
            txtCabinCode.Size = new Size(161, 30);
            txtCabinCode.TabIndex = 6;
            txtCabinCode.TextChanged += txtCabinCode_TextChanged;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label13.ForeColor = Color.FromArgb(0, 64, 0);
            label13.Location = new Point(802, 183);
            label13.Name = "label13";
            label13.Size = new Size(136, 23);
            label13.TabIndex = 5;
            label13.Text = "Стан операції:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label12.ForeColor = Color.FromArgb(0, 64, 0);
            label12.Location = new Point(802, 142);
            label12.Name = "label12";
            label12.Size = new Size(152, 23);
            label12.TabIndex = 4;
            label12.Text = "Ціна за ніч (грн):";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label11.ForeColor = Color.FromArgb(0, 64, 0);
            label11.Location = new Point(802, 100);
            label11.Name = "label11";
            label11.Size = new Size(154, 23);
            label11.TabIndex = 3;
            label11.Text = "Місткість (осіб):";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label10.ForeColor = Color.FromArgb(0, 64, 0);
            label10.Location = new Point(802, 64);
            label10.Name = "label10";
            label10.Size = new Size(158, 23);
            label10.TabIndex = 2;
            label10.Text = "Назва будиночка:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label9.ForeColor = Color.FromArgb(0, 64, 0);
            label9.Location = new Point(802, 27);
            label9.Name = "label9";
            label9.Size = new Size(139, 23);
            label9.TabIndex = 1;
            label9.Text = "Код будиночка:";
            // 
            // gridCabins
            // 
            gridCabins.AllowUserToAddRows = false;
            gridCabins.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCabins.BackgroundColor = Color.FromArgb(192, 255, 255);
            gridCabins.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridCabins.Location = new Point(10, 10);
            gridCabins.MultiSelect = false;
            gridCabins.Name = "gridCabins";
            gridCabins.ReadOnly = true;
            gridCabins.RowHeadersWidth = 51;
            gridCabins.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCabins.Size = new Size(750, 560);
            gridCabins.TabIndex = 0;
            gridCabins.CellContentClick += gridCabins_CellContentClick;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(txtGuestDoc);
            tabPage3.Controls.Add(txtGuestPhone);
            tabPage3.Controls.Add(txtGuestName);
            tabPage3.Controls.Add(label16);
            tabPage3.Controls.Add(label15);
            tabPage3.Controls.Add(label14);
            tabPage3.Controls.Add(btnGuestNew);
            tabPage3.Controls.Add(btnGuestSave);
            tabPage3.Controls.Add(btnGuestDelete);
            tabPage3.Controls.Add(gridGuests);
            tabPage3.Location = new Point(4, 32);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(1174, 582);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Гості";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // txtGuestDoc
            // 
            txtGuestDoc.Location = new Point(897, 134);
            txtGuestDoc.Name = "txtGuestDoc";
            txtGuestDoc.Size = new Size(193, 30);
            txtGuestDoc.TabIndex = 10;
            txtGuestDoc.TextChanged += txtGuestDoc_TextChanged;
            // 
            // txtGuestPhone
            // 
            txtGuestPhone.Location = new Point(956, 94);
            txtGuestPhone.Name = "txtGuestPhone";
            txtGuestPhone.Size = new Size(193, 30);
            txtGuestPhone.TabIndex = 9;
            txtGuestPhone.TextChanged += txtGuestPhone_TextChanged;
            // 
            // txtGuestName
            // 
            txtGuestName.Location = new Point(909, 52);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.Size = new Size(240, 30);
            txtGuestName.TabIndex = 8;
            txtGuestName.TextChanged += txtGuestName_TextChanged;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.ForeColor = Color.FromArgb(0, 64, 0);
            label16.Location = new Point(788, 137);
            label16.Name = "label16";
            label16.Size = new Size(103, 23);
            label16.TabIndex = 7;
            label16.Text = "Документ:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.ForeColor = Color.FromArgb(0, 64, 0);
            label15.Location = new Point(788, 97);
            label15.Name = "label15";
            label15.Size = new Size(162, 23);
            label15.TabIndex = 6;
            label15.Text = "Номер телефону:";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.ForeColor = Color.FromArgb(0, 64, 0);
            label14.Location = new Point(788, 55);
            label14.Name = "label14";
            label14.Size = new Size(100, 23);
            label14.TabIndex = 5;
            label14.Text = "ПІБ гостя:";
            // 
            // btnGuestNew
            // 
            btnGuestNew.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnGuestNew.ForeColor = Color.FromArgb(0, 64, 0);
            btnGuestNew.Location = new Point(788, 190);
            btnGuestNew.Name = "btnGuestNew";
            btnGuestNew.Size = new Size(138, 35);
            btnGuestNew.TabIndex = 4;
            btnGuestNew.Text = "Новий";
            btnGuestNew.UseVisualStyleBackColor = true;
            btnGuestNew.Click += btnGuestNew_Click;
            // 
            // btnGuestSave
            // 
            btnGuestSave.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnGuestSave.ForeColor = Color.FromArgb(0, 64, 0);
            btnGuestSave.Location = new Point(788, 241);
            btnGuestSave.Name = "btnGuestSave";
            btnGuestSave.Size = new Size(138, 35);
            btnGuestSave.TabIndex = 3;
            btnGuestSave.Text = "Зберегти";
            btnGuestSave.UseVisualStyleBackColor = true;
            btnGuestSave.Click += btnGuestSave_Click;
            // 
            // btnGuestDelete
            // 
            btnGuestDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnGuestDelete.ForeColor = Color.FromArgb(0, 64, 0);
            btnGuestDelete.Location = new Point(788, 292);
            btnGuestDelete.Name = "btnGuestDelete";
            btnGuestDelete.Size = new Size(138, 35);
            btnGuestDelete.TabIndex = 2;
            btnGuestDelete.Text = "Видалити";
            btnGuestDelete.UseVisualStyleBackColor = true;
            btnGuestDelete.Click += btnGuestDelete_Click;
            // 
            // gridGuests
            // 
            gridGuests.BackgroundColor = Color.FromArgb(192, 255, 255);
            gridGuests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridGuests.Location = new Point(10, 10);
            gridGuests.Name = "gridGuests";
            gridGuests.RowHeadersWidth = 51;
            gridGuests.Size = new Size(750, 560);
            gridGuests.TabIndex = 0;
            gridGuests.CellContentClick += gridGuests_CellContentClick;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(btnLinqTasks);
            tabPage4.Controls.Add(gridLinqResults);
            tabPage4.Controls.Add(lblLinqInfo);
            tabPage4.Controls.Add(button2);
            tabPage4.Controls.Add(button1);
            tabPage4.Location = new Point(4, 32);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(1174, 582);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "LINQ-вибірки та контроль";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // btnLinqTasks
            // 
            btnLinqTasks.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnLinqTasks.ForeColor = Color.FromArgb(0, 64, 0);
            btnLinqTasks.Location = new Point(682, 54);
            btnLinqTasks.Name = "btnLinqTasks";
            btnLinqTasks.Size = new Size(265, 36);
            btnLinqTasks.TabIndex = 6;
            btnLinqTasks.Text = "Завдання персоналу ";
            btnLinqTasks.UseVisualStyleBackColor = true;
            btnLinqTasks.Click += btnLinqTasks_Click;
            // 
            // gridLinqResults
            // 
            gridLinqResults.AllowUserToAddRows = false;
            gridLinqResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridLinqResults.BackgroundColor = Color.FromArgb(192, 255, 255);
            gridLinqResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridLinqResults.Location = new Point(8, 112);
            gridLinqResults.Name = "gridLinqResults";
            gridLinqResults.ReadOnly = true;
            gridLinqResults.RowHeadersWidth = 51;
            gridLinqResults.Size = new Size(1150, 510);
            gridLinqResults.TabIndex = 5;
            gridLinqResults.CellContentClick += gridLinqResults_CellContentClick;
            // 
            // lblLinqInfo
            // 
            lblLinqInfo.AutoSize = true;
            lblLinqInfo.ForeColor = Color.FromArgb(0, 64, 0);
            lblLinqInfo.Location = new Point(3, 16);
            lblLinqInfo.Name = "lblLinqInfo";
            lblLinqInfo.Size = new Size(410, 23);
            lblLinqInfo.TabIndex = 4;
            lblLinqInfo.Text = "Натисніть кнопку для виконання LINQ-запиту";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            button2.ForeColor = Color.FromArgb(0, 64, 0);
            button2.Location = new Point(401, 54);
            button2.Name = "button2";
            button2.Size = new Size(265, 36);
            button2.TabIndex = 3;
            button2.Text = "Закриті будиночки ";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            button1.ForeColor = Color.FromArgb(0, 64, 0);
            button1.Location = new Point(3, 54);
            button1.Name = "button1";
            button1.Size = new Size(360, 36);
            button1.TabIndex = 2;
            button1.Text = "Активні бронювання зі спецзапитами";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // tabPage5
            // 
            tabPage5.Controls.Add(cmbStaffStatus);
            tabPage5.Controls.Add(cmbStaffShift);
            tabPage5.Controls.Add(cmbStaffRole);
            tabPage5.Controls.Add(txtStaffName);
            tabPage5.Controls.Add(label21);
            tabPage5.Controls.Add(label20);
            tabPage5.Controls.Add(label19);
            tabPage5.Controls.Add(btnStaffDelete);
            tabPage5.Controls.Add(btnStaffSave);
            tabPage5.Controls.Add(btnStaffNew);
            tabPage5.Controls.Add(label17);
            tabPage5.Controls.Add(gridStaff);
            tabPage5.Location = new Point(4, 32);
            tabPage5.Name = "tabPage5";
            tabPage5.Size = new Size(1174, 582);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Персонал та зміни";
            tabPage5.UseVisualStyleBackColor = true;
            // 
            // cmbStaffStatus
            // 
            cmbStaffStatus.FormattingEnabled = true;
            cmbStaffStatus.Location = new Point(860, 176);
            cmbStaffStatus.Name = "cmbStaffStatus";
            cmbStaffStatus.Size = new Size(232, 31);
            cmbStaffStatus.TabIndex = 11;
            cmbStaffStatus.SelectedIndexChanged += cmbStaffStatus_SelectedIndexChanged;
            // 
            // cmbStaffShift
            // 
            cmbStaffShift.FormattingEnabled = true;
            cmbStaffShift.Location = new Point(862, 127);
            cmbStaffShift.Name = "cmbStaffShift";
            cmbStaffShift.Size = new Size(232, 31);
            cmbStaffShift.TabIndex = 10;
            cmbStaffShift.SelectedIndexChanged += cmbStaffShift_SelectedIndexChanged;
            // 
            // cmbStaffRole
            // 
            cmbStaffRole.FormattingEnabled = true;
            cmbStaffRole.Location = new Point(862, 81);
            cmbStaffRole.Name = "cmbStaffRole";
            cmbStaffRole.Size = new Size(232, 31);
            cmbStaffRole.TabIndex = 9;
            cmbStaffRole.SelectedIndexChanged += cmbStaffRole_SelectedIndexChanged;
            // 
            // txtStaffName
            // 
            txtStaffName.Location = new Point(862, 33);
            txtStaffName.Name = "txtStaffName";
            txtStaffName.Size = new Size(304, 30);
            txtStaffName.TabIndex = 8;
            txtStaffName.TextChanged += txtStaffName_TextChanged;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.ForeColor = Color.FromArgb(0, 64, 0);
            label21.Location = new Point(776, 176);
            label21.Name = "label21";
            label21.Size = new Size(78, 23);
            label21.TabIndex = 7;
            label21.Text = "Статус";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.ForeColor = Color.FromArgb(0, 64, 0);
            label20.Location = new Point(789, 127);
            label20.Name = "label20";
            label20.Size = new Size(58, 23);
            label20.TabIndex = 6;
            label20.Text = "Зміна";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.ForeColor = Color.FromArgb(0, 64, 0);
            label19.Location = new Point(776, 84);
            label19.Name = "label19";
            label19.Size = new Size(71, 23);
            label19.TabIndex = 5;
            label19.Text = "Посада";
            // 
            // btnStaffDelete
            // 
            btnStaffDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnStaffDelete.ForeColor = Color.FromArgb(0, 64, 0);
            btnStaffDelete.Location = new Point(1055, 238);
            btnStaffDelete.Name = "btnStaffDelete";
            btnStaffDelete.Size = new Size(111, 35);
            btnStaffDelete.TabIndex = 4;
            btnStaffDelete.Text = "Видалити ";
            btnStaffDelete.UseVisualStyleBackColor = true;
            btnStaffDelete.Click += btnStaffDelete_Click;
            // 
            // btnStaffSave
            // 
            btnStaffSave.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnStaffSave.ForeColor = Color.FromArgb(0, 64, 0);
            btnStaffSave.Location = new Point(908, 238);
            btnStaffSave.Name = "btnStaffSave";
            btnStaffSave.Size = new Size(115, 35);
            btnStaffSave.TabIndex = 2;
            btnStaffSave.Text = "Зберегти";
            btnStaffSave.UseVisualStyleBackColor = true;
            btnStaffSave.Click += btnStaffSave_Click;
            // 
            // btnStaffNew
            // 
            btnStaffNew.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnStaffNew.ForeColor = Color.FromArgb(0, 64, 0);
            btnStaffNew.Location = new Point(767, 238);
            btnStaffNew.Name = "btnStaffNew";
            btnStaffNew.Size = new Size(110, 35);
            btnStaffNew.TabIndex = 3;
            btnStaffNew.Text = "Новий";
            btnStaffNew.UseVisualStyleBackColor = true;
            btnStaffNew.Click += btnStaffNew_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.ForeColor = Color.FromArgb(0, 64, 0);
            label17.Location = new Point(808, 40);
            label17.Name = "label17";
            label17.Size = new Size(39, 23);
            label17.TabIndex = 1;
            label17.Text = "ПІБ";
            // 
            // gridStaff
            // 
            gridStaff.BackgroundColor = Color.FromArgb(192, 255, 255);
            gridStaff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridStaff.Location = new Point(10, 10);
            gridStaff.Name = "gridStaff";
            gridStaff.RowHeadersWidth = 51;
            gridStaff.Size = new Size(751, 564);
            gridStaff.TabIndex = 0;
            // 
            // tabPage6
            // 
            tabPage6.Controls.Add(numServicePrice);
            tabPage6.Controls.Add(txtServiceName);
            tabPage6.Controls.Add(cmbServiceBooking);
            tabPage6.Controls.Add(label24);
            tabPage6.Controls.Add(label23);
            tabPage6.Controls.Add(label22);
            tabPage6.Controls.Add(btnServiceDelete);
            tabPage6.Controls.Add(btnServiceReturn);
            tabPage6.Controls.Add(btnServiceAdd);
            tabPage6.Controls.Add(gridServices);
            tabPage6.Location = new Point(4, 32);
            tabPage6.Name = "tabPage6";
            tabPage6.Size = new Size(1174, 582);
            tabPage6.TabIndex = 5;
            tabPage6.Text = "Послуги та прокат ";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // numServicePrice
            // 
            numServicePrice.Location = new Point(939, 121);
            numServicePrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numServicePrice.Name = "numServicePrice";
            numServicePrice.Size = new Size(227, 30);
            numServicePrice.TabIndex = 10;
            numServicePrice.ValueChanged += numServicePrice_ValueChanged;
            // 
            // txtServiceName
            // 
            txtServiceName.Location = new Point(979, 77);
            txtServiceName.Name = "txtServiceName";
            txtServiceName.Size = new Size(187, 30);
            txtServiceName.TabIndex = 9;
            txtServiceName.TextChanged += txtServiceName_TextChanged;
            // 
            // cmbServiceBooking
            // 
            cmbServiceBooking.FormattingEnabled = true;
            cmbServiceBooking.Location = new Point(970, 31);
            cmbServiceBooking.Name = "cmbServiceBooking";
            cmbServiceBooking.Size = new Size(196, 31);
            cmbServiceBooking.TabIndex = 8;
            cmbServiceBooking.SelectedIndexChanged += cmbServiceBooking_SelectedIndexChanged;
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.ForeColor = Color.FromArgb(0, 64, 0);
            label24.Location = new Point(796, 128);
            label24.Name = "label24";
            label24.Size = new Size(93, 23);
            label24.TabIndex = 7;
            label24.Text = "Вартість";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.ForeColor = Color.FromArgb(0, 64, 0);
            label23.Location = new Point(796, 77);
            label23.Name = "label23";
            label23.Size = new Size(164, 23);
            label23.TabIndex = 6;
            label23.Text = "Послуга/інвентар";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.ForeColor = Color.FromArgb(0, 64, 0);
            label22.Location = new Point(796, 34);
            label22.Name = "label22";
            label22.Size = new Size(119, 23);
            label22.TabIndex = 5;
            label22.Text = "Бронювання ";
            // 
            // btnServiceDelete
            // 
            btnServiceDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnServiceDelete.ForeColor = Color.FromArgb(0, 64, 0);
            btnServiceDelete.Location = new Point(777, 296);
            btnServiceDelete.Name = "btnServiceDelete";
            btnServiceDelete.Size = new Size(162, 35);
            btnServiceDelete.TabIndex = 4;
            btnServiceDelete.Text = "Видалити";
            btnServiceDelete.UseVisualStyleBackColor = true;
            btnServiceDelete.Click += btnServiceDelete_Click;
            // 
            // btnServiceReturn
            // 
            btnServiceReturn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnServiceReturn.ForeColor = Color.FromArgb(0, 64, 0);
            btnServiceReturn.Location = new Point(777, 244);
            btnServiceReturn.Name = "btnServiceReturn";
            btnServiceReturn.Size = new Size(162, 35);
            btnServiceReturn.TabIndex = 3;
            btnServiceReturn.Text = "Повернуто";
            btnServiceReturn.UseVisualStyleBackColor = true;
            btnServiceReturn.Click += btnServiceReturn_Click;
            // 
            // btnServiceAdd
            // 
            btnServiceAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnServiceAdd.ForeColor = Color.FromArgb(0, 64, 0);
            btnServiceAdd.Location = new Point(777, 194);
            btnServiceAdd.Name = "btnServiceAdd";
            btnServiceAdd.Size = new Size(162, 35);
            btnServiceAdd.TabIndex = 2;
            btnServiceAdd.Text = "Видати послугу";
            btnServiceAdd.UseVisualStyleBackColor = true;
            btnServiceAdd.Click += btnServiceAdd_Click;
            // 
            // gridServices
            // 
            gridServices.BackgroundColor = Color.FromArgb(192, 255, 255);
            gridServices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridServices.Location = new Point(10, 10);
            gridServices.Name = "gridServices";
            gridServices.RowHeadersWidth = 51;
            gridServices.Size = new Size(761, 564);
            gridServices.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 255);
            ClientSize = new Size(1182, 673);
            Controls.Add(tabControlMain);
            Controls.Add(panel1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "База відпочинку — Управління бронюваннями";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControlMain.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPrepayment).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridBookings).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCabinPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCabinCapacity).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridCabins).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridGuests).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridLinqResults).EndInit();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridStaff).EndInit();
            tabPage6.ResumeLayout(false);
            tabPage6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numServicePrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridServices).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button btnRefreshAll;
        private TabControl tabControlMain;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private DataGridView gridBookings;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cmbBookingCabin;
        private Label label8;
        private NumericUpDown numPrepayment;
        private DateTimePicker dtCheckOut;
        private DateTimePicker dtCheckIn;
        private ComboBox cmbBookingGuest;
        private TextBox txtSpecialRequests;
        private ComboBox cmbBookingStatus;
        private Button btnBookingDelete;
        private Button btnBookingSave;
        private Button btnBookingNew;
        private DataGridView gridCabins;
        private Label label10;
        private Label label9;
        private ComboBox cmbCabinStatus;
        private NumericUpDown numCabinPrice;
        private NumericUpDown numCabinCapacity;
        private TextBox txtCabinName;
        private TextBox txtCabinCode;
        private Label label13;
        private Label label12;
        private Label label11;
        private Button btnCabinDelete;
        private Button btnCabinSave;
        private Button btnCabinNew;
        private Button btnGuestNew;
        private Button btnGuestSave;
        private Button btnGuestDelete;
        private DataGridView gridGuests;
        private Label label14;
        private TextBox txtGuestDoc;
        private TextBox txtGuestPhone;
        private TextBox txtGuestName;
        private Label label16;
        private Label label15;
        private Button button2;
        private Button button1;
        private DataGridView gridLinqResults;
        private Label lblLinqInfo;
        private TabPage tabPage5;
        private DataGridView gridStaff;
        private TabPage tabPage6;
        private Button btnStaffDelete;
        private Button btnStaffSave;
        private Button btnStaffNew;
        private Label label17;
        private Label label18;
        private RichTextBox txtCabinInventory;
        private Button btnLinqTasks;
        private ComboBox cmbStaffRole;
        private TextBox txtStaffName;
        private Label label21;
        private Label label20;
        private Label label19;
        private ComboBox cmbStaffStatus;
        private ComboBox cmbStaffShift;
        private ComboBox cmbServiceBooking;
        private Label label24;
        private Label label23;
        private Label label22;
        private Button btnServiceDelete;
        private Button btnServiceReturn;
        private Button btnServiceAdd;
        private DataGridView gridServices;
        private NumericUpDown numServicePrice;
        private TextBox txtServiceName;
    }
}
