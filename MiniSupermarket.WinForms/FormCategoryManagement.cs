using System.Net.Http.Json;
using MiniSupermarket.WinForms.Models;

namespace MiniSupermarket.WinForms;

public partial class FormCategoryManagement : Form
{
    public FormCategoryManagement()
    {
        InitializeComponent();

        if (SessionManager.CurrentRole == "Cashier")
        {
            btnAdd.Enabled = false;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }
    }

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
        string path = string.IsNullOrEmpty(keyword) ? "categories" :
            "categories/search?keyword=" + Uri.EscapeDataString(keyword);
        using var response = await ApiClient.Client.GetAsync(path);
        await ApiClient.CheckAsync(response);
        dgvCategories.DataSource = await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? new();
        dgvCategories.ClearSelection();
        ClearInputs();
    }

    private void SelectRow(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvCategories.Rows[e.RowIndex].DataBoundItem is not CategoryDto item) return;
        txtId.Text = item.CategoryId.ToString();
        txtCategoryName.Text = item.CategoryName.ToString();
        txtDescription.Text = item.Description?.ToString() ?? string.Empty;
    }

    private async Task SaveAsync(bool update)
    {
        int id = 0;
        if (update && !int.TryParse(txtId.Text, out id))
            throw new InvalidOperationException("Vui lòng chọn nhóm hàng cần sửa!");
        if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            throw new InvalidOperationException("Vui lòng nhập tên nhóm hàng!");

        var input = new CategoryDto
        {
            CategoryId = id,
            CategoryName = txtCategoryName.Text.Trim(),
            Description = txtDescription.Text.Trim()
        };
        using var response = update
            ? await ApiClient.Client.PutAsJsonAsync($"categories/{id}", input)
            : await ApiClient.Client.PostAsJsonAsync("categories", input);
        await ApiClient.CheckAsync(response);
        txtKeyword.Clear();
        await LoadDataAsync();
        MessageBox.Show(this, update ? "Cập nhật thành công!" : "Thêm thành công!", "Thông báo");
    }

    private async Task DeleteAsync()
    {
        if (!int.TryParse(txtId.Text, out int id))
            throw new InvalidOperationException("Vui lòng chọn nhóm hàng cần xóa!");
        if (MessageBox.Show(this, $"Xóa nhóm hàng mã {id}?", "Xác nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;
        using var response = await ApiClient.Client.DeleteAsync($"categories/{id}");
        await ApiClient.CheckAsync(response);
        await LoadDataAsync();
        MessageBox.Show(this, "Xóa thành công!", "Thông báo");
    }

    private void ClearInputs()
    {
        txtId.Clear();
        txtCategoryName.Clear();
        txtDescription.Clear();
    }
}
