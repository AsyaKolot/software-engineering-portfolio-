using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Lab02.Domain.Entities;
using Lab02.Domain.Interfaces;

namespace UI
{
    public partial class MainForm : Form
    {
        private readonly IRecreationService _service;
        private int _selectedBookingId;
        private int _selectedCabinId;
        private int _selectedGuestId;
        private int _selectedStaffId;
        private int _selectedServiceId;

        public MainForm(IRecreationService service)
        {
            _service = service;
            InitializeComponent();
            SetupControlsAndGrids();
            InitializeAdditionalEvents();
            LoadAllData();
        }

        private void SetupControlsAndGrids()
        {
            cmbBookingStatus.Items.Clear();
            cmbBookingStatus.Items.AddRange(new object[] { "Підтверджено", "Заселено", "Завершено", "Скасовано" });
            cmbBookingStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCabinStatus.Items.Clear();
            cmbCabinStatus.Items.AddRange(new object[] { "Доступний", "Заброньовано", "Сушіння сауни", "Прибирання" });
            cmbCabinStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStaffRole.Items.Clear();
            cmbStaffRole.Items.AddRange(new object[] { "Ресепшн", "Хаускіпінг", "Технік", "Майстер прокату", "Кухар", "Охоронець" });
            cmbStaffRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStaffShift.Items.Clear();
            cmbStaffShift.Items.AddRange(new object[] { "Ранкова", "Денна", "Вечірня" });
            cmbStaffShift.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStaffStatus.Items.Clear();
            cmbStaffStatus.Items.AddRange(new object[] { "На зміні", "На виїзді", "Вихідний" });
            cmbStaffStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBookingCabin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBookingGuest.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServiceBooking.DropDownStyle = ComboBoxStyle.DropDownList;
            ConfigureGrid(gridBookings);
            ConfigureGrid(gridCabins);
            ConfigureGrid(gridGuests);
            ConfigureGrid(gridLinqResults);
            ConfigureGrid(gridStaff);
            ConfigureGrid(gridServices);
        }

        private void ConfigureGrid(DataGridView grid)
        {
            grid.ForeColor = Color.Black;
            grid.BackgroundColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.Black;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.Gainsboro;
            grid.EnableHeadersVisualStyles = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
        }

        private void InitializeAdditionalEvents()
        {
            gridBookings.CellClick += (s, e) => FillBookingFromSelectedRow();
            gridBookings.SelectionChanged += (s, e) => FillBookingFromSelectedRow();
            gridCabins.CellClick += (s, e) => FillCabinFromSelectedRow();
            gridCabins.SelectionChanged += (s, e) => FillCabinFromSelectedRow();
            gridGuests.CellClick += (s, e) => FillGuestFromSelectedRow();
            gridGuests.SelectionChanged += (s, e) => FillGuestFromSelectedRow();
            gridStaff.CellClick += (s, e) => FillStaffFromSelectedRow();
            gridStaff.SelectionChanged += (s, e) => FillStaffFromSelectedRow();
            gridServices.CellClick += (s, e) => FillServiceFromSelectedRow();
            gridServices.SelectionChanged += (s, e) => FillServiceFromSelectedRow();
            btnBookingNew.Click += (s, e) => ClearBookingForm();
            btnBookingSave.Click += BtnBookingSave_Click;
            btnBookingDelete.Click += BtnBookingDelete_Click;
            btnRefreshAll.Click += (s, e) => LoadAllData();
        }

