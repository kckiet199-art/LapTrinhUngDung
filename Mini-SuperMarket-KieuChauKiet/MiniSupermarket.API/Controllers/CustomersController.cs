using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize(Roles = "Admin,Cashier")]
public class CustomersController : ControllerBase
{
    private static readonly object Sync = new();
    private static int _nextId = 3;
    private static readonly List<Customer> Items = new()
    {
        new() { CustomerId = 1, FullName = "Nguyễn Văn An", PhoneNumber = "0900000001" },
        new() { CustomerId = 2, FullName = "Trần Thị Bình", PhoneNumber = "0900000002" }
    };

    [HttpGet]
    public IActionResult GetAll()
    {
        lock (Sync)
        {
            return Ok(Items.ToList());
        }
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        lock (Sync)
        {
            var item = Items.Find(x => x.CustomerId == id);
            if (item == null)
                return NotFound(new { message = "Không tìm thấy khách hàng." });

            return Ok(item);
        }
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return GetAll();

        keyword = keyword.Trim();
        var phoneKeyword = Customer.NormalizePhone(keyword);
        lock (Sync)
        {
            var results = Items.Where(x => x.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || (phoneKeyword.Length > 0 && x.PhoneNumber.Contains(phoneKeyword))).ToList();
            return Ok(results);
        }
    }

    [HttpPost]
    public IActionResult Create(Customer item)
    {
        lock (Sync)
        {
            if (Items.Any(x => x.PhoneNumber == item.PhoneNumber))
                return Conflict(new { message = "Số điện thoại đã tồn tại." });

            item.CustomerId = _nextId++;
            Items.Add(item);
            return CreatedAtAction(nameof(GetById), new { id = item.CustomerId }, item);
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Customer item)
    {
        lock (Sync)
        {
            int index = Items.FindIndex(x => x.CustomerId == id);
            if (index < 0)
                return NotFound(new { message = "Không tìm thấy khách hàng." });

            if (Items.Any(x => x.PhoneNumber == item.PhoneNumber && x.CustomerId != id))
                return Conflict(new { message = "Số điện thoại đã tồn tại." });

            item.CustomerId = id;
            Items[index] = item;
            return NoContent();
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        lock (Sync)
        {
            if (Items.RemoveAll(x => x.CustomerId == id) == 0)
                return NotFound(new { message = "Không tìm thấy khách hàng." });

            return NoContent();
        }
    }
}
