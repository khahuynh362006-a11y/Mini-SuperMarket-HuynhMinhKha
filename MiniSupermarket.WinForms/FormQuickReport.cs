using System.Globalization;
using System.Text;
using Badminton.Contracts;

namespace MiniSupermarket.WinForms;

internal sealed class FormQuickReport : Form
{
    private readonly DateTimePicker _from = DatePicker("Từ ngày");
    private readonly DateTimePicker _to = DatePicker("Đến ngày");
    private readonly TextBox _search = new() { PlaceholderText = "Mã lịch, tên khách hoặc sân", Width = 220 };
    private readonly ComboBox _type = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
    private readonly Panel _chart = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
    private readonly TableLayoutPanel _layout = BookingUi.Stack();
    private readonly DataGridView _payments = BookingUi.Grid(("Mã GD", "Id", 9), ("Mã lịch", "BookingId", 9),
        ("Ghi nhận", "When", 18), ("Sân", "Court", 11), ("Khách hàng", "Customer", 18),
        ("Hình thức", "Method", 15), ("Số tiền", "Amount", 16));
    private readonly DataGridView _courts = BookingUi.Grid(("Sân", "Court", 50), ("Lịch còn hiệu lực", "Booked", 25), ("Đã hủy", "Cancelled", 25));
    private readonly Label _revenue = BookingUi.Heading("—", 15, BookingUi.Green);
    private readonly Label _collected = BookingUi.Heading("—", 15, BookingUi.Blue);
    private readonly Label _returned = BookingUi.Heading("—", 15, BookingUi.Red);
    private readonly Label _booked = BookingUi.Heading("—", 15, BookingUi.Blue);
    private readonly Label _cancelled = BookingUi.Heading("—", 15, BookingUi.Red);
    private readonly Label _topCourt = BookingUi.Heading("—", 15, BookingUi.Green);
    private readonly Label _status = BookingUi.Label("");
    private readonly Button _export = BookingUi.Button("Xuất CSV");
    private IReadOnlyList<ReportPayment> _transactions = [];

    internal FormQuickReport()
    {
        BackColor = BookingUi.Surface;
        Padding = new Padding(14, 13, 14, 14);
        Font = new Font("Segoe UI", 10);
        var run = BookingUi.Button("Xem báo cáo", primary: true);
        var today = BookingUi.Button("Hôm nay");
        var week = BookingUi.Button("7 ngày");
        var month = BookingUi.Button("30 ngày");
        var dates = BookingUi.Flow(BookingUi.Label("Từ"), _from, BookingUi.Label("Đến"), _to, run, today, week, month, _export);
        dates.BackColor = Color.White;
        dates.Padding = new Padding(5, 1, 5, 4);
        BookingUi.Row(_layout, dates);
        BookingUi.Row(_layout, BookingUi.Metrics(
            ("THU RÒNG", _revenue, BookingUi.Green), ("ĐÃ THU", _collected, BookingUi.Blue),
            ("ĐÃ HOÀN", _returned, BookingUi.Red), ("LỊCH CÒN HIỆU LỰC", _booked, BookingUi.Blue),
            ("LỊCH ĐÃ HỦY", _cancelled, BookingUi.Red), ("SÂN ĐẶT NHIỀU", _topCourt, BookingUi.Green)));

        var tabs = new TabControl { Padding = new Point(16, 5) };
        var paymentTab = new TabPage("Giao dịch thu và hoàn tiền") { BackColor = Color.White, Padding = new Padding(6) };
        var chartTab = new TabPage("Thu ròng theo ngày") { BackColor = Color.White };
        var courtTab = new TabPage("Lượt đặt theo sân") { BackColor = Color.White, Padding = new Padding(6) };
        tabs.TabPages.AddRange([paymentTab, chartTab, courtTab]);
        chartTab.Controls.Add(_chart);
        courtTab.Controls.Add(_courts);
        var paymentLayout = BookingUi.Stack();
        _search.AccessibleName = "Tìm trong giao dịch";
        _type.AccessibleName = "Loại giao dịch";
        _type.Items.AddRange(["Tất cả giao dịch", "Khoản thu", "Khoản hoàn"]);
        _type.SelectedIndex = 0;
        BookingUi.Row(paymentLayout, BookingUi.Flow(_search, _type));
        BookingUi.Row(paymentLayout, _payments, fill: true);
        paymentTab.Controls.Add(paymentLayout);

        BookingUi.Row(_layout, _status);
        BookingUi.Row(_layout, tabs, fill: true);
        Controls.Add(_layout);
        _export.Enabled = false;
        run.Click += async (_, _) => await RefreshAsync();
        today.Click += async (_, _) => await PresetAsync(1);
        week.Click += async (_, _) => await PresetAsync(7);
        month.Click += async (_, _) => await PresetAsync(30);
        _search.TextChanged += (_, _) => BindPayments();
        _type.SelectedIndexChanged += (_, _) => BindPayments();
        _export.Click += (_, _) => Export();
        Load += async (_, _) => await PresetAsync(1);
    }

    private static DateTimePicker DatePicker(string label) => new()
    {
        Width = 115, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy",
        AccessibleName = label, Margin = new Padding(4, 5, 4, 4)
    };

    private async Task PresetAsync(int days)
    {
        _to.Value = BookingTime.VietnamToday;
        _from.Value = _to.Value.AddDays(1 - days);
        await RefreshAsync();
    }

    private Task RefreshAsync() => BookingUi.RunAsync(this, _layout, LoadAsync);

