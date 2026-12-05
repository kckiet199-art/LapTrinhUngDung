namespace MiniSupermarket.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var menu = new Form
        {
            Text = "Quản lý Siêu thị Mini",
            StartPosition = FormStartPosition.CenterScreen,
            ClientSize = new Size(420, 135)
        };

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20) };
        var categories = new Button { Text = "Quản lý nhóm hàng", AutoSize = true };
        var customers = new Button { Text = "Quản lý khách hàng", AutoSize = true };

        categories.Click += (_, _) =>
        {
            using var form = new FormCategoryManagement();
            form.ShowDialog(menu);
        };
        customers.Click += (_, _) =>
        {
            using var form = new FormCustomerManagement();
            form.ShowDialog(menu);
        };

        buttons.Controls.AddRange(new Control[] { categories, customers });
        menu.Controls.Add(buttons);
        Application.Run(menu);
    }
}