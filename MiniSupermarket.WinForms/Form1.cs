namespace MiniSupermarket.WinForms;

public class Form1 : Form
{
    public Form1()
    {
        Text = "Mini-SuperMarket - MaiPhucTan";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(480, 180);
        Font = new Font("Segoe UI", 10);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(25), FlowDirection = FlowDirection.TopDown };
        var categories = new Button { Text = "Quản lý nhóm hàng", Size = new Size(410, 48) };
        var customers = new Button { Text = "Quản lý khách hàng", Size = new Size(410, 48) };
        categories.Click += (_, _) => { using var form = new FormCategoryManagement(); form.ShowDialog(this); };
        customers.Click += (_, _) => { using var form = new FormCustomerManagement(); form.ShowDialog(this); };
        panel.Controls.AddRange(new Control[] { categories, customers });
        Controls.Add(panel);
    }
}
