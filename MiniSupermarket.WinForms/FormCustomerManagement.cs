using System.Net.Http.Json;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms;

public partial class FormCustomerManagement : Form
{
    public FormCustomerManagement() => InitializeComponent();

    // Mọi thao tác gọi mạng đều đi qua đây để hiện lỗi và ngăn bấm lặp.
    private async Task RunAsync(Func<Task> action)
    {
        try
        {
            Enabled = false;
            UseWaitCursor = true;
            await action();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException or System.Text.Json.JsonException)
        {
            MessageBox.Show(this, "Không thực hiện được thao tác: " + ex.Message,
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally { Enabled = true; UseWaitCursor = false; }
    }

    private async Task LoadDataAsync()
    {
        string keyword = txtKeyword.Text.Trim();
        string path = string.IsNullOrEmpty(keyword) ? "customers" :
            "customers/search?keyword=" + Uri.EscapeDataString(keyword);
        using var response = await ApiClient.Client.GetAsync(path);
        await ApiClient.CheckAsync(response);
        dgvCustomers.DataSource = await response.Content.ReadFromJsonAsync<List<CustomerDto>>() ?? new();
        dgvCustomers.ClearSelection();
        ClearInputs();
    }

    private void SelectRow(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvCustomers.Rows[e.RowIndex].DataBoundItem is not CustomerDto item) return;
        txtCustomerId.Text = item.CustomerId.ToString();
        txtCustomerName.Text = item.CustomerName.ToString();
        txtPhoneNumber.Text = item.PhoneNumber.ToString();
        txtAddress.Text = item.Address?.ToString() ?? string.Empty;
        txtRewardPoints.Text = item.RewardPoints.ToString();
        cboMembershipRank.Text = item.MembershipRank.ToString();
    }

    private async Task SaveAsync(bool update)
    {
        int id = 0;
        if (update && !int.TryParse(txtCustomerId.Text, out id))
            throw new InvalidOperationException("Vui lòng chọn khách hàng cần sửa!");
        if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
            throw new InvalidOperationException("Vui lòng nhập tên và số điện thoại!");
        if (!int.TryParse(txtRewardPoints.Text, out int points))
            throw new InvalidOperationException("Điểm tích lũy phải là số nguyên!");
        var input = new CustomerDto
        {
            CustomerId = id,
            CustomerName = txtCustomerName.Text.Trim(),
            PhoneNumber = txtPhoneNumber.Text.Trim(),
            Address = txtAddress.Text.Trim(),
            RewardPoints = points,
            MembershipRank = cboMembershipRank.Text.Trim()
        };
        using var response = update
            ? await ApiClient.Client.PutAsJsonAsync($"customers/{id}", input)
            : await ApiClient.Client.PostAsJsonAsync("customers", input);
        await ApiClient.CheckAsync(response);
        txtKeyword.Clear();
        await LoadDataAsync();
        MessageBox.Show(this, update ? "Cập nhật thành công!" : "Thêm thành công!", "Thông báo");
    }

    private async Task DeleteAsync()
    {
        if (!int.TryParse(txtCustomerId.Text, out int id))
            throw new InvalidOperationException("Vui lòng chọn khách hàng cần xóa!");
        if (MessageBox.Show(this, $"Xóa khách hàng mã {id}?", "Xác nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;
        using var response = await ApiClient.Client.DeleteAsync($"customers/{id}");
        await ApiClient.CheckAsync(response);
        await LoadDataAsync();
        MessageBox.Show(this, "Xóa thành công!", "Thông báo");
    }

    private void ClearInputs()
    {
        txtCustomerId.Clear();
        txtCustomerName.Clear();
        txtPhoneNumber.Clear();
        txtAddress.Clear();
        txtRewardPoints.Text = "0";
        cboMembershipRank.SelectedIndex = 0;
    }
}
