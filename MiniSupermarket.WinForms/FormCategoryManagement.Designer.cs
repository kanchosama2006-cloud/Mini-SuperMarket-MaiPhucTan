namespace MiniSupermarket.WinForms;

public partial class FormCategoryManagement
{
    private TextBox txtId = null!;
    private TextBox txtCategoryName = null!;
    private TextBox txtDescription = null!;
    private TextBox txtKeyword = null!;
    private DataGridView dgvCategories = null!;
    private Button btnLoad = null!, btnAdd = null!, btnUpdate = null!, btnDelete = null!, btnSearch = null!;

    private void InitializeComponent()
    {
        Text = "Quản lý nhóm hàng";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1050, 650);
        MinimumSize = new Size(950, 620);
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Font;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 4 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3 };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        txtId = new() { Name = "txtId", Dock = DockStyle.Fill, ReadOnly = true };
        editor.Controls.Add(new Label { Text = "Mã nhóm hàng", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        editor.Controls.Add(txtId, 1, 0);
        txtCategoryName = new() { Name = "txtCategoryName", Dock = DockStyle.Fill };
        editor.Controls.Add(new Label { Text = "Tên nhóm hàng", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        editor.Controls.Add(txtCategoryName, 1, 1);
        txtDescription = new() { Name = "txtDescription", Dock = DockStyle.Fill };
        editor.Controls.Add(new Label { Text = "Mô tả", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        editor.Controls.Add(txtDescription, 1, 2);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill };
        btnLoad = new Button { Name = "btnLoad", Text = "Tải lại", Width = 120, Height = 34 };
        btnAdd = new Button { Name = "btnAdd", Text = "Thêm", Width = 120, Height = 34 };
        btnUpdate = new Button { Name = "btnUpdate", Text = "Cập nhật", Width = 120, Height = 34 };
        btnDelete = new Button { Name = "btnDelete", Text = "Xóa", Width = 120, Height = 34 };
        actions.Controls.AddRange(new Control[] { btnLoad, btnAdd, btnUpdate, btnDelete });
        var search = new FlowLayoutPanel { Dock = DockStyle.Fill };
        txtKeyword = new TextBox { Name = "txtKeyword", Width = 360, PlaceholderText = "Tên nhóm hàng" };
        btnSearch = new Button { Name = "btnSearch", Text = "Tìm kiếm", Width = 120, Height = 34 };
        search.Controls.AddRange(new Control[] { txtKeyword, btnSearch });
        dgvCategories = new DataGridView { Name = "dgvCategories", Dock = DockStyle.Fill, ReadOnly = true,
            AutoGenerateColumns = false, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
        dgvCategories.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryId", DataPropertyName = "CategoryId", HeaderText = "Mã nhóm hàng" });
        dgvCategories.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryName", DataPropertyName = "CategoryName", HeaderText = "Tên nhóm hàng" });
        dgvCategories.Columns.Add(new DataGridViewTextBoxColumn { Name = "Description", DataPropertyName = "Description", HeaderText = "Mô tả" });
        layout.Controls.Add(editor, 0, 0);
        layout.Controls.Add(actions, 0, 1);
        layout.Controls.Add(search, 0, 2);
        layout.Controls.Add(dgvCategories, 0, 3);
        Controls.Add(layout);
        Load += async (_, _) => await RunAsync(LoadDataAsync);
        btnLoad.Click += async (_, _) => await RunAsync(async () => { txtKeyword.Clear(); await LoadDataAsync(); });
        btnSearch.Click += async (_, _) => await RunAsync(LoadDataAsync);
        btnAdd.Click += async (_, _) => await RunAsync(() => SaveAsync(false));
        btnUpdate.Click += async (_, _) => await RunAsync(() => SaveAsync(true));
        btnDelete.Click += async (_, _) => await RunAsync(DeleteAsync);
        dgvCategories.CellClick += SelectRow;
    }
}
