using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using Microsoft.AspNetCore.Authorization;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize] // Bắt buộc phải có Token mới gọi được các API trong Controller này
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    // Dữ liệu In-Memory: khởi tạo lại khi dừng và chạy lại API.
    private static readonly object Gate = new();
    private static readonly List<Category> Items = new()
    {
        new() { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
        new() { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
        new() { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
        new() { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
        new() { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" }
    };
    private static int nextId = 6;
    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard()
    {
        return Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini." });
    }

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos()
    {
        return Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        lock (Gate) return Ok(Items.Select(Copy).ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        lock (Gate)
        {
            var item = Items.Find(x => x.CategoryId == id);
            return item is null ? NotFound(new { message = "Không tìm thấy nhóm hàng!" }) : Ok(Copy(item));
        }
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
        lock (Gate)
            return Ok(Items.Where(x => x.CategoryName.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase)).Select(Copy).ToList());
    }

    [HttpPost]
    public IActionResult Create(Category input)
    {
        lock (Gate)
        {
            var error = Validate(input, 0);
            if (error is not null) return error;
            input.CategoryId = nextId++;
            Items.Add(Copy(input));
            return CreatedAtAction(nameof(GetById), new { id = input.CategoryId }, input);
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Category input)
    {
        lock (Gate)
        {
            var current = Items.Find(x => x.CategoryId == id);
            if (current is null) return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
            var error = Validate(input, id);
            if (error is not null) return error;
            current.CategoryName = input.CategoryName;
            current.Description = input.Description;
            return NoContent();
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        lock (Gate)
        {
            var current = Items.Find(x => x.CategoryId == id);
            if (current is null) return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
            Items.Remove(current);
            return NoContent();
        }
    }

    private IActionResult? Validate(Category input, int excludeId)
    {
        if (string.IsNullOrWhiteSpace(input.CategoryName))
            return BadRequest(new { message = "Vui lòng nhập đầy đủ tên nhóm hàng!" });
        input.CategoryName = input.CategoryName.Trim();

        return null;
    }

    private static Category Copy(Category x) => new()
    {
        CategoryId = x.CategoryId,
        CategoryName = x.CategoryName,
        Description = x.Description
    };
}
