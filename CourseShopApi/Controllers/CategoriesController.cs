using CourseShopApi.Data;
using CourseShopApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseShopApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShopCrudController : ControllerBase
{
    private readonly ShopDbContext _db;

    public ShopCrudController(ShopDbContext db) => _db = db;

    // ---------- 1. CATEGORIES ----------
    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<Category>>> GetCategories() =>
        await _db.Categories.ToListAsync();

    [HttpPost("categories")]
    public async Task<ActionResult<Category>> CreateCategory(Category category)
    {
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return Ok(category);
    }

    [HttpPut("categories/{id}")]
    public async Task<IActionResult> UpdateCategory(int id, Category category)
    {
        var existing = await _db.Categories.FindAsync(id);
        if (existing is null) return NotFound();
        existing.Name = category.Name;
        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("categories/{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var existing = await _db.Categories.FindAsync(id);
        if (existing is null) return NotFound();
        _db.Categories.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ---------- 2. BRANDS ----------
    [HttpGet("brands")]
    public async Task<ActionResult<IEnumerable<Brand>>> GetBrands() =>
        await _db.Brands.ToListAsync();

    [HttpPost("brands")]
    public async Task<ActionResult<Brand>> CreateBrand(Brand brand)
    {
        _db.Brands.Add(brand);
        await _db.SaveChangesAsync();
        return Ok(brand);
    }

    [HttpPut("brands/{id}")]
    public async Task<IActionResult> UpdateBrand(int id, Brand brand)
    {
        var existing = await _db.Brands.FindAsync(id);
        if (existing is null) return NotFound();
        existing.Name = brand.Name;
        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("brands/{id}")]
    public async Task<IActionResult> DeleteBrand(int id)
    {
        var existing = await _db.Brands.FindAsync(id);
        if (existing is null) return NotFound();
        _db.Brands.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ---------- 3. PRODUCTS ----------
    [HttpGet("products")]
    public async Task<ActionResult<IEnumerable<object>>> GetProducts() =>
        await _db.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Select(p => new { p.Id, p.Name, p.Price, p.StockQty, Category = p.Category!.Name, Brand = p.Brand!.Name })
            .ToListAsync();

    [HttpPost("products")]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return Ok(product);
    }

    [HttpPut("products/{id}")]
    public async Task<IActionResult> UpdateProduct(int id, Product product)
    {
        var existing = await _db.Products.FindAsync(id);
        if (existing is null) return NotFound();
        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.StockQty = product.StockQty;
        existing.CategoryId = product.CategoryId;
        existing.BrandId = product.BrandId;
        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("products/{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var existing = await _db.Products.FindAsync(id);
        if (existing is null) return NotFound();
        _db.Products.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ---------- 4. CUSTOMERS ----------
    [HttpGet("customers")]
    public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers() =>
        await _db.Customers.ToListAsync();

    [HttpPost("customers")]
    public async Task<ActionResult<Customer>> CreateCustomer(Customer customer)
    {
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
        return Ok(customer);
    }

    [HttpPut("customers/{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, Customer customer)
    {
        var existing = await _db.Customers.FindAsync(id);
        if (existing is null) return NotFound();
        existing.FullName = customer.FullName;
        existing.Email = customer.Email;
        existing.City = customer.City;
        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("customers/{id}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var existing = await _db.Customers.FindAsync(id);
        if (existing is null) return NotFound();
        _db.Customers.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ---------- 5. ORDERS ----------
    [HttpGet("orders")]
    public async Task<ActionResult<IEnumerable<object>>> GetOrders() =>
        await _db.Orders
            .Include(o => o.Customer)
            .Select(o => new { o.Id, Customer = o.Customer!.FullName, o.CreatedAt, o.Status })
            .ToListAsync();

    [HttpPost("orders")]
    public async Task<ActionResult<Order>> CreateOrder(Order order)
    {
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        return Ok(order);
    }

    [HttpPut("orders/{id}")]
    public async Task<IActionResult> UpdateOrder(int id, Order order)
    {
        var existing = await _db.Orders.FindAsync(id);
        if (existing is null) return NotFound();
        existing.Status = order.Status;
        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("orders/{id}")]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var existing = await _db.Orders.FindAsync(id);
        if (existing is null) return NotFound();
        _db.Orders.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ---------- 6. ORDER ITEMS ----------
    [HttpGet("order-items")]
    public async Task<ActionResult<IEnumerable<object>>> GetOrderItems() =>
        await _db.OrderItems
            .Include(oi => oi.Product)
            .Select(oi => new { oi.Id, oi.OrderId, Product = oi.Product!.Name, oi.Quantity, oi.UnitPrice })
            .ToListAsync();

    [HttpPost("order-items")]
    public async Task<ActionResult<OrderItem>> CreateOrderItem(OrderItem item)
    {
        _db.OrderItems.Add(item);
        await _db.SaveChangesAsync();
        return Ok(item);
    }

    [HttpPut("order-items/{id}")]
    public async Task<IActionResult> UpdateOrderItem(int id, OrderItem item)
    {
        var existing = await _db.OrderItems.FindAsync(id);
        if (existing is null) return NotFound();
        existing.Quantity = item.Quantity;
        existing.UnitPrice = item.UnitPrice;
        await _db.SaveChangesAsync();
        return Ok(existing);
    }

    [HttpDelete("order-items/{id}")]
    public async Task<IActionResult> DeleteOrderItem(int id)
    {
        var existing = await _db.OrderItems.FindAsync(id);
        if (existing is null) return NotFound();
        _db.OrderItems.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
