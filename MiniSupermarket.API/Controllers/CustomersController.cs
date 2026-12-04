using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    // Dữ liệu In-Memory: khởi tạo lại khi dừng và chạy lại API.
    private static readonly object Gate = new();
    private static readonly List<Customer> Items = new()
    {
        new() { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
        new() { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
        new() { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" },
        new() { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "Quận Bình Thạnh, TP. HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
        new() { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Quận Phú Nhuận, TP. HCM", RewardPoints = 80, MembershipRank = "Bạc" }
    };
    private static int nextId = 6;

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
            var item = Items.Find(x => x.CustomerId == id);
            return item is null ? NotFound(new { message = "Không tìm thấy khách hàng!" }) : Ok(Copy(item));
        }
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
        lock (Gate)
            return Ok(Items.Where(x => x.CustomerName.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase) || x.PhoneNumber.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase)).Select(Copy).ToList());
    }

    [HttpPost]
    public IActionResult Create(Customer input)
    {
        lock (Gate)
        {
            var error = Validate(input, 0);
            if (error is not null) return error;
            input.CustomerId = nextId++;
            Items.Add(Copy(input));
            return CreatedAtAction(nameof(GetById), new { id = input.CustomerId }, input);
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Customer input)
    {
        lock (Gate)
        {
            var current = Items.Find(x => x.CustomerId == id);
            if (current is null) return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            var error = Validate(input, id);
            if (error is not null) return error;
            current.CustomerName = input.CustomerName;
            current.PhoneNumber = input.PhoneNumber;
            current.Address = input.Address;
            current.RewardPoints = input.RewardPoints;
            current.MembershipRank = input.MembershipRank;
            return NoContent();
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        lock (Gate)
        {
            var current = Items.Find(x => x.CustomerId == id);
            if (current is null) return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            Items.Remove(current);
            return NoContent();
        }
    }

    private IActionResult? Validate(Customer input, int excludeId)
    {
        if (string.IsNullOrWhiteSpace(input.CustomerName) || string.IsNullOrWhiteSpace(input.PhoneNumber))
            return BadRequest(new { message = "Vui lòng nhập đầy đủ tên và số điện thoại!" });
        input.CustomerName = input.CustomerName.Trim();
        input.PhoneNumber = input.PhoneNumber.Trim();
            if (Items.Any(x => x.PhoneNumber == input.PhoneNumber && x.CustomerId != excludeId))
                return Conflict(new { message = "Số điện thoại đã tồn tại!" });
        return null;
    }

    private static Customer Copy(Customer x) => new()
    {
        CustomerId = x.CustomerId,
        CustomerName = x.CustomerName,
        PhoneNumber = x.PhoneNumber,
        Address = x.Address,
        RewardPoints = x.RewardPoints,
        MembershipRank = x.MembershipRank
    };
}
