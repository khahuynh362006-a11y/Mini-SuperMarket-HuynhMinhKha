using Badminton.Contracts;

namespace MiniSupermarket.WinForms;

internal sealed class FormBookingCharges : Form
{
    private readonly int _id;
    private readonly TableLayoutPanel _layout = BookingUi.Stack();
    private readonly Label _totals = BookingUi.Label("");
    private readonly ComboBox _service = new() { Width = 195, DropDownStyle = ComboBoxStyle.DropDownList,
        DisplayMember = "Name", ValueMember = "Id" };
    private readonly NumericUpDown _quantity = new() { Width = 62, Maximum = 1000, Minimum = 1, Value = 1 };
    private readonly NumericUpDown _amount = new() { Width = 115, Maximum = 100_000_000, DecimalPlaces = 2, ThousandsSeparator = true };
    private readonly ComboBox _method = new() { Width = 105, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView _services = BookingUi.Grid(("Dịch vụ", "Name", 50), ("SL", "Quantity", 13), ("Đơn giá", "Price", 37));
    private readonly DataGridView _payments = BookingUi.Grid(("Thời gian", "When", 40), ("Hình thức", "Method", 27), ("Số tiền", "Amount", 33));

    internal FormBookingCharges(int id, Action goBack)
    {
        _id = id;
        Text = $"Chi tiết lịch đặt #{id}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1080, 540);
        Font = new Font("Segoe UI", 10);
        Padding = new Padding(14);
        BackColor = BookingUi.Surface;

        var save = BookingUi.Button("Lưu dịch vụ", true);
        var remove = BookingUi.Button("Bỏ dịch vụ");
        var payment = BookingUi.Button("Thu tiền", true);
        var refund = BookingUi.Button("Hoàn tiền");
        _method.Items.AddRange(["Tiền mặt", "Chuyển khoản"]);
        _method.SelectedIndex = 0;

        var left = BookingUi.Stack();
        BookingUi.Row(left, BookingUi.Label("Dịch vụ theo lịch đặt"));
        BookingUi.Row(left, _services, fill: true);
        BookingUi.Row(left, BookingUi.Flow(_service, _quantity, save, remove));

        var right = BookingUi.Stack();
        BookingUi.Row(right, BookingUi.Label("Các khoản thu và hoàn tiền"));
        BookingUi.Row(right, _payments, fill: true);
        BookingUi.Row(right, BookingUi.Flow(_amount, _method, payment, refund));

        var columns = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Dock = DockStyle.Fill };
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 51));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49));
        columns.Controls.Add(left, 0, 0);
        columns.Controls.Add(right, 1, 0);
        var back = BookingUi.Button("← Lịch đặt sân");
        back.Click += (_, _) => goBack();
        var header = BookingUi.Flow(back, _totals);
        header.BackColor = Color.White;
        header.Padding = new Padding(5);
        BookingUi.Row(_layout, header);
        BookingUi.Row(_layout, columns, fill: true);
        Controls.Add(_layout);

        Load += async (_, _) => await ActionAsync(LoadAsync);
        _services.CellClick += (_, _) =>
        {
            if (_services.CurrentRow?.DataBoundItem is ServiceRow item)
            {
                _service.SelectedValue = item.Id;
                _quantity.Value = item.Quantity;
            }
        };
        save.Click += async (_, _) => await ActionAsync(() => SaveServiceAsync((int)_quantity.Value));
        remove.Click += async (_, _) => await ActionAsync(() => SaveServiceAsync(0));
        payment.Click += async (_, _) => await ActionAsync(() => SavePaymentAsync(false));
        refund.Click += async (_, _) => await ActionAsync(() => SavePaymentAsync(true));
    }

    private Task ActionAsync(Func<Task> work) => BookingUi.RunAsync(this, _layout, work);

    private async Task LoadAsync()
    {
        var detailTask = ApiClientService.GetFromJsonAsync<BookingDetail>($"bookings/{_id}");
        var catalogTask = ApiClientService.GetFromJsonAsync<List<ServiceItem>>("services");
        await Task.WhenAll(detailTask, catalogTask);
        if (IsDisposed)
            return;

        var detail = await detailTask ?? throw new InvalidOperationException("Không lấy được thông tin lịch đặt.");
        var services = await catalogTask ?? [];
        var booking = detail.Booking;
        string status = booking.IsCancelled ? "Đã hủy" : "Đã đặt";
        decimal remaining = booking.IsCancelled ? 0 : booking.Total - booking.Paid;
        _totals.Text = $"{booking.CourtName} · {booking.PlayDate:dd/MM/yyyy} · {BookingUi.Slot(booking.StartHour)} · {status}"
            + $"\nTổng {BookingUi.Money(booking.Total)} · Đã thu {BookingUi.Money(booking.Paid)}"
            + (booking.IsCancelled ? "" : $" · Còn phải thu {BookingUi.Money(remaining)}");

        int? serviceId = (_service.SelectedItem as ServiceItem)?.Id;
        _service.DataSource = services.Where(item => item.IsActive || detail.Services.Any(line => line.ServiceId == item.Id)).ToList();
        if (serviceId is int id)
            _service.SelectedValue = id;
        BookingUi.Bind(_services, detail.Services.Select(item => new ServiceRow(item)).ToList());
        BookingUi.Bind(_payments, detail.Payments.Select(item => new PaymentRow(item)).ToList());
    }

    private async Task SaveServiceAsync(int quantity)
    {
        if (_service.SelectedItem is not ServiceItem item)
            throw new InvalidOperationException("Chọn dịch vụ cần cập nhật.");

        await BookingUi.SaveAsync(ApiClientService.PutAsJsonAsync($"bookings/{_id}/services/{item.Id}",
            new BookingServiceInput { Quantity = quantity }));
        if (!IsDisposed)
            await LoadAsync();
    }

    private async Task SavePaymentAsync(bool refund)
    {
        if (_amount.Value <= 0)
            throw new InvalidOperationException("Nhập số tiền lớn hơn 0.");

        await BookingUi.SaveAsync(ApiClientService.PostAsJsonAsync($"bookings/{_id}/payments",
            new PaymentInput { Amount = _amount.Value, Method = _method.SelectedIndex == 0 ? "Cash" : "Transfer", IsRefund = refund }));
        if (!IsDisposed)
        {
            _amount.Value = 0;
            await LoadAsync();
        }
    }

    private sealed record ServiceRow(BookingServiceItem Item)
    {
        public int Id => Item.ServiceId;
        public string Name => Item.ServiceName;
        public int Quantity => Item.Quantity;
        public string Price => BookingUi.Money(Item.UnitPrice);
    }

    private sealed record PaymentRow(PaymentItem Item)
    {
        public string When => Item.RecordedAt.ToOffset(BookingTime.VietnamOffset).ToString("dd/MM/yyyy HH:mm");
        public string Method => Item.Method == "Cash" ? "Tiền mặt" : "Chuyển khoản";
        public string Amount => (Item.IsRefund ? "−" : "+") + BookingUi.Money(Item.Amount);
    }
}
