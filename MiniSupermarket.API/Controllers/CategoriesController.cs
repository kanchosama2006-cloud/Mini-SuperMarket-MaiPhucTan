using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize]
[Route("api/categories")]
public class CategoriesController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard() => Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini." });

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos() => Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await context.Categories.AsNoTracking().OrderBy(c => c.CategoryId).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await context.Categories.FindAsync(id);
        return item is null ? NotFound(new { message = "Không tìm thấy nhóm hàng!" }) : Ok(item);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
        keyword = keyword.Trim();
        return Ok(await context.Categories.AsNoTracking().Where(c => c.CategoryName.Contains(keyword))
            .OrderBy(c => c.CategoryId).ToListAsync());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Category input)
    {
        input.CategoryId = 0;
        input.CategoryName = input.CategoryName.Trim();
        input.Products.Clear();
        context.Categories.Add(input);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = input.CategoryId }, input);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, Category input)
    {
        var item = await context.Categories.FindAsync(id);
        if (item is null) return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
        item.CategoryName = input.CategoryName.Trim();
        item.Description = input.Description;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.Categories.FindAsync(id);
        if (item is null) return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
        if (await context.Products.AnyAsync(p => p.CategoryId == id))
            return Conflict(new { message = "Không thể xóa nhóm hàng đang có sản phẩm!" });
        context.Categories.Remove(item);
        try { await context.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 547 })
        { return Conflict(new { message = "Không thể xóa nhóm hàng đang có sản phẩm!" }); }
        return NoContent();
    }
}