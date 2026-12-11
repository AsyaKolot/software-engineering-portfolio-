using Services.DTOs;
using Services.Interfaces;

namespace UI;

public partial class Form1 : Form
{
    private readonly ICatalogService _catalogService;
    private readonly ISalesService _salesService;
    private readonly IReservationService _reservationService;
    private readonly ISupplyService _supplyService;
    private readonly IReportService _reportService;
    private List<ProductSearchDto> _catalogItems = new();
    private CustomerInfoDto? _selectedCustomer;
    private bool _isInitializing = true;

    public Form1(
        ICatalogService catalogService,
        ISalesService salesService,
        IReservationService reservationService,
        ISupplyService supplyService,
        IReportService reportService)
    {
        _catalogService = catalogService;
        _salesService = salesService;
        _reservationService = reservationService;
        _supplyService = supplyService;
        _reportService = reportService;
        InitializeComponent();
        ConfigureGrids();
        this.Load += Form1_Load;
        this.FormClosed += (s, e) =>
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            Application.Exit();
            Environment.Exit(0);
        };
        dataGridViewMedication.SelectionChanged += DataGridViewMedication_SelectionChanged;
        dgvOrders.SelectionChanged += DgvOrders_SelectionChanged;
        dgvReservations.SelectionChanged += DgvReservations_SelectionChanged;
    }

    private int CurrentPharmacyId => cmbPharmacy.SelectedValue is int id ? id : 0;

    private void ConfigureGrids()
    {
        foreach (var grid in new[]
        {
            dataGridViewMedication, dgvAnalogs, dgvNetworkStock,
            dgvOrders, dgvReservations, dgvSupplies, dgvLowStock
        })
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.RowHeadersVisible = false;
            grid.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            var menu = new ContextMenuStrip();
            var copyCellItem = new ToolStripMenuItem("Копіювати значення (Ctrl+C)");
            copyCellItem.Click += (_, _) => CopyFromGrid(grid, extractPhoneOnly: false);

            var copyPhoneItem = new ToolStripMenuItem("Копіювати лише телефон / картку");
            copyPhoneItem.Click += (_, _) => CopyFromGrid(grid, extractPhoneOnly: true);

            menu.Items.Add(copyCellItem);
            menu.Items.Add(copyPhoneItem);
            grid.ContextMenuStrip = menu;

            grid.CellMouseDown += (_, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    grid.ClearSelection();
                    grid.CurrentCell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Selected = true;
                }
            };

            grid.KeyDown += (_, e) =>
            {
                if (e.Control && e.KeyCode == Keys.C)
                {
                    CopyFromGrid(grid, extractPhoneOnly: false);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };
        }

        dgvOrders.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && dgvOrders.Rows[e.RowIndex].DataBoundItem is OrderListItemDto order)
            {
                string value = ExtractIdentifier(order.CustomerInfo);
                if (!string.IsNullOrEmpty(value))
                {
                    txtCustomerSearch.Text = value;
                    btnFindCustomer_Click(this, EventArgs.Empty);
                }
            }
        };

        dgvReservations.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && dgvReservations.Rows[e.RowIndex].DataBoundItem is ReservationListItemDto res)
            {
                string value = ExtractIdentifier(res.CustomerInfo);
                if (!string.IsNullOrEmpty(value))
                    txtResCustomer.Text = value;
            }
        };
    }

    private static string ExtractIdentifier(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return string.Empty;
        int openParen = raw.IndexOf('(');
        int closeParen = raw.IndexOf(')');
        if (openParen >= 0 && closeParen > openParen)
            return raw.Substring(openParen + 1, closeParen - openParen - 1).Trim();
        return raw.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? raw.Trim();
    }

    private static void SafeCopyToClipboard(string text)
    {
        if (string.IsNullOrEmpty(text))
            return;
        try
        {
            Clipboard.SetDataObject(text, true, 5, 50);
        }
        catch
        {
            Clipboard.SetText(text);
        }
    }

    private static void CopyFromGrid(DataGridView grid, bool extractPhoneOnly)
    {
        if (grid.CurrentCell?.Value == null)
            return;
        string text = grid.CurrentCell.Value.ToString() ?? string.Empty;
        if (extractPhoneOnly)
            text = ExtractIdentifier(text);
        SafeCopyToClipboard(text);
    }

    private async void Form1_Load(object? sender, EventArgs e)
    {
        try
        {
            _isInitializing = true;
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;
            dtpResExpiry.Value = DateTime.Now.AddHours(24);
            labelDiscountClient.Text = "0% (без картки)";
            var pharmacies = await _catalogService.GetPharmaciesAsync();
            BindComboBox(cmbPharmacy, pharmacies);
            var manufacturers = await _catalogService.GetManufacturersAsync();
            BindComboBox(cmbManufacturer, manufacturers);
            var suppliers = await _catalogService.GetSuppliersAsync();
            BindComboBox(cmbSupplier, suppliers);
            var statuses = await _reservationService.GetStatusesAsync();
            BindComboBox(cmbResStatus, statuses);
            _isInitializing = false;
            if (CurrentPharmacyId > 0)
                await RefreshAllDataAsync();
        }
        catch (Exception ex)
        {
            _isInitializing = false;
            ShowError("Помилка завантаження початкових даних", ex);
        }
    }

    private static void BindComboBox<T>(ComboBox comboBox, List<T> items, string displayMember = "Name", string valueMember = "Id")
    {
        comboBox.DataSource = null;
        comboBox.DisplayMember = displayMember;
        comboBox.ValueMember = valueMember;
        comboBox.DataSource = items;
    }

    private async Task RefreshAllDataAsync()
    {
        int pharmacyId = CurrentPharmacyId;
        if (pharmacyId <= 0)
            return;
        var pharmacists = await _catalogService.GetPharmacistsAsync(pharmacyId);
        BindComboBox(cmbPharmacist, pharmacists);
        await LoadCatalogAsync();
        await LoadOrdersAsync();
        await LoadReservationsAsync();
        await LoadSuppliesAsync();
        await BuildReportAsync();
    }

    private async Task LoadCatalogAsync()
    {
        int pharmacyId = CurrentPharmacyId;
        if (pharmacyId <= 0)
            return;
        _catalogItems = await _catalogService.SearchCatalogAsync(pharmacyId, txtSearch.Text);
        dataGridViewMedication.DataSource = null;
        dataGridViewMedication.DataSource = _catalogItems;
        var saleItems = _catalogItems
            .Select((item, index) => new
            {
                Index = index,
                Display = $"{item.Name} ({item.Price:N2} грн | Залишок: {item.CurrentPharmacyStock})"
            })
            .ToList();
        BindComboBox(cmbSaleItem, saleItems, "Display", "Index");
        BindComboBox(cmbResItem, saleItems.ToList(), "Display", "Index");
        BindComboBox(cmbSupplyItem, saleItems.ToList(), "Display", "Index");
    }

    private ProductSearchDto? GetSelectedCatalogItem(ComboBox combo)
    {
        if (combo.SelectedValue is int idx && idx >= 0 && idx < _catalogItems.Count)
            return _catalogItems[idx];
        return null;
    }

    private async void DataGridViewMedication_SelectionChanged(object? sender, EventArgs e)
    {
        if (dataGridViewMedication.CurrentRow?.DataBoundItem is not ProductSearchDto selected)
            return;
        txtMedName.Text = selected.Name;
        if (selected.ManufacturerId > 0)
            cmbManufacturer.SelectedValue = selected.ManufacturerId;
        numMedPrice.Value = Math.Clamp(selected.Price, numMedPrice.Minimum, numMedPrice.Maximum);
        chkIsPrescription.Checked = selected.IsPrescription;
        try
        {
            if (selected.MedicationId.HasValue)
            {
                var analogs = await _catalogService.GetAnalogsAsync(CurrentPharmacyId, selected.MedicationId.Value);
                dgvAnalogs.DataSource = analogs;
            }
            else
            {
                dgvAnalogs.DataSource = null;
            }
            var networkStock = await _catalogService.GetNetworkStockAsync(selected.MedicationId, selected.ProductId);
            dgvNetworkStock.DataSource = networkStock;
        }
        catch (Exception ex)
        {
            ShowError("Помилка завантаження аналогів/залишків", ex);
        }
    }

    private async void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            await LoadCatalogAsync();
        }
        catch (Exception ex)
        {
            ShowError("Помилка пошуку", ex);
        }
    }

    private async void btnAddMed_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtMedName.Text))
            {
                MessageBox.Show("Введіть назву препарату.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbManufacturer.SelectedValue is not int manufacturerId)
            {
                MessageBox.Show("Оберіть виробника.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await _catalogService.SaveMedicationAsync(new SaveMedicationDto
            {
                MedicationId = null,
                TradeName = txtMedName.Text.Trim(),
                ManufacturerId = manufacturerId,
                Price = numMedPrice.Value,
                IsPrescription = chkIsPrescription.Checked
            });
            await LoadCatalogAsync();
            MessageBox.Show("Препарат успішно додано.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Не вдалося додати препарат", ex);
        }
    }

    private async void btnUpdateMed_Click(object sender, EventArgs e)
    {
        try
        {
            if (dataGridViewMedication.CurrentRow?.DataBoundItem is not ProductSearchDto selected || !selected.MedicationId.HasValue)
            {
                MessageBox.Show("Оберіть препарат у таблиці для оновлення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbManufacturer.SelectedValue is not int manufacturerId)
                return;
            await _catalogService.SaveMedicationAsync(new SaveMedicationDto
            {
                MedicationId = selected.MedicationId.Value,
                TradeName = txtMedName.Text.Trim(),
                ManufacturerId = manufacturerId,
                Price = numMedPrice.Value,
                IsPrescription = chkIsPrescription.Checked
            });
            await LoadCatalogAsync();
            MessageBox.Show("Дані препарату оновлено.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Не вдалося оновити препарат", ex);
        }
    }

    private async void btnDeleteMed_Click(object sender, EventArgs e)
    {
        try
        {
            if (dataGridViewMedication.CurrentRow?.DataBoundItem is not ProductSearchDto selected || !selected.MedicationId.HasValue)
            {
                MessageBox.Show("Оберіть препарат у таблиці для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirm = MessageBox.Show(
                $"Видалити препарат «{selected.Name}»?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;
            await _catalogService.DeleteMedicationAsync(selected.MedicationId.Value);
            await LoadCatalogAsync();
        }
        catch (Exception ex)
        {
            ShowError("Не вдалося видалити препарат", ex);
        }
    }

    private async Task LoadOrdersAsync()
    {
        int pharmacyId = CurrentPharmacyId;
        if (pharmacyId <= 0)
            return;
        var orders = await _salesService.GetPharmacyOrdersAsync(pharmacyId);
        dgvOrders.DataSource = orders;
    }

    private void DgvOrders_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvOrders.CurrentRow?.DataBoundItem is OrderListItemDto order)
        {
            numSaleQty.Value = Math.Clamp(order.Quantity, numSaleQty.Minimum, numSaleQty.Maximum);
        }
    }

    private async void btnFindCustomer_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtCustomerSearch.Text))
            {
                _selectedCustomer = null;
                labelDiscountClient.Text = "0% (без картки)";
                return;
            }
            _selectedCustomer = await _salesService.FindCustomerAsync(txtCustomerSearch.Text.Trim());
            if (_selectedCustomer == null)
            {
                labelDiscountClient.Text = "Клієнта не знайдено";
                MessageBox.Show("Клієнта з таким номером картки або телефоном не знайдено.", "Пошук клієнта", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                labelDiscountClient.Text = $"{_selectedCustomer.DiscountPercentage:N0}% (Картка: {_selectedCustomer.CardNumber})";
            }
        }
        catch (Exception ex)
        {
            ShowError("Помилка пошуку клієнта", ex);
        }
    }

    private async void btnAddCustomer_Click(object sender, EventArgs e)
    {
        try
        {
            var selectedItem = GetSelectedCatalogItem(cmbSaleItem);
            if (selectedItem == null)
            {
                MessageBox.Show("Оберіть товар для продажу.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var receipt = await _salesService.ProcessSaleAsync(new CreateSaleDto
            {
                PharmacyId = CurrentPharmacyId,
                CustomerId = _selectedCustomer?.CustomerId,
                MedicationId = selectedItem.MedicationId,
                ProductId = selectedItem.ProductId,
                Quantity = (int)numSaleQty.Value
            });

            await LoadCatalogAsync();
            await LoadOrdersAsync();
            await BuildReportAsync();
        }
        catch (Exception ex)
        {
            ShowError("Помилка оформлення продажу", ex);
        }
    }

    private async void btnUpdateCustomer_Click(object sender, EventArgs e)
    {
        try
        {
            if (dgvOrders.CurrentRow?.DataBoundItem is not OrderListItemDto order)
            {
                MessageBox.Show("Оберіть продаж у таблиці праворуч для оновлення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await _salesService.UpdateOrderQuantityAsync(order.OrderId, (int)numSaleQty.Value);
            await LoadCatalogAsync();
            await LoadOrdersAsync();
            await BuildReportAsync();
            MessageBox.Show("Кількість у чеку оновлено.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Не вдалося оновити чек", ex);
        }
    }

    private async void btnDeleteCustomer_Click(object sender, EventArgs e)
    {
        try
        {
            if (dgvOrders.CurrentRow?.DataBoundItem is not OrderListItemDto order)
            {
                MessageBox.Show("Оберіть продаж у таблиці праворуч для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var confirm = MessageBox.Show(
                $"Видалити чек №{order.OrderId} ({order.ItemName}) та повернути товар на склад?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;
            await _salesService.DeleteOrderAsync(order.OrderId);
            await LoadCatalogAsync();
            await LoadOrdersAsync();
            await BuildReportAsync();
        }
        catch (Exception ex)
        {
            ShowError("Не вдалося видалити чек", ex);
        }
    }

    private async Task LoadReservationsAsync()
    {
        int pharmacyId = CurrentPharmacyId;
        if (pharmacyId <= 0)
            return;
        var reservations = await _reservationService.GetPharmacyReservationsAsync(pharmacyId);
        dgvReservations.DataSource = reservations;
    }

    private void DgvReservations_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvReservations.CurrentRow?.DataBoundItem is not ReservationListItemDto res)
            return;
        if (res.StatusId > 0)
            cmbResStatus.SelectedValue = res.StatusId;
        if (res.ExpiresAt >= dtpResExpiry.MinDate && res.ExpiresAt <= dtpResExpiry.MaxDate)
            dtpResExpiry.Value = res.ExpiresAt;
    }

    private async void btnCreateRes_Click(object sender, EventArgs e)
    {
        try
        {
            var selectedItem = GetSelectedCatalogItem(cmbResItem);
            if (selectedItem == null)
            {
                MessageBox.Show("Оберіть товар для бронювання.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtResCustomer.Text))
            {
                MessageBox.Show("Введіть номер картки або телефон клієнта.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var customer = await _salesService.FindCustomerAsync(txtResCustomer.Text.Trim());
            if (customer == null)
            {
                MessageBox.Show("Клієнта не знайдено. Перевірте номер картки чи телефон.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int hoursValid = Math.Max(1, (int)Math.Ceiling((dtpResExpiry.Value - DateTime.Now).TotalHours));
            await _reservationService.CreateReservationAsync(new CreateReservationDto
            {
                PharmacyId = CurrentPharmacyId,
                CustomerId = customer.CustomerId,
                MedicationId = selectedItem.MedicationId,
                ProductId = selectedItem.ProductId,
                HoursValid = hoursValid
            });
            await LoadCatalogAsync();
            await LoadReservationsAsync();
            MessageBox.Show("Бронювання створено.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Помилка створення бронювання", ex);
        }
    }

    private async void btnUpdateRes_Click(object sender, EventArgs e)
    {
        try
        {
            if (dgvReservations.CurrentRow?.DataBoundItem is not ReservationListItemDto res)
            {
                MessageBox.Show("Оберіть бронювання у таблиці.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbResStatus.SelectedValue is not int statusId)
                return;
            await _reservationService.UpdateReservationAsync(new UpdateReservationDto
            {
                ReservationId = res.ReservationId,
                StatusId = statusId,
                ExpiryDatetime = dtpResExpiry.Value
            });
            await LoadReservationsAsync();
            MessageBox.Show("Бронювання оновлено.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Помилка оновлення бронювання", ex);
        }
    }

    private async void btnDeleteRes_Click(object sender, EventArgs e)
    {
        try
        {
            if (dgvReservations.CurrentRow?.DataBoundItem is not ReservationListItemDto res)
                return;
            await _reservationService.DeleteReservationAsync(res.ReservationId);
            await LoadCatalogAsync();
            await LoadReservationsAsync();
        }
        catch (Exception ex)
        {
            ShowError("Помилка видалення бронювання", ex);
        }
    }

    private async void btnRedeemRes_Click(object sender, EventArgs e)
    {
        try
        {
            if (dgvReservations.CurrentRow?.DataBoundItem is not ReservationListItemDto res)
            {
                MessageBox.Show("Оберіть бронювання для викупу.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var receipt = await _reservationService.RedeemReservationAsync(res.ReservationId);

            await LoadReservationsAsync();
            await LoadOrdersAsync();
            await BuildReportAsync();
            MessageBox.Show($"Бронювання №{res.ReservationId} викуплено! Сума: {receipt.TotalSum:N2} грн.", "Викуп завершено", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Помилка викупу бронювання", ex);
        }
    }

    private async void btnCancelRes_Click(object sender, EventArgs e)
    {
        try
        {
            if (dgvReservations.CurrentRow?.DataBoundItem is not ReservationListItemDto res)
                return;
            await _reservationService.CancelReservationAsync(res.ReservationId);
            await LoadCatalogAsync();
            await LoadReservationsAsync();
            MessageBox.Show("Бронювання скасовано, товар повернуто в резерв аптеки.", "Скасовано", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Помилка скасування бронювання", ex);
        }
    }

    private async Task LoadSuppliesAsync()
    {
        int pharmacyId = CurrentPharmacyId;
        if (pharmacyId <= 0)
            return;
        var supplies = await _supplyService.GetRecentSuppliesAsync(pharmacyId);
        dgvSupplies.DataSource = supplies;
    }

    private async void btnRegisterSupply_Click(object sender, EventArgs e)
    {
        try
        {
            var selectedItem = GetSelectedCatalogItem(cmbSupplyItem);
            if (selectedItem == null)
            {
                MessageBox.Show("Оберіть товар для оприбуткування.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbSupplier.SelectedValue is not int supplierId || cmbPharmacist.SelectedValue is not int pharmacistId)
            {
                MessageBox.Show("Оберіть постачальника та фармацевта.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTtn.Text))
            {
                MessageBox.Show("Введіть номер ТТН.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            await _supplyService.RegisterSupplyAsync(new CreateSupplyDto
            {
                PharmacyId = CurrentPharmacyId,
                SupplierId = supplierId,
                PharmacistId = pharmacistId,
                MedicationId = selectedItem.MedicationId,
                ProductId = selectedItem.ProductId,
                TtnNumber = txtTtn.Text.Trim(),
                QuantityReceived = (int)numSupplyQty.Value,
                PurchasePrice = numPurchasePrice.Value,
                RetailPrice = numRetailPrice.Value
            });
            txtTtn.Clear();
            await LoadCatalogAsync();
            await LoadSuppliesAsync();
            await BuildReportAsync();
            MessageBox.Show("Поставку зареєстровано, залишки оновлено.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError("Помилка реєстрації поставки", ex);
        }
    }

    private async Task BuildReportAsync()
    {
        int pharmacyId = CurrentPharmacyId;
        if (pharmacyId <= 0)
            return;
        var report = await _reportService.GetPharmacyReportAsync(
            pharmacyId,
            dtpFrom.Value.Date,
            dtpTo.Value.Date.AddDays(1).AddSeconds(-1));
        lblReportSummary.Text =
            $"Чеків: {report.OrdersCount} | Продано од.: {report.TotalUnitsSold} | Виручка: {report.TotalRevenue:N2} грн";
        dgvLowStock.DataSource = report.LowStockItems;
    }

    private async void btnBuildReport_Click(object sender, EventArgs e)
    {
        try
        {
            await BuildReportAsync();
        }
        catch (Exception ex)
        {
            ShowError("Помилка формування звіту", ex);
        }
    }

    private async void cmbPharmacy_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;
        try
        {
            await RefreshAllDataAsync();
        }
        catch (Exception ex)
        {
            ShowError("Помилка перемикання аптеки", ex);
        }
    }

    private async void btnRefreshAll_Click(object sender, EventArgs e)
    {
        try
        {
            await RefreshAllDataAsync();
        }
        catch (Exception ex)
        {
            ShowError("Помилка оновлення даних", ex);
        }
    }

    private static void ShowError(string title, Exception ex)
    {
        var message = ex.InnerException != null ? $"{ex.Message}\n{ex.InnerException.Message}" : ex.Message;
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    private void label3_Click(object sender, EventArgs e) { }
    private void label9_Click(object sender, EventArgs e) { }
    private void label2_Click(object sender, EventArgs e) { }
    private void lblReportSummary_Click(object sender, EventArgs e) { }
    private void txtSearch_TextChanged(object sender, EventArgs e) { }
    private void txtMedName_TextChanged(object sender, EventArgs e) { }
    private void cmbManufacturer_SelectedIndexChanged(object sender, EventArgs e) { }
    private void numMedPrice_ValueChanged(object sender, EventArgs e) { }
    private void chkIsPrescription_CheckedChanged(object sender, EventArgs e) { }
    private void dgvAnalogs_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    private void dgvNetworkStock_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    private void cmbSaleItem_SelectedIndexChanged(object sender, EventArgs e) { }
    private void numSaleQty_ValueChanged(object sender, EventArgs e) { }
    private void txtCustomerSearch_TextChanged(object sender, EventArgs e) { }
    private void labelDiscountClient_Click(object sender, EventArgs e) { }
    private void txtReceipt_TextChanged(object sender, EventArgs e) { }
    private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    private void cmbResItem_SelectedIndexChanged(object sender, EventArgs e) { }
    private void txtResCustomer_TextChanged(object sender, EventArgs e) { }
    private void cmbResStatus_SelectedIndexChanged(object sender, EventArgs e) { }
    private void dtpResExpiry_ValueChanged(object sender, EventArgs e) { }
    private void dgvReservations_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    private void dgvSupplies_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    private void dgvLowStock_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    private void dtpFrom_ValueChanged(object sender, EventArgs e) { }
    private void dtpTo_ValueChanged(object sender, EventArgs e) { }
    private void numRetailPrice_ValueChanged(object sender, EventArgs e) { }
    private void numPurchasePrice_ValueChanged(object sender, EventArgs e) { }
    private void numSupplyQty_ValueChanged(object sender, EventArgs e) { }
    private void txtTtn_TextChanged(object sender, EventArgs e) { }
    private void cmbSupplyItem_SelectedIndexChanged(object sender, EventArgs e) { }
    private void cmbPharmacist_SelectedIndexChanged(object sender, EventArgs e) { }
    private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e) { }
    private void label30_Click(object sender, EventArgs e) { }
    private void label24_Click(object sender, EventArgs e) { }
}