    private async Task LoadAsync()
    {
        var from = DateOnly.FromDateTime(_from.Value);
        var to = DateOnly.FromDateTime(_to.Value);
        if (from > to)
        {
            _status.Text = "Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.";
            return;
        }

        var query = $"reports/revenue?from={from.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}" +
            $"&to={to.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";
        var report = await ApiClientService.GetFromJsonAsync<RevenueReport>(query);
        if (IsDisposed || report is null)
            return;

        _transactions = report.Payments;
        decimal gross = _transactions.Where(payment => !payment.IsRefund).Sum(payment => payment.Amount);
        decimal refunds = _transactions.Where(payment => payment.IsRefund).Sum(payment => payment.Amount);
        _revenue.Text = BookingUi.Money(gross - refunds);
        _collected.Text = BookingUi.Money(gross);
        _returned.Text = BookingUi.Money(refunds);
        _booked.Text = report.Courts.Sum(court => court.Booked).ToString();
        _cancelled.Text = report.Courts.Sum(court => court.Cancelled).ToString();
        _topCourt.Text = report.Courts.FirstOrDefault(court => court.Booked > 0)?.Court ?? "—";
        _status.Text = $"Kỳ báo cáo   {from:dd/MM/yyyy} – {to:dd/MM/yyyy}   ·   Giờ Việt Nam";
        BookingUi.Bind(_courts, report.Courts);
        BindPayments();
        BindChart();
    }

    private List<TransactionRow> FilterPayments()
    {
        string search = _search.Text.Trim().TrimStart('#');
        bool? refundOnly = _type.SelectedIndex switch { 1 => false, 2 => true, _ => null };
        return _transactions.Where(payment =>
            (refundOnly is null || payment.IsRefund == refundOnly) &&
            (payment.BookingId.ToString().Contains(search, StringComparison.Ordinal) ||
             payment.Court.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
             payment.Customer.Contains(search, StringComparison.CurrentCultureIgnoreCase)))
            .Select(payment => new TransactionRow(payment)).ToList();
    }

    private void BindPayments()
    {
        var rows = FilterPayments();
        BookingUi.Bind(_payments, rows);
        _export.Enabled = rows.Count != 0;
    }

    private void BindChart()
    {
        while (_chart.Controls.Count > 0)
            _chart.Controls[0].Dispose();
        var days = _transactions.GroupBy(payment => payment.RecordedAt.ToOffset(BookingTime.VietnamOffset).Date)
            .Select(day => (Date: day.Key, Amount: day.Sum(payment => payment.IsRefund ? -payment.Amount : payment.Amount)))
            .OrderBy(day => day.Date).ToList();
        if (days.Count == 0)
        {
            var empty = BookingUi.Label("Chưa có giao dịch trong kỳ.");
            empty.Dock = DockStyle.Top;
            empty.Padding = new Padding(14);
            _chart.Controls.Add(empty);
            return;
        }

        decimal largest = days.Max(day => Math.Abs(day.Amount));
        var chart = new TableLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, ColumnCount = 3, Padding = new Padding(13, 8, 13, 8)
        };
        chart.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108));
        chart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        chart.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
        foreach (var day in days)
        {
            int row = chart.RowCount++;
            chart.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            var date = BookingUi.Label(day.Date.ToString("dd/MM/yyyy"));
            date.Dock = DockStyle.Fill;
            Color color = day.Amount < 0 ? BookingUi.Red : BookingUi.Green;
            var bar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
                BackColor = BookingUi.Surface, Margin = new Padding(0, 10, 0, 10)
            };
            float percent = largest == 0 ? 0 : (float)(Math.Abs(day.Amount) / largest) * 100;
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, percent));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100 - percent));
            bar.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = color, Margin = Padding.Empty }, 0, 0);
            var amount = BookingUi.Heading(BookingUi.Money(day.Amount), 10, color);
            amount.Dock = DockStyle.Fill;
            amount.TextAlign = ContentAlignment.MiddleRight;
            chart.Controls.Add(date, 0, row);
            chart.Controls.Add(bar, 1, row);
            chart.Controls.Add(amount, 2, row);
        }
        _chart.Controls.Add(chart);
    }

    private void Export()
    {
        using var dialog = new SaveFileDialog { Filter = "Tệp CSV (*.csv)|*.csv", FileName = "Doanh-thu-dat-san.csv" };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        var rows = FilterPayments().Select(row => string.Join(",", row.Id, row.BookingId, Csv(row.When), Csv(row.Court),
            Csv(row.Customer), Csv(row.Method),
            (row.Payment.IsRefund ? -row.Payment.Amount : row.Payment.Amount).ToString(CultureInfo.InvariantCulture)));
        try
        {
            File.WriteAllLines(dialog.FileName, rows.Prepend("Mã giao dịch,Mã lịch,Ghi nhận,Sân,Khách hàng,Hình thức,Số tiền"),
                new UTF8Encoding(true));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, error.Message, "Không thể xuất báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static string Csv(string value)
    {
        if (value.Length > 0 && value[0] is '=' or '+' or '-' or '@')
            value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private sealed record TransactionRow(ReportPayment Payment)
    {
        public int Id => Payment.Id;
        public int BookingId => Payment.BookingId;
        public string When => Payment.RecordedAt.ToOffset(BookingTime.VietnamOffset).ToString("dd/MM/yyyy HH:mm");
        public string Court => Payment.Court;
        public string Customer => Payment.Customer;
        public string Method => Payment.Method == "Cash" ? "Tiền mặt" : "Chuyển khoản";
        public string Amount => (Payment.IsRefund ? "−" : "+") + BookingUi.Money(Payment.Amount);
    }
}
