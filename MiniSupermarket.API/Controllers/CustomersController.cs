using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Authorize]
[Route("api/customers")]
public class CustomersController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await context.Customers.AsNoTracking().OrderBy(c => c.CustomerId).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await context.Customers.FindAsync(id);
        return item is null ? NotFound(new { message = "Không tìm thấy khách hàng!" }) : Ok(item);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
        keyword = keyword.Trim();
        return Ok(await context.Customers.AsNoTracking()
            .Where(c => c.CustomerName.Contains(keyword) || c.PhoneNumber.Contains(keyword))
            .OrderBy(c => c.CustomerId).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(Customer input)
    {
        Normalize(input);
        if (await PhoneExists(input.PhoneNumber, 0)) return DuplicatePhone();
        input.CustomerId = 0;
        context.Customers.Add(input);
        var error = await SaveAsync();
        if (error is not null) return error;
        return CreatedAtAction(nameof(GetById), new { id = input.CustomerId }, input);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Customer input)
    {
        var item = await context.Customers.FindAsync(id);
        if (item is null) return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
        Normalize(input);
        if (await PhoneExists(input.PhoneNumber, id)) return DuplicatePhone();
        item.CustomerName = input.CustomerName;
        item.PhoneNumber = input.PhoneNumber;
        item.Address = input.Address;
        item.RewardPoints = input.RewardPoints;
        item.MembershipRank = input.MembershipRank;
        return await SaveAsync() ?? NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.Customers.FindAsync(id);
        if (item is null) return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
        context.Customers.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }

    private Task<bool> PhoneExists(string phone, int exceptId) =>
        context.Customers.AnyAsync(c => c.PhoneNumber == phone && c.CustomerId != exceptId);
    private ConflictObjectResult DuplicatePhone() => Conflict(new { message = "Số điện thoại đã tồn tại!" });
    private async Task<IActionResult?> SaveAsync()
    {
        try { await context.SaveChangesAsync(); return null; }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        { return DuplicatePhone(); }
    }
    private static void Normalize(Customer input)
    {
        input.CustomerName = input.CustomerName.Trim();
        input.PhoneNumber = input.PhoneNumber.Trim();
        input.MembershipRank = input.MembershipRank.Trim();
    }
}