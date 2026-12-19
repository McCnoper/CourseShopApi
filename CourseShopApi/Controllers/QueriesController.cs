using CourseShopApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueriesController : ControllerBase
{
    private readonly ShopDbContext _db;

    public QueriesController(ShopDbContext db) => _db = db;

    // 1. Фільтр товарів дорожче заданої ціни
    [HttpGet("products-above-price")]
    public async Task<IActionResult> ProductsAbovePrice([FromQuery] decimal minPrice = 10000)
    {
        var result = await _db.Products
            .Where(p => p.Price >= minPrice)
            .OrderByDescending(p => p.Price)
            .Select(p => new { p.Name, p.Price, p.StockQty })
            .ToListAsync();
        return Ok(result);
    }

    // 2. Товари з низьким залишком на складі (агрегація / фільтр)
    [HttpGet("low-stock")]
    public async Task<IActionResult> LowStock([FromQuery] int maxQty = 5)
    {
        var result = await _db.Products
            .Where(p => p.StockQty <= maxQty)
            .Select(p => new { p.Name, p.StockQty, p.Price })
            .ToListAsync();
        return Ok(result);
    }

    // 3. Виручка та кількість проданих одиниць по категоріях (GROUP BY + SUM)
    [HttpGet("revenue-by-category")]
    public async Task<IActionResult> RevenueByCategory()
    {
        var result = await _db.OrderItems
            .Include(oi => oi.Product)
            .ThenInclude(p => p!.Category)
            .GroupBy(oi => oi.Product!.Category!.Name)
            .Select(g => new
            {
                Category = g.Key,
                TotalSoldQty = g.Sum(x => x.Quantity),
                TotalRevenue = g.Sum(x => x.Quantity * x.UnitPrice)
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ToListAsync();
        return Ok(result);
    }

    // 4. Загальна сума покупок по кожному клієнту (JOIN + SUM)
    [HttpGet("customer-totals")]
    public async Task<IActionResult> CustomerTotals()
    {
        var result = await _db.Customers
            .Select(c => new
            {
                c.FullName,
                c.City,
                OrdersCount = c.Orders.Count,
                TotalSpent = c.Orders
                    .SelectMany(o => o.Items)
                    .Sum(i => i.Quantity * i.UnitPrice)
            })
            .OrderByDescending(x => x.TotalSpent)
            .ToListAsync();
        return Ok(result);
    }

    // 5. Замовлення клієнтів із конкретного міста (пошук/фільтр)
    [HttpGet("orders-by-city")]
    public async Task<IActionResult> OrdersByCity([FromQuery] string city = "Киев")
    {
        var result = await _db.Orders
            .Include(o => o.Customer)
            .Where(o => o.Customer!.City == city)
            .Select(o => new
            {
                o.Id,
                Customer = o.Customer!.FullName,
                o.Customer.City,
                o.Status,
                o.CreatedAt
            })
            .ToListAsync();
        return Ok(result);
    }
}
