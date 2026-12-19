namespace MiniSupermarket.WinForms;

internal sealed class CatalogPage<TItem, TInput> : Form
{
    private readonly string _endpoint;
    private readonly bool _usesPhone;
    private readonly Func<TItem, CatalogValue> _read;
    private readonly Func<CatalogValue, TInput> _write;
    private readonly TableLayoutPanel _layout = BookingUi.Stack();
    private readonly TextBox _filter = new() { Width = 230 };
    private readonly TextBox _name = new() { MaxLength = 80 };
    private readonly TextBox _phone = new() { MaxLength = 10 };
    private readonly NumericUpDown _price = new() { Maximum = 100_000_000, DecimalPlaces = 2, ThousandsSeparator = true };
    private readonly CheckBox _active = new() { Text = "Đang hoạt động", AutoSize = true, Checked = true };
    private readonly DataGridView _grid;
    private readonly Button _save = BookingUi.Button("Thêm mới", primary: true);
    private readonly Button _delete = BookingUi.Button("Xóa khách", BookingUi.Red, Color.White);
    private readonly Label _total = BookingUi.Heading("—", 16, BookingUi.Green);
    private readonly Label _enabled = BookingUi.Heading("—", 16, BookingUi.Blue);
    private readonly Label _disabled = BookingUi.Heading("—", 16, BookingUi.Red);
    private List<CatalogValue> _rows = [];
    private int? _selected;

