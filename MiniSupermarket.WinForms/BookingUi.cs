using System.Net.Http.Json;
using Badminton.Contracts;

namespace MiniSupermarket.WinForms;

internal static class BookingUi
{
    internal static readonly Color Navy = Color.FromArgb(26, 40, 43);
    internal static readonly Color NavyLight = Color.FromArgb(46, 64, 66);
    internal static readonly Color MenuText = Color.FromArgb(219, 233, 230);
    internal static readonly Color Surface = Color.FromArgb(240, 245, 243);
    internal static readonly Color Ink = Color.FromArgb(25, 42, 46);
    internal static readonly Color Muted = Color.FromArgb(75, 94, 96);
    internal static readonly Color Green = Color.FromArgb(19, 112, 78);
    internal static readonly Color PaleGreen = Color.FromArgb(225, 243, 234);
    internal static readonly Color Blue = Color.FromArgb(38, 82, 144);
    internal static readonly Color Red = Color.FromArgb(157, 48, 61);
    internal static readonly Color Border = Color.FromArgb(219, 229, 226);

    internal static Button Button(string text, bool primary = false)
    {
        return Button(text, primary ? Green : PaleGreen, primary ? Color.White : Ink);
    }

    internal static Button Button(string text, Color background, Color foreground)
    {
        var button = new Button
        {
            Text = text, AutoSize = true, Height = 34, Padding = new Padding(8, 0, 8, 0),
            FlatStyle = FlatStyle.Flat, BackColor = background, ForeColor = foreground,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    internal static Label Heading(string text, float size, Color? color = null) =>
        new() { Text = text, Font = new Font("Segoe UI", size, FontStyle.Bold), ForeColor = color ?? Ink };

    internal static TableLayoutPanel Metrics(params (string Caption, Label Value, Color Accent)[] metrics)
    {
        var layout = new TableLayoutPanel { MinimumSize = new Size(0, 79), ColumnCount = metrics.Length, RowCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        foreach (var metric in metrics)
        {
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / metrics.Length));
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 8, 7) };
            var stripe = new Panel { Dock = DockStyle.Top, Height = 3, BackColor = metric.Accent };
            var caption = Heading(metric.Caption, 9, Muted);
            caption.Dock = DockStyle.Top;
            caption.Height = 26;
            caption.Padding = new Padding(10, 6, 0, 0);
            metric.Value.Dock = DockStyle.Fill;
            metric.Value.Padding = new Padding(10, 0, 4, 0);
            metric.Value.TextAlign = ContentAlignment.MiddleLeft;
            metric.Value.AutoEllipsis = true;
            card.Controls.Add(metric.Value);
            card.Controls.Add(caption);
            card.Controls.Add(stripe);
            layout.Controls.Add(card);
        }
        layout.GetControlFromPosition(metrics.Length - 1, 0)!.Margin = new Padding(0, 0, 0, 7);
        return layout;
    }

    internal static FlowLayoutPanel Flow(params Control[] controls)
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        panel.Controls.AddRange(controls);
        return panel;
    }

    internal static Label Label(string text) =>
        new() { Text = text, AutoSize = true, Margin = new Padding(3, 8, 3, 3) };

    internal static TableLayoutPanel Stack()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        return layout;
    }

    internal static void Row(TableLayoutPanel layout, Control control, bool fill = false)
    {
        int row = layout.RowCount++;
        layout.RowStyles.Add(fill ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.AutoSize));
        control.Dock = DockStyle.Fill;
        layout.Controls.Add(control, 0, row);
    }

    internal static DataGridView Grid(params (string Header, string Property, int Weight)[] columns)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle, RowTemplate = { Height = 29 }
        };
        StyleGrid(grid);
        foreach (var column in columns)
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = column.Header, DataPropertyName = column.Property, FillWeight = column.Weight,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        return grid;
    }

    internal static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Border;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 35;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Navy, ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold),
            SelectionBackColor = Navy, Padding = new Padding(4, 0, 0, 0)
        };
        grid.DefaultCellStyle.SelectionBackColor = PaleGreen;
        grid.DefaultCellStyle.SelectionForeColor = Ink;
        grid.DefaultCellStyle.ForeColor = Ink;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Surface;
    }

    internal static void Bind<T>(DataGridView grid, IReadOnlyList<T> rows)
    {
        grid.DataSource = rows.ToList();
        grid.CurrentCell = null;
        grid.ClearSelection();
    }

    internal static async Task SaveAsync(Task<HttpResponseMessage> request)
    {
        using var response = await request;
        if (response.IsSuccessStatusCode)
            return;

        var error = await response.Content.ReadFromJsonAsync<ApiError>();
        var detail = error?.Message ?? error?.Errors?.Values.SelectMany(messages => messages).FirstOrDefault();
        throw new InvalidOperationException(detail ?? $"Yêu cầu thất bại ({(int)response.StatusCode}).");
    }

    internal static async Task RunAsync(Control owner, Control scope, Func<Task> work)
    {
        if (!scope.Enabled)
            return;

        scope.Enabled = false;
        try
        {
            await work();
        }
        catch (Exception error)
        {
            if (!owner.IsDisposed)
                MessageBox.Show(owner, ApiClientService.GetErrorMessage(error), "Quản lý sân cầu lông",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            if (!scope.IsDisposed)
                scope.Enabled = true;
        }
    }

    internal static string RoleName(string role) => role switch
    {
        BookingRoles.Admin => "Quản trị viên",
        BookingRoles.Cashier => "Lễ tân",
        BookingRoles.Operations => "Vận hành sân",
        _ => role
    };

    internal static string Slot(int hour) => $"{hour:00}:00 – {(hour + 1) % 24:00}:00";
    internal static string Money(decimal amount) => $"{amount:#,0.##} đ";

    private sealed record ApiError(string? Message, Dictionary<string, string[]>? Errors);
}
