namespace MiniSupermarket.WinForms;

internal sealed class FormEmployees : Form
{
    public FormEmployees(PosPracticeClient client)
    {
        Text = "Nhân viên";
        BusinessUi.Setup(this);
        var grid = BusinessUi.Grid();
        var refresh = BusinessUi.Button("Tải lại nhân viên", Color.SteelBlue);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52 };
        toolbar.Controls.Add(refresh);
        Controls.Add(grid);
        Controls.Add(toolbar);
        async Task LoadEmployees() => await BusinessUi.RunAsync(this, async () =>
            grid.DataSource = (await client.GetEmployeesAsync()).ToList());
        refresh.Click += async (_, _) => await LoadEmployees();
        Shown += async (_, _) => await LoadEmployees();
    }
}
