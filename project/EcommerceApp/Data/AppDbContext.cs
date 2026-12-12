using Microsoft.EntityFrameworkCore;
using EcommerceApp.Models;

namespace EcommerceApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
        modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);
        modelBuilder.Entity<OrderItem>().Property(oi => oi.UnitPrice).HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .HasMany(o => o.OrderItems)
            .WithOne(oi => oi.Order)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // 1. Seed Categories FIRST (required for Product.CategoryId FK)
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics" },
            new Category { Id = 2, Name = "Clothing" }
        );

        // 2. Seed Products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Sample Product 1", Description = "Description for Sample Product 1", Price = 19.99m, StockQuantity = 50, CategoryId = 1 },
            new Product { Id = 2, Name = "Sample Product 2", Description = "Description for Sample Product 2", Price = 29.99m, StockQuantity = 35, CategoryId = 2 },
            new Product { Id = 3, Name = "Sample Product 3", Description = "Description for Sample Product 3", Price = 39.99m, StockQuantity = 20, CategoryId = 1 },
            new Product { Id = 4, Name = "Sample Product 4", Description = "Description for Sample Product 4", Price = 49.99m, StockQuantity = 15, CategoryId = 2 }
        );

        // 3. Seed Orders (use static dates for HasData)
        modelBuilder.Entity<Order>().HasData(
            new Order
            {
                Id = 1,
                CustomerName = "Aarav Sharma",
                CustomerEmail = "aarav@example.com",
                ShippingAddress = "42 Civil Lines, Nagpur, Maharashtra",
                OrderDate = new DateTime(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc),
                Status = OrderStatus.Delivered,
                TotalAmount = 79.97m
            },
            new Order
            {
                Id = 2,
                CustomerName = "Priya Nair",
                CustomerEmail = "priya@example.com",
                ShippingAddress = "18 Dharampeth, Nagpur, Maharashtra",
                OrderDate = new DateTime(2026, 12, 9, 14, 30, 0, DateTimeKind.Utc),
                Status = OrderStatus.Shipped,
                TotalAmount = 39.99m
            }
        );

        // 4. Seed OrderItems
        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 19.99m },
            new OrderItem { Id = 2, OrderId = 1, ProductId = 2, Quantity = 2, UnitPrice = 29.99m },
            new OrderItem { Id = 3, OrderId = 2, ProductId = 3, Quantity = 1, UnitPrice = 39.99m }
        );
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
}