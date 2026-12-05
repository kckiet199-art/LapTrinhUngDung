using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/customers")]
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
        var phoneKeyword = NormalizePhone(keyword);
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
        if (string.IsNullOrWhiteSpace(item.FullName))
            return BadRequest(new { message = "Vui lòng nhập tên khách hàng." });
        item.FullName = item.FullName.Trim();
        if (string.IsNullOrWhiteSpace(item.PhoneNumber))
            return BadRequest(new { message = "Vui lòng nhập số điện thoại." });

        item.PhoneNumber = NormalizePhone(item.PhoneNumber);
        if (item.PhoneNumber.Length is < 9 or > 15 || item.PhoneNumber.Any(c => c is < '0' or > '9'))
            return BadRequest(new { message = "Số điện thoại phải có từ 9 đến 15 chữ số." });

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
        if (string.IsNullOrWhiteSpace(item.FullName))
            return BadRequest(new { message = "Vui lòng nhập tên khách hàng." });
        item.FullName = item.FullName.Trim();
        if (string.IsNullOrWhiteSpace(item.PhoneNumber))
            return BadRequest(new { message = "Vui lòng nhập số điện thoại." });

        item.PhoneNumber = NormalizePhone(item.PhoneNumber);
        if (item.PhoneNumber.Length is < 9 or > 15 || item.PhoneNumber.Any(c => c is < '0' or > '9'))
            return BadRequest(new { message = "Số điện thoại phải có từ 9 đến 15 chữ số." });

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
    public IActionResult Delete(int id)
    {
        lock (Sync)
        {
            if (Items.RemoveAll(x => x.CustomerId == id) == 0)
                return NotFound(new { message = "Không tìm thấy khách hàng." });

            return NoContent();
        }
    }

    private static string NormalizePhone(string phone)
    {
        string normalized = new(phone.Where(c => !char.IsWhiteSpace(c) && c != '-' && c != '.').ToArray());
        return normalized.StartsWith("+84", StringComparison.Ordinal)
            ? "0" + normalized[3..]
            : normalized;
    }
}