        private void LoadAllData()
        {
            try
            {
                var cabins = _service.GetAllCabins();
                var guests = _service.GetAllGuests();
                var bookings = _service.GetAllBookings();
                var staff = _service.GetAllStaff();
                var services = _service.GetAllAdditionalServices();
                cmbBookingCabin.DataSource = null;
                cmbBookingCabin.DataSource = cabins.Select(c => new
                {
                    c.Id,
                    Display = $"{c.Code} — {c.Name} ({c.OperationalStatus})"
                }).ToList();
                cmbBookingCabin.DisplayMember = "Display";
                cmbBookingCabin.ValueMember = "Id";
                cmbBookingGuest.DataSource = null;
                cmbBookingGuest.DataSource = guests;
                cmbBookingGuest.DisplayMember = "FullName";
                cmbBookingGuest.ValueMember = "Id";
                cmbServiceBooking.DataSource = null;
                cmbServiceBooking.DataSource = bookings.Select(b => new
                {
                    b.Id,
                    Display = $"#{b.Id} — {(b.Cabin != null ? b.Cabin.Code : "")} ({(b.Guest != null ? b.Guest.FullName : "")})"
                }).ToList();
                cmbServiceBooking.DisplayMember = "Display";
                cmbServiceBooking.ValueMember = "Id";
                gridCabins.DataSource = cabins.Select(c => new
                {
                    c.Id,
                    Код = c.Code,
                    Назва = c.Name,
                    Місткість = c.Capacity,
                    ЦінаЗаНіч = c.PricePerNight,
                    Стан = c.OperationalStatus,
                    КартаІнвентарю = c.InventoryCard
                }).ToList();
                gridGuests.DataSource = guests.Select(g => new
                {
                    g.Id,
                    ПІБ = g.FullName,
                    Телефон = g.Phone,
                    Документ = g.DocumentNumber
                }).ToList();
                gridBookings.DataSource = bookings.Select(b => new
                {
                    b.Id,
                    Будиночок = b.Cabin != null ? $"{b.Cabin.Code} — {b.Cabin.Name}" : string.Empty,
                    Гість = b.Guest != null ? b.Guest.FullName : string.Empty,
                    Заїзд = b.CheckInDate.ToShortDateString(),
                    Виїзд = b.CheckOutDate.ToShortDateString(),
                    Передоплата = b.PrepaymentAmount,
                    Статус = b.Status,
                    Спецзапити = b.SpecialRequests
                }).ToList();
                gridStaff.DataSource = staff.Select(s => new
                {
                    s.Id,
                    ПІБ = s.FullName,
                    Посада = s.Role,
                    Зміна = s.Shift,
                    Статус = s.Status
                }).ToList();
                gridServices.DataSource = services.Select(s => new
                {
                    s.Id,
                    Бронювання = s.Booking != null && s.Booking.Cabin != null ? $"{s.Booking.Cabin.Code} ({s.Booking.Guest?.FullName})" : $"#{s.BookingId}",
                    ПослугаАбоІнвентар = s.ServiceName,
                    Вартість = s.Price,
                    Видано = s.IssuedAt.ToString("dd.MM HH:mm"),
                    Повернено = s.IsReturned ? "Так" : "Ні (на руках)"
                }).ToList();
                SetIdColumnWidth(gridCabins);
                SetIdColumnWidth(gridGuests);
                SetIdColumnWidth(gridBookings);
                SetIdColumnWidth(gridStaff);
                SetIdColumnWidth(gridServices);
                ClearBookingForm();
                ClearCabinForm();
                ClearGuestForm();
                ClearStaffForm();
                ClearServiceForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка завантаження", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetIdColumnWidth(DataGridView grid)
        {
            if (grid.Columns != null && grid.Columns.Contains("Id") && grid.Columns["Id"] != null)
            {
                grid.Columns["Id"]!.FillWeight = 25;
            }
        }

        private void FillBookingFromSelectedRow()
        {
            if (gridBookings.CurrentRow == null)
            {
                return;
            }
            if (gridBookings.CurrentRow.Cells["Id"].Value is int id)
            {
                var booking = _service.GetAllBookings().FirstOrDefault(b => b.Id == id);
                if (booking != null)
                {
                    _selectedBookingId = booking.Id;
                    cmbBookingCabin.SelectedValue = booking.CabinId;
                    cmbBookingGuest.SelectedValue = booking.GuestId;
                    dtCheckIn.Value = booking.CheckInDate;
                    dtCheckOut.Value = booking.CheckOutDate;
                    numPrepayment.Value = booking.PrepaymentAmount;
                    cmbBookingStatus.SelectedItem = booking.Status;
                    txtSpecialRequests.Text = booking.SpecialRequests;
                }
            }
        }

        private void ClearBookingForm()
        {
            _selectedBookingId = 0;
            if (cmbBookingCabin.Items.Count > 0) cmbBookingCabin.SelectedIndex = 0;
            if (cmbBookingGuest.Items.Count > 0) cmbBookingGuest.SelectedIndex = 0;
            dtCheckIn.Value = DateTime.Today.AddDays(1);
            dtCheckOut.Value = DateTime.Today.AddDays(2);
            numPrepayment.Value = 0;
            if (cmbBookingStatus.Items.Count > 0) cmbBookingStatus.SelectedIndex = 0;
            txtSpecialRequests.Text = string.Empty;
        }

        private void BtnBookingSave_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cmbBookingCabin.SelectedValue == null || cmbBookingGuest.SelectedValue == null)
                {
                    MessageBox.Show("Оберіть будиночок та гостя.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var booking = new Booking
                {
                    Id = _selectedBookingId,
                    CabinId = (int)cmbBookingCabin.SelectedValue,
                    GuestId = (int)cmbBookingGuest.SelectedValue,
                    CheckInDate = dtCheckIn.Value.Date,
                    CheckOutDate = dtCheckOut.Value.Date,
                    PrepaymentAmount = numPrepayment.Value,
                    Status = cmbBookingStatus.SelectedItem?.ToString() ?? "Підтверджено",
                    SpecialRequests = txtSpecialRequests.Text.Trim()
                };
                _service.SaveBooking(booking, _selectedBookingId == 0);
                LoadAllData();
                MessageBox.Show("Бронювання успішно збережено.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка збереження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnBookingDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedBookingId == 0)
            {
                MessageBox.Show("Оберіть рядок у таблиці для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var confirm = MessageBox.Show("Ви дійсно бажаєте видалити обране бронювання?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _service.DeleteBooking(_selectedBookingId);
                    LoadAllData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Помилка видалення", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FillCabinFromSelectedRow()
        {
            if (gridCabins.CurrentRow == null)
            {
                return;
            }
            if (gridCabins.CurrentRow.Cells["Id"].Value is int id)
            {
                var cabin = _service.GetAllCabins().FirstOrDefault(c => c.Id == id);
                if (cabin != null)
                {
                    _selectedCabinId = cabin.Id;
                    txtCabinCode.Text = cabin.Code;
                    txtCabinName.Text = cabin.Name;
                    numCabinCapacity.Value = cabin.Capacity;
                    numCabinPrice.Value = cabin.PricePerNight;
                    cmbCabinStatus.SelectedItem = cabin.OperationalStatus;
                    txtCabinInventory.Text = cabin.InventoryCard;
                }
            }
        }

        private void ClearCabinForm()
        {
            _selectedCabinId = 0;
            txtCabinCode.Text = string.Empty;
            txtCabinName.Text = string.Empty;
            numCabinCapacity.Value = 2;
            numCabinPrice.Value = 1500;
            if (cmbCabinStatus.Items.Count > 0) cmbCabinStatus.SelectedIndex = 0;
            txtCabinInventory.Text = string.Empty;
        }

        private void FillGuestFromSelectedRow()
        {
            if (gridGuests.CurrentRow == null)
            {
                return;
            }
            if (gridGuests.CurrentRow.Cells["Id"].Value is int id)
            {
                var guest = _service.GetAllGuests().FirstOrDefault(g => g.Id == id);
                if (guest != null)
                {
                    _selectedGuestId = guest.Id;
                    txtGuestName.Text = guest.FullName;
                    txtGuestPhone.Text = guest.Phone;
                    txtGuestDoc.Text = guest.DocumentNumber;
                }
            }
        }

        private void ClearGuestForm()
        {
            _selectedGuestId = 0;
            txtGuestName.Text = string.Empty;
            txtGuestPhone.Text = string.Empty;
            txtGuestDoc.Text = string.Empty;
        }

        private void FillStaffFromSelectedRow()
        {
            if (gridStaff.CurrentRow == null)
            {
                return;
            }
            if (gridStaff.CurrentRow.Cells["Id"].Value is int id)
            {
                var member = _service.GetAllStaff().FirstOrDefault(s => s.Id == id);
                if (member != null)
                {
                    _selectedStaffId = member.Id;
                    txtStaffName.Text = member.FullName;
                    cmbStaffRole.SelectedItem = member.Role;
                    cmbStaffShift.SelectedItem = member.Shift;
                    cmbStaffStatus.SelectedItem = member.Status;
                }
            }
        }

        private void ClearStaffForm()
        {
            _selectedStaffId = 0;
            txtStaffName.Text = string.Empty;
            if (cmbStaffRole.Items.Count > 0) cmbStaffRole.SelectedIndex = 0;
            if (cmbStaffShift.Items.Count > 0) cmbStaffShift.SelectedIndex = 0;
            if (cmbStaffStatus.Items.Count > 0) cmbStaffStatus.SelectedIndex = 0;
        }

        private void FillServiceFromSelectedRow()
        {
            if (gridServices.CurrentRow == null)
            {
                return;
            }
            if (gridServices.CurrentRow.Cells["Id"].Value is int id)
            {
                var item = _service.GetAllAdditionalServices().FirstOrDefault(s => s.Id == id);
                if (item != null)
                {
                    _selectedServiceId = item.Id;
                    cmbServiceBooking.SelectedValue = item.BookingId;
                    txtServiceName.Text = item.ServiceName;
                    numServicePrice.Value = item.Price;
                }
            }
        }

        private void ClearServiceForm()
        {
            _selectedServiceId = 0;
            if (cmbServiceBooking.Items.Count > 0) cmbServiceBooking.SelectedIndex = 0;
            txtServiceName.Text = string.Empty;
            numServicePrice.Value = 0;
        }

        private void cmbBookingCabin_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cmbBookingGuest_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void dtCheckIn_ValueChanged(object sender, EventArgs e)
        {
        }

        private void dtCheckOut_ValueChanged(object sender, EventArgs e)
        {
        }

        private void numPrepayment_ValueChanged(object sender, EventArgs e)
        {
        }

        private void cmbBookingStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void txtSpecialRequests_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnRefreshAll_Click(object sender, EventArgs e)
        {
            LoadAllData();
        }

        private void txtCabinCode_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtCabinName_TextChanged(object sender, EventArgs e)
        {
        }

        private void numCabinCapacity_ValueChanged(object sender, EventArgs e)
        {
        }

        private void numCabinPrice_ValueChanged(object sender, EventArgs e)
        {
        }

        private void cmbCabinStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void btnCabinNew_Click(object sender, EventArgs e)
        {
            ClearCabinForm();
        }

        private void btnCabinSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCabinCode.Text) || string.IsNullOrWhiteSpace(txtCabinName.Text))
                {
                    MessageBox.Show("Заповніть код та назву будиночка.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var cabin = new Cabin
                {
                    Id = _selectedCabinId,
                    Code = txtCabinCode.Text.Trim(),
                    Name = txtCabinName.Text.Trim(),
                    Capacity = (int)numCabinCapacity.Value,
                    PricePerNight = numCabinPrice.Value,
                    OperationalStatus = cmbCabinStatus.SelectedItem?.ToString() ?? "Доступний",
                    InventoryCard = txtCabinInventory.Text.Trim()
                };
                if (_selectedCabinId == 0)
                {
                    _service.AddCabin(cabin);
                }
                else
                {
                    _service.UpdateCabin(cabin);
                }
                LoadAllData();
                MessageBox.Show("Дані будиночка та карту інвентарю збережено.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка збереження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCabinDelete_Click(object sender, EventArgs e)
        {
            if (_selectedCabinId == 0)
            {
                MessageBox.Show("Оберіть рядок у таблиці для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var confirm = MessageBox.Show("Видалити цей будиночок з бази?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _service.DeleteCabin(_selectedCabinId);
                    LoadAllData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Помилка видалення", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtGuestName_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtGuestPhone_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtGuestDoc_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnGuestNew_Click(object sender, EventArgs e)
        {
            ClearGuestForm();
        }

        private void btnGuestSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtGuestName.Text) || string.IsNullOrWhiteSpace(txtGuestPhone.Text))
                {
                    MessageBox.Show("Заповніть ПІБ та номер телефону гостя.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var guest = new Guest
                {
                    Id = _selectedGuestId,
                    FullName = txtGuestName.Text.Trim(),
                    Phone = txtGuestPhone.Text.Trim(),
                    DocumentNumber = txtGuestDoc.Text.Trim()
                };
                if (_selectedGuestId == 0)
                {
                    _service.AddGuest(guest);
                }
                else
                {
                    _service.UpdateGuest(guest);
                }
                LoadAllData();
                MessageBox.Show("Дані гостя збережено.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка збереження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuestDelete_Click(object sender, EventArgs e)
        {
            if (_selectedGuestId == 0)
            {
                MessageBox.Show("Оберіть рядок у таблиці для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var confirm = MessageBox.Show("Видалити картку гостя?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _service.DeleteGuest(_selectedGuestId);
                    LoadAllData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Помилка видалення", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var list = _service.GetActiveBookingsWithSpecialRequestsLinq();
            gridLinqResults.DataSource = list.Select(b => new
            {
                b.Id,
                Будиночок = b.Cabin != null ? b.Cabin.Name : string.Empty,
                Гість = b.Guest != null ? b.Guest.FullName : string.Empty,
                Заїзд = b.CheckInDate.ToShortDateString(),
                Спецзапит = b.SpecialRequests
            }).ToList();
            SetIdColumnWidth(gridLinqResults);
            lblLinqInfo.Text = $"Знайдено активних бронювань зі спецзапитами: {list.Count}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var list = _service.GetBlockedOrUnavailableCabinsLinq();
            gridLinqResults.DataSource = list.Select(c => new
            {
                c.Id,
                Код = c.Code,
                Назва = c.Name,
                Стан = c.OperationalStatus
            }).ToList();
            SetIdColumnWidth(gridLinqResults);
            lblLinqInfo.Text = $"Знайдено закритих будиночків (сушіння сауни / прибирання): {list.Count}";
        }

        private void gridLinqResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void gridGuests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void gridCabins_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void gridBookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnStaffNew_Click(object sender, EventArgs e)
        {
            ClearStaffForm();
        }

        private void btnStaffSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtStaffName.Text))
                {
                    MessageBox.Show("Введіть ПІБ працівника.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var member = new StaffMember
                {
                    Id = _selectedStaffId,
                    FullName = txtStaffName.Text.Trim(),
                    Role = cmbStaffRole.SelectedItem?.ToString() ?? "Ресепшн",
                    Shift = cmbStaffShift.SelectedItem?.ToString() ?? "Ранкова",
                    Status = cmbStaffStatus.SelectedItem?.ToString() ?? "На зміні"
                };
                if (_selectedStaffId == 0)
                {
                    _service.AddStaffMember(member);
                }
                else
                {
                    _service.UpdateStaffMember(member);
                }
                LoadAllData();
                MessageBox.Show("Дані працівника збережено.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка збереження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnStaffDelete_Click(object sender, EventArgs e)
        {
            if (_selectedStaffId == 0)
            {
                MessageBox.Show("Оберіть працівника у таблиці.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var confirm = MessageBox.Show("Видалити запис працівника?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _service.DeleteStaffMember(_selectedStaffId);
                    LoadAllData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Помилка видалення", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cmbStaffStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cmbStaffShift_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cmbStaffRole_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void txtStaffName_TextChanged(object sender, EventArgs e)
        {
        }

        private void cmbServiceBooking_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void txtServiceName_TextChanged(object sender, EventArgs e)
        {
        }

        private void numServicePrice_ValueChanged(object sender, EventArgs e)
        {
        }

        private void btnServiceAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbServiceBooking.SelectedValue == null || string.IsNullOrWhiteSpace(txtServiceName.Text))
                {
                    MessageBox.Show("Оберіть бронювання та введіть назву послуги чи інвентарю.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var serviceItem = new AdditionalService
                {
                    BookingId = (int)cmbServiceBooking.SelectedValue,
                    ServiceName = txtServiceName.Text.Trim(),
                    Price = numServicePrice.Value,
                    IssuedAt = DateTime.Now,
                    IsReturned = false
                };
                _service.AddAdditionalService(serviceItem);
                LoadAllData();
                MessageBox.Show("Послугу / прокат інвентарю оформлено.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка збереження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnServiceReturn_Click(object sender, EventArgs e)
        {
            if (_selectedServiceId == 0)
            {
                MessageBox.Show("Оберіть рядок у таблиці послуг для відмітки повернення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                _service.MarkServiceReturned(_selectedServiceId);
                LoadAllData();
                MessageBox.Show("Повернення інвентарю зафіксовано.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnServiceDelete_Click(object sender, EventArgs e)
        {
            if (_selectedServiceId == 0)
            {
                MessageBox.Show("Оберіть рядок у таблиці для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var confirm = MessageBox.Show("Видалити запис про послугу?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _service.DeleteAdditionalService(_selectedServiceId);
                    LoadAllData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Помилка видалення", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLinqTasks_Click(object sender, EventArgs e)
        {
            var tasks = _service.GetAllStaffTasks();
            gridLinqResults.DataSource = tasks.Select(t => new
            {
                t.Id,
                Працівник = t.StaffMember != null ? $"{t.StaffMember.FullName} ({t.StaffMember.Role})" : string.Empty,
                Будиночок = t.Cabin != null ? $"{t.Cabin.Code} — {t.Cabin.Name}" : string.Empty,
                Завдання = t.Description,
                Час = t.ScheduledTime.ToString("HH:mm"),
                Статус = t.Status
            }).ToList();
            SetIdColumnWidth(gridLinqResults);
            lblLinqInfo.Text = $"Завдань персоналу на зміну: {tasks.Count}";
        }

        private void txtCabinInventory_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnBookingNew_Click(object sender, EventArgs e)
        {

        }
    }
}