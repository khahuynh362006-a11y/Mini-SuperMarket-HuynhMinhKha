using Badminton.Contracts;

namespace MiniSupermarket.WinForms;

internal sealed class FormMainShell : Form
{
    private readonly Panel panelMainContent = new() { Dock = DockStyle.Fill, BackColor = BookingUi.Surface };
    private readonly Label lblTitle = BookingUi.Heading("", 17);
    private readonly List<MenuEntry> _menu = [];
    private readonly MenuEntry _schedule;
    private readonly MenuEntry _courts;
    private Form? _current;
    private MenuEntry? _selected;
    private DateTime _scheduleDay = BookingTime.VietnamToday;

    internal FormMainShell()
    {
        Text = "Quản lý đặt sân cầu lông";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1280, 760);
        MinimumSize = new Size(1080, 650);
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = BookingUi.Surface;

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = BookingUi.Navy };
        var brand = BookingUi.Heading("ĐẶT SÂN CẦU LÔNG", 13);
        brand.Dock = DockStyle.Top;
        brand.Height = 85;
        brand.Padding = new Padding(17, 0, 0, 0);
        brand.ForeColor = Color.White;
        brand.TextAlign = ContentAlignment.MiddleLeft;
        var navigation = BookingUi.Stack();
        navigation.Dock = DockStyle.Top;
        navigation.AutoSize = true;
        navigation.Padding = new Padding(10, 2, 10, 0);

        _schedule = AddMenu(navigation, "Lịch đặt sân", "Lịch đặt sân",
            () => new FormBookingDashboard(_scheduleDay, OpenCharges), BookingRoles.Admin, BookingRoles.Cashier);
        _courts = AddMenu(navigation, "Quản lý sân", "Sân cầu lông và giá thuê",
            () => new CatalogPage<CourtItem, CourtInput>("courts", false,
                item => new(item.Id, item.Name, "", item.HourlyRate, item.IsActive),
                value => new CourtInput { Name = value.Name, HourlyRate = value.Price, IsActive = value.IsActive }),
            BookingRoles.Admin, BookingRoles.Operations);
        AddMenu(navigation, "Dịch vụ", "Danh mục dịch vụ",
            () => new CatalogPage<ServiceItem, ServiceInput>("services", false,
                item => new(item.Id, item.Name, "", item.Price, item.IsActive),
                value => new ServiceInput { Name = value.Name, Price = value.Price, IsActive = value.IsActive }),
            BookingRoles.Admin, BookingRoles.Operations);
        AddMenu(navigation, "Khách hàng", "Khách hàng",
            () => new CatalogPage<CustomerItem, CustomerInput>("customers", true,
                item => new(item.Id, item.Name, item.Phone, 0, true),
                value => new CustomerInput { Name = value.Name, Phone = value.Phone },
                canDelete: SessionManager.CurrentRole == BookingRoles.Admin),
            BookingRoles.Admin, BookingRoles.Cashier);
        AddMenu(navigation, "Báo cáo doanh thu", "Báo cáo doanh thu và sử dụng sân",
            () => new FormQuickReport(), BookingRoles.Admin);
        AddMenu(navigation, "Quản trị tài khoản", "Tài khoản và phân quyền", OpenUsers, BookingRoles.Admin);

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(12) };
        var logout = BookingUi.Button("Đăng xuất", BookingUi.NavyLight, Color.FromArgb(255, 193, 194));
        logout.Dock = DockStyle.Fill;
        logout.Click += (_, _) =>
        {
            if (MessageBox.Show(this, "Đăng xuất phiên hiện tại?", "Xác nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                SignOut();
        };
        footer.Controls.Add(logout);
        sidebar.Controls.Add(navigation);
        sidebar.Controls.Add(brand);
        sidebar.Controls.Add(footer);

        var workspace = new Panel { Dock = DockStyle.Fill };
        workspace.Controls.Add(panelMainContent);
        workspace.Controls.Add(BuildHeader());
        Controls.Add(workspace);
        Controls.Add(sidebar);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        foreach (var entry in _menu)
            entry.Button.Visible = HasAccess(entry);

        MenuEntry? defaultScreen = SessionManager.CurrentRole == BookingRoles.Operations ? _courts :
            SessionManager.CurrentRole is BookingRoles.Admin or BookingRoles.Cashier ? _schedule : null;
        if (defaultScreen is null || !HasAccess(defaultScreen))
        {
            MessageBox.Show(this, "Tài khoản chưa có quyền mở màn hình làm việc.", "Từ chối truy cập",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            SignOut();
            return;
        }
        Open(defaultScreen);
    }

    private Control BuildHeader()
    {
        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Top, Height = 72, ColumnCount = 2, RowCount = 1, BackColor = Color.White,
            Padding = new Padding(16, 8, 18, 8)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.AutoEllipsis = true;
        var identity = new Panel { Dock = DockStyle.Fill };
        var name = BookingUi.Heading(SessionManager.CurrentFullName, 11);
        string roleLabel = BookingUi.RoleName(SessionManager.CurrentRole);
        var role = BookingUi.Heading($"{roleLabel}  ·  {SessionManager.CurrentUsername}", 9, BookingUi.Green);
        foreach (var label in new[] { name, role })
        {
            label.Dock = DockStyle.Top;
            label.Height = 25;
            label.TextAlign = ContentAlignment.MiddleRight;
            label.AutoEllipsis = true;
        }
        identity.Controls.Add(role);
        identity.Controls.Add(name);
        header.Controls.Add(lblTitle, 0, 0);
        header.Controls.Add(identity, 1, 0);
        return header;
    }

    private MenuEntry AddMenu(TableLayoutPanel navigation, string label, string heading, Func<Form> factory,
        params string[] roles)
    {
        var button = BookingUi.Button(label, BookingUi.Navy, BookingUi.MenuText);
        button.AutoSize = false;
        button.Height = 44;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Padding = new Padding(12, 0, 0, 0);
        button.Margin = new Padding(0, 0, 0, 5);
        button.FlatAppearance.MouseOverBackColor = BookingUi.NavyLight;
        var entry = new MenuEntry(button, heading, factory, roles);
        button.Click += (_, _) => Open(entry);
        BookingUi.Row(navigation, button);
        _menu.Add(entry);
        return entry;
    }

    private static bool HasAccess(MenuEntry entry) => SessionManager.JwtToken.Length > 0 &&
        entry.Roles.Contains(SessionManager.CurrentRole);

    private void Open(MenuEntry entry, Func<Form>? details = null, string? title = null)
    {
        if (!HasAccess(entry))
        {
            MessageBox.Show(this, "Vai trò hiện tại không có quyền mở màn hình này.", "Từ chối truy cập",
                MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        if (details is null && entry == _selected && _current is not FormBookingCharges)
            return;

        if (_current is FormBookingDashboard schedule)
            _scheduleDay = schedule.SelectedDay;
        _current?.Dispose();
        if (_selected is not null)
        {
            _selected.Button.BackColor = BookingUi.Navy;
            _selected.Button.ForeColor = BookingUi.MenuText;
        }

        var child = (details ?? entry.Factory)();
        child.TopLevel = false;
        child.FormBorderStyle = FormBorderStyle.None;
        child.Dock = DockStyle.Fill;
        panelMainContent.Controls.Add(child);
        _current = child;
        _selected = entry;
        lblTitle.Text = title ?? entry.Title;
        entry.Button.BackColor = BookingUi.Green;
        entry.Button.ForeColor = Color.White;
        child.Show();
    }

    private void OpenCharges(int id) => Open(_schedule, () => new FormBookingCharges(id, () => Open(_schedule)),
        $"Dịch vụ và thanh toán · Lịch #{id}");

    private Form OpenUsers()
    {
        var users = new FormUserManagement();
        users.SignOutRequested += (_, _) => SignOut();
        return users;
    }

    private void SignOut()
    {
        SessionManager.Clear();
        DialogResult = DialogResult.Retry;
    }

    private sealed record MenuEntry(Button Button, string Title, Func<Form> Factory, string[] Roles);
}
