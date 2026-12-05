using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/categories")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private static readonly object Sync = new();
    private static int _nextId = 4;
    private static readonly List<Category> Items = new()
    {
        new() { CategoryId = 1, CategoryName = "Bánh kẹo", Description = "Snack, kẹo" },
        new() { CategoryId = 2, CategoryName = "Đồ uống", Description = "Nước ngọt, trà" },
        new() { CategoryId = 3, CategoryName = "Sữa", Description = "Sữa tươi, phô mai" }
    };

    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard()
    {
        return Ok(new { message = "Chào mừng Admin!" });
    }

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos()
    {
        return Ok(new { message = "Màn hình POS thu ngân đã sẵn sàng." });
    }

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
            var item = Items.Find(x => x.CategoryId == id);
            if (item == null)
                return NotFound(new { message = "Không tìm thấy nhóm hàng." });

            return Ok(item);
        }
    }

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return GetAll();

        keyword = keyword.Trim();
        lock (Sync)
        {
            var results = Items.Where(x => x.CategoryName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            return Ok(results);
        }
    }

    [HttpPost]
    public IActionResult Create(Category item)
    {
        if (string.IsNullOrWhiteSpace(item.CategoryName))
            return BadRequest(new { message = "Vui lòng nhập tên nhóm hàng." });
        item.CategoryName = item.CategoryName.Trim();

        lock (Sync)
        {
            item.CategoryId = _nextId++;
            Items.Add(item);
            return CreatedAtAction(nameof(GetById), new { id = item.CategoryId }, item);
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Category item)
    {
        if (string.IsNullOrWhiteSpace(item.CategoryName))
            return BadRequest(new { message = "Vui lòng nhập tên nhóm hàng." });
        item.CategoryName = item.CategoryName.Trim();

        lock (Sync)
        {
            int index = Items.FindIndex(x => x.CategoryId == id);
            if (index < 0)
                return NotFound(new { message = "Không tìm thấy nhóm hàng." });

            item.CategoryId = id;
            Items[index] = item;
            return NoContent();
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        lock (Sync)
        {
            if (Items.RemoveAll(x => x.CategoryId == id) == 0)
                return NotFound(new { message = "Không tìm thấy nhóm hàng." });

            return NoContent();
        }
    }
}
