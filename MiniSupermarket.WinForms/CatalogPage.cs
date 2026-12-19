namespace MiniSupermarket.WinForms;

internal sealed class CatalogPage<TItem, TInput> : TabPage
{
    private readonly string _endpoint;
    private readonly bool _usesPhone;
    private readonly Func<TItem, CatalogValue> _read;
    private readonly Func<CatalogValue, TInput> _write;
    private readonly TableLayoutPanel _layout = BookingUi.Stack();
    private readonly TextBox _name = new() { Width = 210, MaxLength = 80 };
    private readonly TextBox _phone = new() { Width = 120, MaxLength = 10 };
    private readonly NumericUpDown _price = new() { Width = 130, Maximum = 100_000_000, DecimalPlaces = 2, ThousandsSeparator = true };
    private readonly CheckBox _active = new() { Text = "Đang hoạt động", AutoSize = true, Checked = true };
    private readonly DataGridView _grid;
    private readonly Button _save = BookingUi.Button("Thêm", true);
    private int? _selected;
    private bool _loaded;

    internal CatalogPage(string title, string endpoint, bool usesPhone,
        Func<TItem, CatalogValue> read, Func<CatalogValue, TInput> write, bool canDelete = false) : base(title)
    {
        _endpoint = endpoint;
        _usesPhone = usesPhone;
        _name.MaxLength = endpoint == "courts" ? 80 : 100;
        _read = read;
        _write = write;
        Padding = new Padding(12);
        BackColor = BookingUi.Surface;
        _grid = usesPhone
            ? BookingUi.Grid(("Mã", "Id", 15), ("Họ và tên", "Name", 55), ("Điện thoại", "Phone", 30))
            : BookingUi.Grid(("Mã", "Id", 12), ("Tên", "Name", 43), ("Đơn giá", "PriceText", 22),
                ("Trạng thái", "Status", 23));

        var reload = BookingUi.Button("Tải lại");
        var reset = BookingUi.Button("Nhập mới");
        var delete = BookingUi.Button("Xóa khách");
        var input = BookingUi.Flow(BookingUi.Label("Tên"), _name);
        if (usesPhone)
            input.Controls.AddRange([BookingUi.Label("Điện thoại"), _phone]);
        else
            input.Controls.AddRange([BookingUi.Label("Đơn giá"), _price, _active]);
        input.Controls.AddRange([_save, reset, reload]);
        if (canDelete)
            input.Controls.Add(delete);

        BookingUi.Row(_layout, input);
        BookingUi.Row(_layout, _grid, fill: true);
        Controls.Add(_layout);

        Enter += async (_, _) =>
        {
            if (!_loaded)
                await BookingUi.RunAsync(this, _layout, ReloadAsync);
        };
        reload.Click += async (_, _) => await BookingUi.RunAsync(this, _layout, ReloadAsync);
        reset.Click += (_, _) => ResetEditor();
        _save.Click += async (_, _) => await BookingUi.RunAsync(this, _layout, SaveAsync);
        delete.Click += async (_, _) => await BookingUi.RunAsync(this, _layout, DeleteAsync);
        _grid.CellClick += (_, _) => FillFromSelection();
    }

    private async Task ReloadAsync()
    {
        var items = await ApiClientService.GetFromJsonAsync<List<TItem>>(_endpoint) ?? [];
        if (IsDisposed)
            return;

        BookingUi.Bind(_grid, items.Select(_read).ToList());
        _loaded = true;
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
        _save.Text = "Thêm";
    }

    private async Task SaveAsync()
    {
        var input = _write(new CatalogValue(0, _name.Text.Trim(), _phone.Text.Trim(),
            _usesPhone ? 0 : _price.Value, !_usesPhone && _active.Checked));
        await BookingUi.SaveAsync(_selected is int id
            ? ApiClientService.PutAsJsonAsync($"{_endpoint}/{id}", input)
            : ApiClientService.PostAsJsonAsync(_endpoint, input));
        await ReloadAsync();
    }

    private async Task DeleteAsync()
    {
        if (_selected is not int id)
            throw new InvalidOperationException("Chọn khách hàng cần xóa.");
        if (MessageBox.Show(this, "Xóa khách hàng đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        await BookingUi.SaveAsync(ApiClientService.DeleteAsync($"{_endpoint}/{id}"));
        await ReloadAsync();
    }

    internal sealed record CatalogValue(int Id, string Name, string Phone, decimal Price, bool IsActive)
    {
        public string PriceText => BookingUi.Money(Price);
        public string Status => IsActive ? "Đang hoạt động" : "Ngừng hoạt động";
    }
}
