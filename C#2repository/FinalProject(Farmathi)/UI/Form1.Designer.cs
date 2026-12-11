namespace UI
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            btnDeleteMed = new Button();
            btnUpdateMed = new Button();
            btnAddMed = new Button();
            numMedPrice = new NumericUpDown();
            chkIsPrescription = new CheckBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            cmbManufacturer = new ComboBox();
            txtMedName = new TextBox();
            btnSearch = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            dgvNetworkStock = new DataGridView();
            dgvAnalogs = new DataGridView();
            dataGridViewMedication = new DataGridView();
            txtSearch = new TextBox();
            Tab = new TabPage();
            label14 = new Label();
            dgvOrders = new DataGridView();
            labelDiscountClient = new Label();
            label12 = new Label();
            btnFindCustomer = new Button();
            btnDeleteCustomer = new Button();
            btnUpdateCustomer = new Button();
            btnAddCustomer = new Button();
            label11 = new Label();
            txtCustomerSearch = new TextBox();
            numSaleQty = new NumericUpDown();
            label10 = new Label();
            cmbSaleItem = new ComboBox();
            label9 = new Label();
            tabPage3 = new TabPage();
            dgvReservations = new DataGridView();
            label19 = new Label();
            btnCancelRes = new Button();
            btnRedeemRes = new Button();
            btnDeleteRes = new Button();
            btnUpdateRes = new Button();
            btnCreateRes = new Button();
            dtpResExpiry = new DateTimePicker();
            label18 = new Label();
            cmbResStatus = new ComboBox();
            label17 = new Label();
            txtResCustomer = new TextBox();
            label16 = new Label();
            cmbResItem = new ComboBox();
            label15 = new Label();
            tabPage4 = new TabPage();
            label30 = new Label();
            lblReportSummary = new Label();
            dgvLowStock = new DataGridView();
            btnBuildReport = new Button();
            dtpTo = new DateTimePicker();
            dtpFrom = new DateTimePicker();
            label29 = new Label();
            label28 = new Label();
            label27 = new Label();
            dgvSupplies = new DataGridView();
            numRetailPrice = new NumericUpDown();
            numPurchasePrice = new NumericUpDown();
            numSupplyQty = new NumericUpDown();
            txtTtn = new TextBox();
            cmbSupplyItem = new ComboBox();
            btnRegisterSupply = new Button();
            label26 = new Label();
            label25 = new Label();
            label24 = new Label();
            label23 = new Label();
            label22 = new Label();
            cmbPharmacist = new ComboBox();
            label21 = new Label();
            cmbSupplier = new ComboBox();
            label20 = new Label();
            label1 = new Label();
            cmbPharmacy = new ComboBox();
            btnRefreshAll = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMedPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvNetworkStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAnalogs).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMedication).BeginInit();
            Tab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSaleQty).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLowStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSupplies).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRetailPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPurchasePrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSupplyQty).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(Tab);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(2, 40);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1762, 784);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = SystemColors.GradientInactiveCaption;
            tabPage1.Controls.Add(btnDeleteMed);
            tabPage1.Controls.Add(btnUpdateMed);
            tabPage1.Controls.Add(btnAddMed);
            tabPage1.Controls.Add(numMedPrice);
            tabPage1.Controls.Add(chkIsPrescription);
            tabPage1.Controls.Add(label8);
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(cmbManufacturer);
            tabPage1.Controls.Add(txtMedName);
            tabPage1.Controls.Add(btnSearch);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(dgvNetworkStock);
            tabPage1.Controls.Add(dgvAnalogs);
            tabPage1.Controls.Add(dataGridViewMedication);
            tabPage1.Controls.Add(txtSearch);
            tabPage1.ForeColor = Color.Black;
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1754, 751);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Каталог та аналоги";
            // 
            // btnDeleteMed
            // 
            btnDeleteMed.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnDeleteMed.ForeColor = Color.FromArgb(0, 64, 64);
            btnDeleteMed.Location = new Point(247, 100);
            btnDeleteMed.Name = "btnDeleteMed";
            btnDeleteMed.Size = new Size(115, 29);
            btnDeleteMed.TabIndex = 16;
            btnDeleteMed.Text = "Видалити ";
            btnDeleteMed.UseVisualStyleBackColor = true;
            btnDeleteMed.Click += btnDeleteMed_Click;
            // 
            // btnUpdateMed
            // 
            btnUpdateMed.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnUpdateMed.ForeColor = Color.FromArgb(0, 64, 64);
            btnUpdateMed.Location = new Point(130, 100);
            btnUpdateMed.Name = "btnUpdateMed";
            btnUpdateMed.Size = new Size(101, 29);
            btnUpdateMed.TabIndex = 15;
            btnUpdateMed.Text = "Оновити";
            btnUpdateMed.UseVisualStyleBackColor = true;
            btnUpdateMed.Click += btnUpdateMed_Click;
            // 
            // btnAddMed
            // 
            btnAddMed.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnAddMed.ForeColor = Color.FromArgb(0, 64, 64);
            btnAddMed.Location = new Point(6, 100);
            btnAddMed.Name = "btnAddMed";
            btnAddMed.Size = new Size(104, 29);
            btnAddMed.TabIndex = 4;
            btnAddMed.Text = "Додати";
            btnAddMed.UseVisualStyleBackColor = true;
            btnAddMed.Click += btnAddMed_Click;
            // 
            // numMedPrice
            // 
            numMedPrice.Location = new Point(689, 51);
            numMedPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numMedPrice.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numMedPrice.Name = "numMedPrice";
            numMedPrice.Size = new Size(150, 27);
            numMedPrice.TabIndex = 14;
            numMedPrice.Value = new decimal(new int[] { 40, 0, 0, 0 });
            numMedPrice.ValueChanged += numMedPrice_ValueChanged;
            // 
            // chkIsPrescription
            // 
            chkIsPrescription.AutoSize = true;
            chkIsPrescription.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            chkIsPrescription.ForeColor = Color.FromArgb(0, 0, 192);
            chkIsPrescription.Location = new Point(1007, 53);
            chkIsPrescription.Name = "chkIsPrescription";
            chkIsPrescription.Size = new Size(58, 27);
            chkIsPrescription.TabIndex = 13;
            chkIsPrescription.Text = "Так";
            chkIsPrescription.UseVisualStyleBackColor = true;
            chkIsPrescription.CheckedChanged += chkIsPrescription_CheckedChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Black", 11.8F, FontStyle.Bold | FontStyle.Italic);
            label8.ForeColor = SystemColors.HotTrack;
            label8.Location = new Point(845, 50);
            label8.Name = "label8";
            label8.Size = new Size(156, 28);
            label8.TabIndex = 12;
            label8.Text = "За рецептом ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Black", 11.8F, FontStyle.Bold | FontStyle.Italic);
            label7.ForeColor = SystemColors.HotTrack;
            label7.Location = new Point(622, 50);
            label7.Name = "label7";
            label7.Size = new Size(61, 28);
            label7.TabIndex = 10;
            label7.Text = "Ціна";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Black", 11.8F, FontStyle.Bold | FontStyle.Italic);
            label6.ForeColor = SystemColors.HotTrack;
            label6.Location = new Point(293, 49);
            label6.Name = "label6";
            label6.Size = new Size(114, 28);
            label6.TabIndex = 9;
            label6.Text = "Виробник";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Black", 11.8F, FontStyle.Bold | FontStyle.Italic);
            label5.ForeColor = SystemColors.HotTrack;
            label5.Location = new Point(3, 49);
            label5.Name = "label5";
            label5.Size = new Size(75, 28);
            label5.TabIndex = 8;
            label5.Text = "Назва";
            // 
            // cmbManufacturer
            // 
            cmbManufacturer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbManufacturer.FormattingEnabled = true;
            cmbManufacturer.Location = new Point(413, 49);
            cmbManufacturer.Name = "cmbManufacturer";
            cmbManufacturer.Size = new Size(203, 28);
            cmbManufacturer.TabIndex = 4;
            cmbManufacturer.SelectedIndexChanged += cmbManufacturer_SelectedIndexChanged;
            // 
            // txtMedName
            // 
            txtMedName.Location = new Point(84, 50);
            txtMedName.Name = "txtMedName";
            txtMedName.Size = new Size(203, 27);
            txtMedName.TabIndex = 7;
            txtMedName.TextChanged += txtMedName_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnSearch.ForeColor = Color.FromArgb(0, 64, 64);
            btnSearch.Location = new Point(616, 17);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(104, 29);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Пошук";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label4.ForeColor = SystemColors.HotTrack;
            label4.Location = new Point(968, 402);
            label4.Name = "label4";
            label4.Size = new Size(268, 31);
            label4.TabIndex = 6;
            label4.Text = "Наявність по мережі";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label3.ForeColor = SystemColors.HotTrack;
            label3.Location = new Point(968, 100);
            label3.Name = "label3";
            label3.Size = new Size(262, 31);
            label3.TabIndex = 5;
            label3.Text = "Аналоги препарату ";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label2.ForeColor = SystemColors.HotTrack;
            label2.Location = new Point(6, 156);
            label2.Name = "label2";
            label2.Size = new Size(212, 31);
            label2.TabIndex = 4;
            label2.Text = "Медичні товари";
            label2.Click += label2_Click;
            // 
            // dgvNetworkStock
            // 
            dgvNetworkStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNetworkStock.Location = new Point(968, 436);
            dgvNetworkStock.Name = "dgvNetworkStock";
            dgvNetworkStock.RowHeadersWidth = 51;
            dgvNetworkStock.Size = new Size(774, 305);
            dgvNetworkStock.TabIndex = 3;
            dgvNetworkStock.CellContentClick += dgvNetworkStock_CellContentClick;
            // 
            // dgvAnalogs
            // 
            dgvAnalogs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAnalogs.Location = new Point(968, 134);
            dgvAnalogs.Name = "dgvAnalogs";
            dgvAnalogs.RowHeadersWidth = 51;
            dgvAnalogs.Size = new Size(774, 265);
            dgvAnalogs.TabIndex = 2;
            dgvAnalogs.CellContentClick += dgvAnalogs_CellContentClick;
            // 
            // dataGridViewMedication
            // 
            dataGridViewMedication.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMedication.Location = new Point(6, 190);
            dataGridViewMedication.Name = "dataGridViewMedication";
            dataGridViewMedication.RowHeadersWidth = 51;
            dataGridViewMedication.Size = new Size(924, 555);
            dataGridViewMedication.TabIndex = 1;
            dataGridViewMedication.CellContentClick += dataGridView1_CellContentClick;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(6, 16);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(598, 27);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // Tab
            // 
            Tab.BackColor = SystemColors.GradientInactiveCaption;
            Tab.Controls.Add(label14);
            Tab.Controls.Add(dgvOrders);
            Tab.Controls.Add(labelDiscountClient);
            Tab.Controls.Add(label12);
            Tab.Controls.Add(btnFindCustomer);
            Tab.Controls.Add(btnDeleteCustomer);
            Tab.Controls.Add(btnUpdateCustomer);
            Tab.Controls.Add(btnAddCustomer);
            Tab.Controls.Add(label11);
            Tab.Controls.Add(txtCustomerSearch);
            Tab.Controls.Add(numSaleQty);
            Tab.Controls.Add(label10);
            Tab.Controls.Add(cmbSaleItem);
            Tab.Controls.Add(label9);
            Tab.ForeColor = Color.Black;
            Tab.Location = new Point(4, 29);
            Tab.Name = "Tab";
            Tab.Padding = new Padding(3);
            Tab.Size = new Size(1754, 751);
            Tab.TabIndex = 1;
            Tab.Text = "Каса";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label14.ForeColor = Color.Black;
            label14.Location = new Point(11, 17);
            label14.Name = "label14";
            label14.Size = new Size(236, 31);
            label14.TabIndex = 17;
            label14.Text = "Історія продажів :";
            // 
            // dgvOrders
            // 
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(11, 64);
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.RowHeadersWidth = 51;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(1731, 572);
            dgvOrders.TabIndex = 16;
            dgvOrders.CellContentClick += dgvOrders_CellContentClick;
            // 
            // labelDiscountClient
            // 
            labelDiscountClient.AutoSize = true;
            labelDiscountClient.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            labelDiscountClient.ForeColor = Color.Black;
            labelDiscountClient.Location = new Point(1441, 661);
            labelDiscountClient.Name = "labelDiscountClient";
            labelDiscountClient.Size = new Size(56, 31);
            labelDiscountClient.TabIndex = 13;
            labelDiscountClient.Text = "......";
            labelDiscountClient.Click += labelDiscountClient_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(1329, 661);
            label12.Name = "label12";
            label12.Size = new Size(106, 31);
            label12.TabIndex = 12;
            label12.Text = "Знижка";
            // 
            // btnFindCustomer
            // 
            btnFindCustomer.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnFindCustomer.ForeColor = Color.FromArgb(0, 64, 64);
            btnFindCustomer.Location = new Point(369, 712);
            btnFindCustomer.Name = "btnFindCustomer";
            btnFindCustomer.Size = new Size(101, 29);
            btnFindCustomer.TabIndex = 11;
            btnFindCustomer.Text = "Знайти";
            btnFindCustomer.UseVisualStyleBackColor = true;
            btnFindCustomer.Click += btnFindCustomer_Click;
            // 
            // btnDeleteCustomer
            // 
            btnDeleteCustomer.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnDeleteCustomer.ForeColor = Color.FromArgb(0, 64, 64);
            btnDeleteCustomer.Location = new Point(247, 712);
            btnDeleteCustomer.Name = "btnDeleteCustomer";
            btnDeleteCustomer.Size = new Size(106, 29);
            btnDeleteCustomer.TabIndex = 10;
            btnDeleteCustomer.Text = "Видалити";
            btnDeleteCustomer.UseVisualStyleBackColor = true;
            btnDeleteCustomer.Click += btnDeleteCustomer_Click;
            // 
            // btnUpdateCustomer
            // 
            btnUpdateCustomer.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnUpdateCustomer.ForeColor = Color.FromArgb(0, 64, 64);
            btnUpdateCustomer.Location = new Point(128, 712);
            btnUpdateCustomer.Name = "btnUpdateCustomer";
            btnUpdateCustomer.Size = new Size(103, 29);
            btnUpdateCustomer.TabIndex = 9;
            btnUpdateCustomer.Text = "Оновити";
            btnUpdateCustomer.UseVisualStyleBackColor = true;
            btnUpdateCustomer.Click += btnUpdateCustomer_Click;
            // 
            // btnAddCustomer
            // 
            btnAddCustomer.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnAddCustomer.ForeColor = Color.FromArgb(0, 64, 64);
            btnAddCustomer.Location = new Point(11, 712);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(101, 29);
            btnAddCustomer.TabIndex = 4;
            btnAddCustomer.Text = "Додати";
            btnAddCustomer.UseVisualStyleBackColor = true;
            btnAddCustomer.Click += btnAddCustomer_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(3, 661);
            label11.Name = "label11";
            label11.Size = new Size(222, 31);
            label11.TabIndex = 8;
            label11.Text = "Номер телефону";
            // 
            // txtCustomerSearch
            // 
            txtCustomerSearch.Location = new Point(223, 667);
            txtCustomerSearch.Name = "txtCustomerSearch";
            txtCustomerSearch.Size = new Size(247, 27);
            txtCustomerSearch.TabIndex = 7;
            txtCustomerSearch.TextChanged += txtCustomerSearch_TextChanged;
            // 
            // numSaleQty
            // 
            numSaleQty.Location = new Point(643, 668);
            numSaleQty.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numSaleQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSaleQty.Name = "numSaleQty";
            numSaleQty.Size = new Size(150, 27);
            numSaleQty.TabIndex = 6;
            numSaleQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numSaleQty.ValueChanged += numSaleQty_ValueChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(503, 661);
            label10.Name = "label10";
            label10.Size = new Size(134, 31);
            label10.TabIndex = 5;
            label10.Text = "Кількість";
            // 
            // cmbSaleItem
            // 
            cmbSaleItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSaleItem.FormattingEnabled = true;
            cmbSaleItem.Location = new Point(1044, 667);
            cmbSaleItem.Name = "cmbSaleItem";
            cmbSaleItem.Size = new Size(247, 28);
            cmbSaleItem.TabIndex = 4;
            cmbSaleItem.SelectedIndexChanged += cmbSaleItem_SelectedIndexChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(830, 661);
            label9.Name = "label9";
            label9.Size = new Size(208, 31);
            label9.TabIndex = 4;
            label9.Text = "Оберіть товар:";
            label9.Click += label9_Click;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = SystemColors.GradientInactiveCaption;
            tabPage3.Controls.Add(dgvReservations);
            tabPage3.Controls.Add(label19);
            tabPage3.Controls.Add(btnCancelRes);
            tabPage3.Controls.Add(btnRedeemRes);
            tabPage3.Controls.Add(btnDeleteRes);
            tabPage3.Controls.Add(btnUpdateRes);
            tabPage3.Controls.Add(btnCreateRes);
            tabPage3.Controls.Add(dtpResExpiry);
            tabPage3.Controls.Add(label18);
            tabPage3.Controls.Add(cmbResStatus);
            tabPage3.Controls.Add(label17);
            tabPage3.Controls.Add(txtResCustomer);
            tabPage3.Controls.Add(label16);
            tabPage3.Controls.Add(cmbResItem);
            tabPage3.Controls.Add(label15);
            tabPage3.ForeColor = Color.Black;
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(1754, 751);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Бронювання";
            // 
            // dgvReservations
            // 
            dgvReservations.AllowUserToAddRows = false;
            dgvReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservations.Location = new Point(19, 48);
            dgvReservations.MultiSelect = false;
            dgvReservations.Name = "dgvReservations";
            dgvReservations.ReadOnly = true;
            dgvReservations.RowHeadersVisible = false;
            dgvReservations.RowHeadersWidth = 51;
            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.Size = new Size(1690, 547);
            dgvReservations.TabIndex = 15;
            dgvReservations.CellContentClick += dgvReservations_CellContentClick;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label19.ForeColor = Color.Black;
            label19.Location = new Point(19, 14);
            label19.Name = "label19";
            label19.Size = new Size(333, 31);
            label19.TabIndex = 14;
            label19.Text = "Список бронювань аптеки";
            // 
            // btnCancelRes
            // 
            btnCancelRes.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnCancelRes.ForeColor = Color.FromArgb(0, 64, 64);
            btnCancelRes.Location = new Point(188, 696);
            btnCancelRes.Name = "btnCancelRes";
            btnCancelRes.Size = new Size(164, 29);
            btnCancelRes.TabIndex = 13;
            btnCancelRes.Text = "Скасувати бронь";
            btnCancelRes.UseVisualStyleBackColor = true;
            btnCancelRes.Click += btnCancelRes_Click;
            // 
            // btnRedeemRes
            // 
            btnRedeemRes.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnRedeemRes.ForeColor = Color.FromArgb(0, 64, 64);
            btnRedeemRes.Location = new Point(188, 649);
            btnRedeemRes.Name = "btnRedeemRes";
            btnRedeemRes.Size = new Size(164, 29);
            btnRedeemRes.TabIndex = 12;
            btnRedeemRes.Text = "Викупити бронь";
            btnRedeemRes.UseVisualStyleBackColor = true;
            btnRedeemRes.Click += btnRedeemRes_Click;
            // 
            // btnDeleteRes
            // 
            btnDeleteRes.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnDeleteRes.ForeColor = Color.FromArgb(0, 64, 64);
            btnDeleteRes.Location = new Point(6, 696);
            btnDeleteRes.Name = "btnDeleteRes";
            btnDeleteRes.Size = new Size(164, 29);
            btnDeleteRes.TabIndex = 11;
            btnDeleteRes.Text = "Видалити бронь";
            btnDeleteRes.UseVisualStyleBackColor = true;
            btnDeleteRes.Click += btnDeleteRes_Click;
            // 
            // btnUpdateRes
            // 
            btnUpdateRes.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnUpdateRes.ForeColor = Color.FromArgb(0, 64, 64);
            btnUpdateRes.Location = new Point(6, 649);
            btnUpdateRes.Name = "btnUpdateRes";
            btnUpdateRes.Size = new Size(164, 29);
            btnUpdateRes.TabIndex = 10;
            btnUpdateRes.Text = "Оновити Бронь";
            btnUpdateRes.UseVisualStyleBackColor = true;
            btnUpdateRes.Click += btnUpdateRes_Click;
            // 
            // btnCreateRes
            // 
            btnCreateRes.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnCreateRes.ForeColor = Color.FromArgb(0, 64, 64);
            btnCreateRes.Location = new Point(385, 649);
            btnCreateRes.Name = "btnCreateRes";
            btnCreateRes.Size = new Size(164, 29);
            btnCreateRes.TabIndex = 4;
            btnCreateRes.Text = "Забронювати";
            btnCreateRes.UseVisualStyleBackColor = true;
            btnCreateRes.Click += btnCreateRes_Click;
            // 
            // dtpResExpiry
            // 
            dtpResExpiry.Format = DateTimePickerFormat.Short;
            dtpResExpiry.Location = new Point(1462, 696);
            dtpResExpiry.Name = "dtpResExpiry";
            dtpResExpiry.Size = new Size(158, 27);
            dtpResExpiry.TabIndex = 9;
            dtpResExpiry.ValueChanged += dtpResExpiry_ValueChanged;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label18.ForeColor = Color.Black;
            label18.Location = new Point(1268, 690);
            label18.Name = "label18";
            label18.Size = new Size(164, 31);
            label18.TabIndex = 8;
            label18.Text = "Термін дії до";
            // 
            // cmbResStatus
            // 
            cmbResStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbResStatus.FormattingEnabled = true;
            cmbResStatus.Location = new Point(1462, 645);
            cmbResStatus.Name = "cmbResStatus";
            cmbResStatus.Size = new Size(247, 28);
            cmbResStatus.TabIndex = 4;
            cmbResStatus.SelectedIndexChanged += cmbResStatus_SelectedIndexChanged;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label17.ForeColor = Color.Black;
            label17.Location = new Point(1268, 645);
            label17.Name = "label17";
            label17.Size = new Size(188, 31);
            label17.TabIndex = 7;
            label17.Text = "Статус броні ";
            // 
            // txtResCustomer
            // 
            txtResCustomer.Location = new Point(952, 696);
            txtResCustomer.Name = "txtResCustomer";
            txtResCustomer.Size = new Size(247, 27);
            txtResCustomer.TabIndex = 6;
            txtResCustomer.TextChanged += txtResCustomer_TextChanged;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label16.ForeColor = Color.Black;
            label16.Location = new Point(653, 696);
            label16.Name = "label16";
            label16.Size = new Size(224, 31);
            label16.TabIndex = 5;
            label16.Text = "Номер телефона";
            // 
            // cmbResItem
            // 
            cmbResItem.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbResItem.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbResItem.FormattingEnabled = true;
            cmbResItem.Location = new Point(952, 648);
            cmbResItem.Name = "cmbResItem";
            cmbResItem.Size = new Size(247, 28);
            cmbResItem.TabIndex = 4;
            cmbResItem.SelectedIndexChanged += cmbResItem_SelectedIndexChanged;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label15.ForeColor = Color.Black;
            label15.Location = new Point(653, 645);
            label15.Name = "label15";
            label15.Size = new Size(290, 31);
            label15.TabIndex = 4;
            label15.Text = "Товар для бронювання";
            // 
            // tabPage4
            // 
            tabPage4.BackColor = SystemColors.GradientInactiveCaption;
            tabPage4.Controls.Add(label30);
            tabPage4.Controls.Add(lblReportSummary);
            tabPage4.Controls.Add(dgvLowStock);
            tabPage4.Controls.Add(btnBuildReport);
            tabPage4.Controls.Add(dtpTo);
            tabPage4.Controls.Add(dtpFrom);
            tabPage4.Controls.Add(label29);
            tabPage4.Controls.Add(label28);
            tabPage4.Controls.Add(label27);
            tabPage4.Controls.Add(dgvSupplies);
            tabPage4.Controls.Add(numRetailPrice);
            tabPage4.Controls.Add(numPurchasePrice);
            tabPage4.Controls.Add(numSupplyQty);
            tabPage4.Controls.Add(txtTtn);
            tabPage4.Controls.Add(cmbSupplyItem);
            tabPage4.Controls.Add(btnRegisterSupply);
            tabPage4.Controls.Add(label26);
            tabPage4.Controls.Add(label25);
            tabPage4.Controls.Add(label24);
            tabPage4.Controls.Add(label23);
            tabPage4.Controls.Add(label22);
            tabPage4.Controls.Add(cmbPharmacist);
            tabPage4.Controls.Add(label21);
            tabPage4.Controls.Add(cmbSupplier);
            tabPage4.Controls.Add(label20);
            tabPage4.ForeColor = Color.FromArgb(0, 0, 64);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(1754, 751);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Поставки та звіти";
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label30.ForeColor = Color.Black;
            label30.Location = new Point(912, 440);
            label30.Name = "label30";
            label30.Size = new Size(426, 31);
            label30.TabIndex = 27;
            label30.Text = "Товари, що закінчуються ( 5 шт.)";
            label30.Click += label30_Click;
            // 
            // lblReportSummary
            // 
            lblReportSummary.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            lblReportSummary.ForeColor = Color.Black;
            lblReportSummary.Location = new Point(942, 0);
            lblReportSummary.Name = "lblReportSummary";
            lblReportSummary.Size = new Size(702, 31);
            lblReportSummary.TabIndex = 26;
            lblReportSummary.Text = "кількість чеків              продано товарів                  виручка";
            lblReportSummary.Click += lblReportSummary_Click;
            // 
            // dgvLowStock
            // 
            dgvLowStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLowStock.Location = new Point(891, 34);
            dgvLowStock.Name = "dgvLowStock";
            dgvLowStock.RowHeadersWidth = 51;
            dgvLowStock.Size = new Size(851, 394);
            dgvLowStock.TabIndex = 25;
            dgvLowStock.CellContentClick += dgvLowStock_CellContentClick;
            // 
            // btnBuildReport
            // 
            btnBuildReport.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnBuildReport.ForeColor = Color.FromArgb(0, 64, 64);
            btnBuildReport.Location = new Point(1545, 440);
            btnBuildReport.Name = "btnBuildReport";
            btnBuildReport.Size = new Size(197, 29);
            btnBuildReport.TabIndex = 24;
            btnBuildReport.Text = "Сформувати звіт";
            btnBuildReport.UseVisualStyleBackColor = true;
            btnBuildReport.Click += btnBuildReport_Click;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(1124, 510);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(130, 27);
            dtpTo.TabIndex = 23;
            dtpTo.ValueChanged += dtpTo_ValueChanged;
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(1124, 475);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(130, 27);
            dtpFrom.TabIndex = 22;
            dtpFrom.ValueChanged += dtpFrom_ValueChanged;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label29.ForeColor = Color.Black;
            label29.Location = new Point(1018, 506);
            label29.Name = "label29";
            label29.Size = new Size(42, 31);
            label29.TabIndex = 21;
            label29.Text = "по";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label28.ForeColor = Color.Black;
            label28.Location = new Point(942, 475);
            label28.Name = "label28";
            label28.Size = new Size(118, 31);
            label28.TabIndex = 20;
            label28.Text = "Період з ";
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label27.ForeColor = Color.Black;
            label27.Location = new Point(-4, 0);
            label27.Name = "label27";
            label27.Size = new Size(443, 31);
            label27.TabIndex = 19;
            label27.Text = "історія останніх поставок аптеки";
            // 
            // dgvSupplies
            // 
            dgvSupplies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSupplies.Location = new Point(7, 34);
            dgvSupplies.Name = "dgvSupplies";
            dgvSupplies.RowHeadersWidth = 51;
            dgvSupplies.Size = new Size(849, 394);
            dgvSupplies.TabIndex = 18;
            dgvSupplies.CellContentClick += dgvSupplies_CellContentClick;
            // 
            // numRetailPrice
            // 
            numRetailPrice.Location = new Point(247, 717);
            numRetailPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numRetailPrice.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
            numRetailPrice.Name = "numRetailPrice";
            numRetailPrice.Size = new Size(262, 27);
            numRetailPrice.TabIndex = 17;
            numRetailPrice.Value = new decimal(new int[] { 20, 0, 0, 0 });
            numRetailPrice.ValueChanged += numRetailPrice_ValueChanged;
            // 
            // numPurchasePrice
            // 
            numPurchasePrice.Location = new Point(247, 673);
            numPurchasePrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numPurchasePrice.Minimum = new decimal(new int[] { 20, 0, 0, 0 });
            numPurchasePrice.Name = "numPurchasePrice";
            numPurchasePrice.Size = new Size(262, 27);
            numPurchasePrice.TabIndex = 16;
            numPurchasePrice.Value = new decimal(new int[] { 20, 0, 0, 0 });
            numPurchasePrice.ValueChanged += numPurchasePrice_ValueChanged;
            // 
            // numSupplyQty
            // 
            numSupplyQty.Location = new Point(247, 629);
            numSupplyQty.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numSupplyQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSupplyQty.Name = "numSupplyQty";
            numSupplyQty.Size = new Size(262, 27);
            numSupplyQty.TabIndex = 15;
            numSupplyQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numSupplyQty.ValueChanged += numSupplyQty_ValueChanged;
            // 
            // txtTtn
            // 
            txtTtn.Location = new Point(247, 585);
            txtTtn.Name = "txtTtn";
            txtTtn.Size = new Size(262, 27);
            txtTtn.TabIndex = 14;
            txtTtn.TextChanged += txtTtn_TextChanged;
            // 
            // cmbSupplyItem
            // 
            cmbSupplyItem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplyItem.FormattingEnabled = true;
            cmbSupplyItem.Location = new Point(247, 538);
            cmbSupplyItem.Name = "cmbSupplyItem";
            cmbSupplyItem.Size = new Size(262, 28);
            cmbSupplyItem.TabIndex = 13;
            cmbSupplyItem.SelectedIndexChanged += cmbSupplyItem_SelectedIndexChanged;
            // 
            // btnRegisterSupply
            // 
            btnRegisterSupply.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnRegisterSupply.ForeColor = Color.FromArgb(0, 64, 64);
            btnRegisterSupply.Location = new Point(576, 444);
            btnRegisterSupply.Name = "btnRegisterSupply";
            btnRegisterSupply.Size = new Size(255, 29);
            btnRegisterSupply.TabIndex = 4;
            btnRegisterSupply.Text = "Оприбуткувати поставку";
            btnRegisterSupply.UseVisualStyleBackColor = true;
            btnRegisterSupply.Click += btnRegisterSupply_Click;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label26.ForeColor = Color.Black;
            label26.Location = new Point(8, 713);
            label26.Name = "label26";
            label26.Size = new Size(194, 31);
            label26.TabIndex = 12;
            label26.Text = "Роздрібна ціна";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label25.ForeColor = Color.Black;
            label25.Location = new Point(8, 673);
            label25.Name = "label25";
            label25.Size = new Size(234, 31);
            label25.TabIndex = 11;
            label25.Text = "Закупівельна ціна";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label24.ForeColor = Color.Black;
            label24.Location = new Point(8, 629);
            label24.Name = "label24";
            label24.Size = new Size(134, 31);
            label24.TabIndex = 10;
            label24.Text = "Кількість";
            label24.Click += label24_Click;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label23.ForeColor = Color.Black;
            label23.Location = new Point(8, 581);
            label23.Name = "label23";
            label23.Size = new Size(146, 31);
            label23.TabIndex = 9;
            label23.Text = "Номер ТТН";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label22.ForeColor = Color.Black;
            label22.Location = new Point(8, 538);
            label22.Name = "label22";
            label22.Size = new Size(85, 31);
            label22.TabIndex = 8;
            label22.Text = "Товар";
            // 
            // cmbPharmacist
            // 
            cmbPharmacist.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPharmacist.FormattingEnabled = true;
            cmbPharmacist.Location = new Point(247, 493);
            cmbPharmacist.Name = "cmbPharmacist";
            cmbPharmacist.Size = new Size(262, 28);
            cmbPharmacist.TabIndex = 7;
            cmbPharmacist.SelectedIndexChanged += cmbPharmacist_SelectedIndexChanged;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label21.ForeColor = Color.Black;
            label21.Location = new Point(8, 490);
            label21.Name = "label21";
            label21.Size = new Size(161, 31);
            label21.TabIndex = 6;
            label21.Text = "Фармацевт";
            // 
            // cmbSupplier
            // 
            cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(247, 446);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(262, 28);
            cmbSupplier.TabIndex = 5;
            cmbSupplier.SelectedIndexChanged += cmbSupplier_SelectedIndexChanged;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label20.ForeColor = Color.Black;
            label20.Location = new Point(6, 446);
            label20.Name = "label20";
            label20.Size = new Size(195, 31);
            label20.TabIndex = 4;
            label20.Text = "Постачальник";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.White;
            label1.Location = new Point(6, 6);
            label1.Name = "label1";
            label1.Size = new Size(231, 31);
            label1.TabIndex = 1;
            label1.Text = "Поточна аптека:";
            // 
            // cmbPharmacy
            // 
            cmbPharmacy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPharmacy.FormattingEnabled = true;
            cmbPharmacy.Location = new Point(253, 6);
            cmbPharmacy.Name = "cmbPharmacy";
            cmbPharmacy.Size = new Size(247, 28);
            cmbPharmacy.TabIndex = 2;
            cmbPharmacy.SelectedIndexChanged += cmbPharmacy_SelectedIndexChanged;
            // 
            // btnRefreshAll
            // 
            btnRefreshAll.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            btnRefreshAll.ForeColor = Color.FromArgb(0, 64, 64);
            btnRefreshAll.Location = new Point(528, 5);
            btnRefreshAll.Name = "btnRefreshAll";
            btnRefreshAll.Size = new Size(160, 29);
            btnRefreshAll.TabIndex = 3;
            btnRefreshAll.Text = "Оновити Дані ";
            btnRefreshAll.UseVisualStyleBackColor = true;
            btnRefreshAll.Click += btnRefreshAll_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1760, 822);
            Controls.Add(btnRefreshAll);
            Controls.Add(cmbPharmacy);
            Controls.Add(label1);
            Controls.Add(tabControl1);
            ForeColor = Color.FromArgb(192, 255, 255);
            Name = "Form1";
            Text = "Farmathy System";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMedPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvNetworkStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAnalogs).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMedication).EndInit();
            Tab.ResumeLayout(false);
            Tab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSaleQty).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLowStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSupplies).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRetailPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPurchasePrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSupplyQty).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage Tab;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Label label1;
        private ComboBox cmbPharmacy;
        private Button btnRefreshAll;
        private DataGridView dgvAnalogs;
        private DataGridView dataGridViewMedication;
        private TextBox txtSearch;
        private Label label2;
        private DataGridView dgvNetworkStock;
        private Label label4;
        private Label label3;
        private Button btnSearch;
        private ComboBox cmbManufacturer;
        private TextBox txtMedName;
        private NumericUpDown numMedPrice;
        private CheckBox chkIsPrescription;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Button btnDeleteMed;
        private Button btnUpdateMed;
        private Button btnAddMed;
        private Label label9;
        private Label label11;
        private TextBox txtCustomerSearch;
        private NumericUpDown numSaleQty;
        private Label label10;
        private ComboBox cmbSaleItem;
        private Button btnFindCustomer;
        private Button btnDeleteCustomer;
        private Button btnUpdateCustomer;
        private Button btnAddCustomer;
        private Label labelDiscountClient;
        private Label label12;
        private Label label14;
        private DataGridView dgvOrders;
        private Label label15;
        private ComboBox cmbResItem;
        private ComboBox cmbResStatus;
        private Label label17;
        private TextBox txtResCustomer;
        private Label label16;
        private Button btnCancelRes;
        private Button btnRedeemRes;
        private Button btnDeleteRes;
        private Button btnUpdateRes;
        private Button btnCreateRes;
        private DateTimePicker dtpResExpiry;
        private Label label18;
        private DataGridView dgvReservations;
        private Label label19;
        private ComboBox cmbPharmacist;
        private Label label21;
        private ComboBox cmbSupplier;
        private Label label20;
        private Button btnRegisterSupply;
        private Label label26;
        private Label label25;
        private Label label24;
        private Label label23;
        private Label label22;
        private ComboBox cmbSupplyItem;
        private NumericUpDown numPurchasePrice;
        private NumericUpDown numSupplyQty;
        private TextBox txtTtn;
        private Label label27;
        private DataGridView dgvSupplies;
        private NumericUpDown numRetailPrice;
        private Button btnBuildReport;
        private DateTimePicker dtpTo;
        private DateTimePicker dtpFrom;
        private Label label29;
        private Label label28;
        private Label lblReportSummary;
        private DataGridView dgvLowStock;
        private Label label30;
    }
}
