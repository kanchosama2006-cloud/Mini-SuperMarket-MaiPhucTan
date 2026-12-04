namespace MiniSupermarket.WinForms;

public partial class FormCustomerManagement
{
    private TextBox txtCustomerId = null!;
    private TextBox txtCustomerName = null!;
    private TextBox txtPhoneNumber = null!;
    private TextBox txtAddress = null!;
    private TextBox txtRewardPoints = null!;
    private ComboBox cboMembershipRank = null!;
    private TextBox txtKeyword = null!;
    private DataGridView dgvCustomers = null!;
    private Button btnLoad = null!, btnAdd = null!, btnUpdate = null!, btnDelete = null!, btnSearch = null!;

    private void InitializeComponent()
    {
        Text = "Quản lý khách hàng";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1050, 650);
        MinimumSize = new Size(950, 620);
        Font = new Font("Segoe UI", 10);
        AutoScaleMode = AutoScaleMode.Font;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1, RowCount = 4 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 220));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6 };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        txtCustomerId = new() { Name = "txtCustomerId", Dock = DockStyle.Fill, ReadOnly = true };
        editor.Controls.Add(new Label { Text = "Mã khách hàng", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        editor.Controls.Add(txtCustomerId, 1, 0);
        txtCustomerName = new() { Name = "txtCustomerName", Dock = DockStyle.Fill };
        editor.Controls.Add(new Label { Text = "Tên khách hàng", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        editor.Controls.Add(txtCustomerName, 1, 1);
        txtPhoneNumber = new() { Name = "txtPhoneNumber", Dock = DockStyle.Fill };
        editor.Controls.Add(new Label { Text = "Số điện thoại", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        editor.Controls.Add(txtPhoneNumber, 1, 2);
        txtAddress = new() { Name = "txtAddress", Dock = DockStyle.Fill };
        editor.Controls.Add(new Label { Text = "Địa chỉ", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
        editor.Controls.Add(txtAddress, 1, 3);
        txtRewardPoints = new() { Name = "txtRewardPoints", Dock = DockStyle.Fill };
        txtRewardPoints.Text = "0";
        editor.Controls.Add(new Label { Text = "Điểm tích lũy", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 4);
        editor.Controls.Add(txtRewardPoints, 1, 4);
        cboMembershipRank = new() { Name = "cboMembershipRank", Dock = DockStyle.Fill };
        cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
        cboMembershipRank.SelectedIndex = 0;
        editor.Controls.Add(new Label { Text = "Hạng thành viên", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 5);
        editor.Controls.Add(cboMembershipRank, 1, 5);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill };
        btnLoad = new Button { Name = "btnLoad", Text = "Tải lại", Width = 120, Height = 34 };
        btnAdd = new Button { Name = "btnAdd", Text = "Thêm", Width = 120, Height = 34 };
        btnUpdate = new Button { Name = "btnUpdate", Text = "Cập nhật", Width = 120, Height = 34 };
        btnDelete = new Button { Name = "btnDelete", Text = "Xóa", Width = 120, Height = 34 };
        actions.Controls.AddRange(new Control[] { btnLoad, btnAdd, btnUpdate, btnDelete });
        var search = new FlowLayoutPanel { Dock = DockStyle.Fill };
        txtKeyword = new TextBox { Name = "txtKeyword", Width = 360, PlaceholderText = "Tên hoặc số điện thoại" };
        btnSearch = new Button { Name = "btnSearch", Text = "Tìm kiếm", Width = 120, Height = 34 };
        search.Controls.AddRange(new Control[] { txtKeyword, btnSearch });
        dgvCustomers = new DataGridView { Name = "dgvCustomers", Dock = DockStyle.Fill, ReadOnly = true,
            AutoGenerateColumns = false, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
        dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "CustomerId", DataPropertyName = "CustomerId", HeaderText = "Mã khách hàng" });
        dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "CustomerName", DataPropertyName = "CustomerName", HeaderText = "Tên khách hàng" });
        dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "PhoneNumber", DataPropertyName = "PhoneNumber", HeaderText = "Số điện thoại" });
        dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Address", DataPropertyName = "Address", HeaderText = "Địa chỉ" });
        dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "RewardPoints", DataPropertyName = "RewardPoints", HeaderText = "Điểm tích lũy" });
        dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn { Name = "MembershipRank", DataPropertyName = "MembershipRank", HeaderText = "Hạng thành viên" });
        layout.Controls.Add(editor, 0, 0);
        layout.Controls.Add(actions, 0, 1);
        layout.Controls.Add(search, 0, 2);
        layout.Controls.Add(dgvCustomers, 0, 3);
        Controls.Add(layout);
        Load += async (_, _) => await RunAsync(LoadDataAsync);
        btnLoad.Click += async (_, _) => await RunAsync(async () => { txtKeyword.Clear(); await LoadDataAsync(); });
        btnSearch.Click += async (_, _) => await RunAsync(LoadDataAsync);
        btnAdd.Click += async (_, _) => await RunAsync(() => SaveAsync(false));
        btnUpdate.Click += async (_, _) => await RunAsync(() => SaveAsync(true));
        btnDelete.Click += async (_, _) => await RunAsync(DeleteAsync);
        dgvCustomers.CellClick += SelectRow;
    }
}
