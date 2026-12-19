using CourseShopApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseShopApi.Data;

public class ShopDbContext : DbContext
{
    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Email)
            .IsUnique();

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Смартфоны" },
            new Category { Id = 2, Name = "Ноутбуки" },
            new Category { Id = 3, Name = "Аксессуары" }
        );

        modelBuilder.Entity<Brand>().HasData(
            new Brand { Id = 1, Name = "Apple" },
            new Brand { Id = 2, Name = "Samsung" },
            new Brand { Id = 3, Name = "Lenovo" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "iPhone 15", Price = 36000m, StockQty = 8, CategoryId = 1, BrandId = 1 },
            new Product { Id = 2, Name = "Galaxy S24", Price = 32000m, StockQty = 3, CategoryId = 1, BrandId = 2 },
            new Product { Id = 3, Name = "IdeaPad Slim 5", Price = 28500m, StockQty = 5, CategoryId = 2, BrandId = 3 },
            new Product { Id = 4, Name = "USB-C Charger 65W", Price = 1400m, StockQty = 2, CategoryId = 3, BrandId = 3 }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, FullName = "Олег Коваленко", Email = "oleg@example.com", City = "Киев" },
            new Customer { Id = 2, FullName = "Анна Мельник", Email = "anna@example.com", City = "Львов" }
        );

        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, CustomerId = 1, CreatedAt = new DateTime(2026, 11, 10, 12, 0, 0, DateTimeKind.Utc), Status = "Paid" },
            new Order { Id = 2, CustomerId = 2, CreatedAt = new DateTime(2026, 11, 15, 14, 30, 0, DateTimeKind.Utc), Status = "Shipped" }
        );

        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 36000m },
            new OrderItem { Id = 2, OrderId = 1, ProductId = 4, Quantity = 2, UnitPrice = 1400m },
            new OrderItem { Id = 3, OrderId = 2, ProductId = 3, Quantity = 1, UnitPrice = 28500m }
        );
    }
}