    internal CatalogPage(string endpoint, bool usesPhone, Func<TItem, CatalogValue> read,
        Func<CatalogValue, TInput> write, bool canDelete = false)
    {
        _endpoint = endpoint;
        _usesPhone = usesPhone;
        _name.MaxLength = endpoint == "courts" ? 80 : 100;
        _read = read;
        _write = write;
        Padding = new Padding(14, 13, 14, 14);
        BackColor = BookingUi.Surface;
        Font = new Font("Segoe UI", 10);
        _grid = usesPhone
            ? BookingUi.Grid(("Mã", "Id", 15), ("Họ và tên", "Name", 55), ("Điện thoại", "Phone", 30))
            : BookingUi.Grid(("Mã", "Id", 12), ("Tên", "Name", 43),
                (endpoint == "courts" ? "Giá / giờ" : "Đơn giá", "PriceText", 22), ("Trạng thái", "Status", 25));
        _filter.PlaceholderText = usesPhone ? "Tìm tên hoặc số điện thoại" : "Tìm theo tên";
        _filter.AccessibleName = "Tìm trong danh sách";
        var reload = BookingUi.Button("Tải lại");
        var reset = BookingUi.Button("Nhập mới");
        var toolbar = BookingUi.Flow(_filter, reload);
        toolbar.BackColor = Color.White;
        toolbar.Padding = new Padding(4);
        var list = BookingUi.Stack();
        list.Margin = new Padding(0, 0, 8, 0);
        BookingUi.Row(list, toolbar);
        BookingUi.Row(list, _grid, fill: true);

        var editor = BookingUi.Stack();
        editor.BackColor = Color.White;
        editor.Padding = new Padding(11, 4, 11, 8);
        var title = BookingUi.Heading(usesPhone ? "Hồ sơ khách hàng" : endpoint == "courts" ? "Thông tin sân" : "Thông tin dịch vụ", 12);
        title.Height = 38;
        title.TextAlign = ContentAlignment.MiddleLeft;
        BookingUi.Row(editor, title);
        AddField(editor, usesPhone ? "Họ và tên" : "Tên", _name);
        if (usesPhone)
            AddField(editor, "Số điện thoại", _phone);
        else
        {
            AddField(editor, endpoint == "courts" ? "Giá thuê (đ/giờ)" : "Đơn giá (đ)", _price);
            BookingUi.Row(editor, BookingUi.Flow(_active));
        }
        var actions = BookingUi.Flow(_save, reset);
        if (canDelete)
            actions.Controls.Add(_delete);
        BookingUi.Row(editor, actions);

        var split = new TableLayoutPanel { ColumnCount = 2, RowCount = 1 };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 59));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41));
        list.Dock = DockStyle.Fill;
        editor.Dock = DockStyle.Fill;
        split.Controls.Add(list, 0, 0);
        split.Controls.Add(editor, 1, 0);

        BookingUi.Row(_layout, usesPhone
            ? BookingUi.Metrics(("TỔNG KHÁCH HÀNG", _total, BookingUi.Green))
            : BookingUi.Metrics(("TỔNG DANH MỤC", _total, BookingUi.Green),
                ("ĐANG HOẠT ĐỘNG", _enabled, BookingUi.Blue), ("NGỪNG HOẠT ĐỘNG", _disabled, BookingUi.Red)));
        BookingUi.Row(_layout, split, fill: true);
        Controls.Add(_layout);

        _delete.Enabled = false;
        Load += async (_, _) => await BookingUi.RunAsync(this, _layout, ReloadAsync);
        reload.Click += async (_, _) => await BookingUi.RunAsync(this, _layout, ReloadAsync);
        reset.Click += (_, _) => ResetEditor();
        _save.Click += async (_, _) => await BookingUi.RunAsync(this, _layout, SaveAsync);
        if (canDelete)
            _delete.Click += async (_, _) => await BookingUi.RunAsync(this, _layout, DeleteAsync);
        _grid.CellClick += (_, _) => FillFromSelection();
        _grid.KeyUp += (_, e) =>
        {
            if (e.KeyCode is Keys.Up or Keys.Down or Keys.PageUp or Keys.PageDown)
                FillFromSelection();
        };
        _filter.TextChanged += (_, _) => BindRows();
    }

    private static void AddField(TableLayoutPanel editor, string caption, Control input)
    {
        var panel = new Panel { Height = 58 };
        var label = BookingUi.Heading(caption, 9, BookingUi.Muted);
        label.Height = 21;
        label.Dock = DockStyle.Top;
        input.Dock = DockStyle.Top;
        input.AccessibleName = caption;
        panel.Controls.Add(input);
        panel.Controls.Add(label);
        BookingUi.Row(editor, panel);
    }

    private async Task ReloadAsync()
    {
        var items = await ApiClientService.GetFromJsonAsync<List<TItem>>(_endpoint) ?? [];
        if (IsDisposed)
            return;

        _rows = items.Select(_read).ToList();
        _total.Text = _rows.Count.ToString();
        _enabled.Text = _rows.Count(item => item.IsActive).ToString();
        _disabled.Text = _rows.Count(item => !item.IsActive).ToString();
        BindRows();
    }

    private void BindRows()
    {
        string keyword = _filter.Text.Trim();
        BookingUi.Bind(_grid, _rows.Where(item => item.Name.Contains(keyword, StringComparison.CurrentCultureIgnoreCase)
            || item.Phone.Contains(keyword, StringComparison.Ordinal)).ToList());
        ResetEditor();
    }

    private void FillFromSelection()
    {
        if (_grid.CurrentRow?.DataBoundItem is not CatalogValue value)
            return;

        _selected = value.Id;
        _name.Text = value.Name;
        _phone.Text = value.Phone;
        _price.Value = value.Price;
        _active.Checked = value.IsActive;
        _save.Text = "Cập nhật";
        _delete.Enabled = true;
    }

    private void ResetEditor()
    {
        _selected = null;
        _grid.CurrentCell = null;
        _grid.ClearSelection();
        _name.Clear();
        _phone.Clear();
        _price.Value = 0;
        _active.Checked = true;
        _save.Text = "Thêm mới";
        _delete.Enabled = false;
    }

    private async Task SaveAsync()
    {
        var input = _write(new CatalogValue(0, _name.Text.Trim(), _phone.Text.Trim(),
            _usesPhone ? 0 : _price.Value, !_usesPhone && _active.Checked));
        await BookingUi.SaveAsync(_selected is int id
            ? ApiClientService.PutAsJsonAsync($"{_endpoint}/{id}", input)
            : ApiClientService.PostAsJsonAsync(_endpoint, input));
        if (!IsDisposed)
            await ReloadAsync();
    }

    private async Task DeleteAsync()
    {
        if (_selected is not int id)
            return;
        if (MessageBox.Show(this, "Xóa khách hàng đã chọn?", "Xác nhận", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        await BookingUi.SaveAsync(ApiClientService.DeleteAsync($"{_endpoint}/{id}"));
        if (!IsDisposed)
            await ReloadAsync();
    }

    internal sealed record CatalogValue(int Id, string Name, string Phone, decimal Price, bool IsActive)
    {
        public string PriceText => BookingUi.Money(Price);
        public string Status => IsActive ? "Đang hoạt động" : "Ngừng hoạt động";
    }
}
