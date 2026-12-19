using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal static class BookingUi
{
    internal static readonly Color Navy = Color.FromArgb(20, 42, 63);
    internal static readonly Color Surface = Color.FromArgb(244, 247, 250);

    internal static Button Button(string text, bool primary = false)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 33, Padding = new Padding(8, 0, 8, 0) };
        if (primary)
        {
            button.BackColor = Navy;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
        }
        return button;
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
        grid.AlternatingRowsDefaultCellStyle.BackColor = Surface;
        foreach (var column in columns)
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = column.Header, DataPropertyName = column.Property, FillWeight = column.Weight,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
        return grid;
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

    internal static string Slot(int hour) => $"{hour:00}:00 – {(hour + 1) % 24:00}:00";
    internal static string Money(decimal amount) => $"{amount:#,0.##} đ";

    private sealed record ApiError(string? Message, Dictionary<string, string[]>? Errors);
}
