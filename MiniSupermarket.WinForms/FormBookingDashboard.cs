using Badminton.Contracts;
using System.Globalization;

namespace MiniSupermarket.WinForms;

internal sealed class FormBookingDashboard : Form
{
    private readonly TableLayoutPanel _scheduleLayout = BookingUi.Stack();
    private readonly DateTimePicker _day = new() { Width = 122, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
    private readonly DateTimePicker _playDate = new() { Width = 122, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
    private readonly ComboBox _court = Picker(130);
    private readonly ComboBox _customer = Picker(225);
    private readonly ComboBox _hour = Picker(170);
    private readonly TextBox _search = new() { Width = 205, PlaceholderText = "Tên hoặc số điện thoại" };
    private readonly TextBox _notes = new() { Width = 230, MaxLength = 255 };
    private readonly Label _bookedCount = BookingUi.Heading("—", 16, BookingUi.Green);
    private readonly Label _cancelledCount = BookingUi.Heading("—", 16, BookingUi.Red);
    private readonly Label _activeCourts = BookingUi.Heading("—", 16, BookingUi.Blue);
    private readonly Action<int> _openCharges;
    private readonly DataGridView _grid = BookingUi.Grid(("Mã", "Id", 10), ("Sân", "Court", 15),
        ("Giờ chơi", "Time", 18), ("Khách hàng", "Customer", 26), ("Trạng thái", "Status", 15),
        ("Đã thu / Tổng", "Amount", 20));
    private List<CourtItem> _courts = [];
    private List<CustomerItem> _customers = [];
    private List<BookingItem> _bookings = [];
    private DateOnly? _loadedDay;
    private BookingItem? _selected;
    private bool _binding;

    internal DateTime SelectedDay => _day.Value.Date;

    internal FormBookingDashboard(DateTime initialDay, Action<int> openCharges)
    {
        _openCharges = openCharges;
        Font = new Font("Segoe UI", 10);
        BackColor = BookingUi.Surface;
        Padding = new Padding(14, 13, 14, 14);
        _day.Value = initialDay.Date;
        _playDate.Value = initialDay.Date;
        CreateSchedule();
        Controls.Add(_scheduleLayout);
        Load += async (_, _) => await RefreshAsync();
    }

    private void CreateSchedule()
    {
        var reload = BookingUi.Button("Tải lịch", true);
        var create = BookingUi.Button("Đặt sân", true);
        var update = BookingUi.Button("Đổi lịch");
        var cancel = BookingUi.Button("Hủy lịch");
        var charges = BookingUi.Button("Dịch vụ và thanh toán");
        var reset = BookingUi.Button("Nhập mới");

        BookingUi.Row(_scheduleLayout, BookingUi.Metrics(
            ("LỊCH CÒN HIỆU LỰC", _bookedCount, BookingUi.Green),
            ("LỊCH ĐÃ HỦY", _cancelledCount, BookingUi.Red),
            ("SÂN HOẠT ĐỘNG", _activeCourts, BookingUi.Blue)));
        _day.AccessibleName = "Ngày xem lịch";
        _search.AccessibleName = "Tìm khách hàng";
        var filters = BookingUi.Flow(BookingUi.Label("Ngày xem"), _day, reload,
            BookingUi.Label("Tìm khách"), _search);
        filters.BackColor = Color.White;
        filters.Padding = new Padding(6, 1, 6, 3);
        BookingUi.Row(_scheduleLayout, filters);
        BookingUi.Row(_scheduleLayout, _grid, fill: true);
        BookingUi.Row(_scheduleLayout, BookingUi.Flow(BookingUi.Label("Ngày đặt"), _playDate,
            BookingUi.Label("Sân"), _court, BookingUi.Label("Giờ"), _hour, BookingUi.Label("Khách"), _customer));
        BookingUi.Row(_scheduleLayout, BookingUi.Flow(BookingUi.Label("Ghi chú"), _notes,
            create, update, cancel, charges, reset));

        _grid.CellClick += (_, _) => FillFromSelection();
        _grid.KeyUp += (_, e) =>
        {
            if (e.KeyCode is Keys.Up or Keys.Down or Keys.PageUp or Keys.PageDown)
                FillFromSelection();
        };
        _search.TextChanged += (_, _) => BindSchedule();
        _court.SelectedValueChanged += (_, _) => BindHours();
        _playDate.ValueChanged += (_, _) => BindHours();
        _day.ValueChanged += async (_, _) => await RefreshAsync();
        reload.Click += async (_, _) => await RefreshAsync();
        reset.Click += (_, _) => ResetEditor();
        create.Click += async (_, _) => await ScheduleActionAsync(() => SaveBookingAsync(false));
        update.Click += async (_, _) => await ScheduleActionAsync(() => SaveBookingAsync(true));
        cancel.Click += async (_, _) => await ScheduleActionAsync(CancelAsync);
        charges.Click += (_, _) =>
        {
            if (_selected is { } booking)
                _openCharges(booking.Id);
            else
                MessageBox.Show(this, "Chọn lịch đặt cần xem dịch vụ và thanh toán.", "Chi tiết lịch đặt",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
    }

    private Task RefreshAsync() => ScheduleActionAsync(LoadScheduleAsync);

    private Task ScheduleActionAsync(Func<Task> action) => BookingUi.RunAsync(this, _scheduleLayout, action);

    private async Task LoadScheduleAsync()
    {
        DateOnly date = DateOnly.FromDateTime(_day.Value);
        string queryDate = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var courts = ApiClientService.GetFromJsonAsync<List<CourtItem>>("courts");
        var customers = ApiClientService.GetFromJsonAsync<List<CustomerItem>>("customers");
        var bookings = ApiClientService.GetFromJsonAsync<List<BookingItem>>($"bookings?date={queryDate}");
        await Task.WhenAll(courts, customers, bookings);
        if (IsDisposed)
            return;

        _courts = await courts ?? [];
        _customers = await customers ?? [];
        _bookings = await bookings ?? [];
        _loadedDay = date;
        BindSchedule();
        _bookedCount.Text = _bookings.Count(item => !item.IsCancelled).ToString();
        _cancelledCount.Text = _bookings.Count(item => item.IsCancelled).ToString();
        _activeCourts.Text = _courts.Count(item => item.IsActive).ToString();
    }

    private void BindSchedule()
    {
        string search = _search.Text.Trim();
        var matching = _bookings.Where(item => item.CustomerName.Contains(search, StringComparison.CurrentCultureIgnoreCase)
            || item.Phone.Contains(search, StringComparison.Ordinal)).Select(item => new ScheduleRow(item));
        BookingUi.Bind(_grid, matching.ToList());
        ResetEditor();
    }

    private void ResetEditor()
    {
        _selected = null;
        _grid.CurrentCell = null;
        _grid.ClearSelection();
        _notes.Clear();
        _playDate.Value = _day.Value.Date;
        SetPickers();
    }

    private void FillFromSelection()
    {
        if (_grid.CurrentRow?.DataBoundItem is not ScheduleRow row)
            return;

        _selected = row.Booking;
        _playDate.Value = row.Booking.PlayDate.ToDateTime(TimeOnly.MinValue);
        _notes.Text = row.Booking.Notes ?? "";
        SetPickers();
    }

    private void SetPickers()
    {
        _binding = true;
        _court.DataSource = _courts.Where(item => item.IsActive || item.Id == _selected?.CourtId)
            .Select(item => new Choice(item.Id, item.Name)).ToList();
        _customer.DataSource = _customers.Select(item => new Choice(item.Id, $"{item.Name} · {item.Phone}")).ToList();
        if (_selected is not null)
        {
            _court.SelectedValue = _selected.CourtId;
            _customer.SelectedValue = _selected.CustomerId;
        }
        _binding = false;
        BindHours();
    }

    private void BindHours()
    {
        if (_binding)
            return;

        int selectedHour = (_hour.SelectedItem as Choice)?.Id ?? _selected?.StartHour ?? 18;
        int? courtId = (_court.SelectedItem as Choice)?.Id;
        DateOnly date = DateOnly.FromDateTime(_playDate.Value);
        var occupied = _bookings.Where(item => item.PlayDate == date && item.CourtId == courtId
            && !item.IsCancelled).Select(item => item.StartHour).ToHashSet();

        _hour.DataSource = Enumerable.Range(0, 24).Select(hour => new Choice(hour,
            BookingUi.Slot(hour) + (occupied.Contains(hour) ? " · Đã đặt" : _loadedDay == date ? " · Trống" : ""))).ToList();
        _hour.SelectedValue = _selected?.StartHour ?? selectedHour;
    }

    private async Task SaveBookingAsync(bool update)
    {
        if (update && _selected is null)
            throw new InvalidOperationException("Chọn một lịch trong bảng để đổi sân hoặc đổi giờ.");
        if (_court.SelectedItem is not Choice court || _customer.SelectedItem is not Choice customer
            || _hour.SelectedItem is not Choice hour)
            throw new InvalidOperationException("Chọn sân, giờ chơi và khách hàng.");

        var input = new BookingInput
        {
            CourtId = court.Id, CustomerId = customer.Id, StartHour = hour.Id,
            PlayDate = DateOnly.FromDateTime(_playDate.Value), Notes = _notes.Text.Trim()
        };
        await BookingUi.SaveAsync(update
            ? ApiClientService.PutAsJsonAsync($"bookings/{_selected!.Id}", input)
            : ApiClientService.PostAsJsonAsync("bookings", input));

        if (!IsDisposed)
        {
            _day.Value = _playDate.Value.Date;
            await LoadScheduleAsync();
        }
    }

    private async Task CancelAsync()
    {
        if (_selected is not BookingItem booking)
            throw new InvalidOperationException("Chọn lịch cần hủy.");
        if (booking.IsCancelled)
            throw new InvalidOperationException("Lịch này đã được hủy.");
        if (MessageBox.Show(this, $"Hủy lịch {booking.CourtName} lúc {BookingUi.Slot(booking.StartHour)}?",
                "Xác nhận hủy", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        await BookingUi.SaveAsync(ApiClientService.PutAsJsonAsync($"bookings/{booking.Id}/cancel", new { }));
        if (!IsDisposed)
            await LoadScheduleAsync();
    }

    private static ComboBox Picker(int width) => new()
    {
        Width = width, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Label", ValueMember = "Id"
    };

    private sealed record Choice(int Id, string Label);

    private sealed record ScheduleRow(BookingItem Booking)
    {
        public int Id => Booking.Id;
        public string Court => Booking.CourtName;
        public string Time => BookingUi.Slot(Booking.StartHour);
        public string Customer => $"{Booking.CustomerName} · {Booking.Phone}";
        public string Status => Booking.IsCancelled ? "Đã hủy" : "Đã đặt";
        public string Amount => $"{BookingUi.Money(Booking.Paid)} / {BookingUi.Money(Booking.Total)}";
    }
}
