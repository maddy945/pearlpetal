using PearlPetal.Web.Data;
using PearlPetal.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace PearlPetal.Tests;

public static class TestHelpers
{
    // Each test gets its own in-memory database so tests don't affect each other.
    public static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    public static Product CreateProduct(int id, int stock, bool isActive = true) => new()
    {
        Id = id,
        Name = $"Test Product {id}",
        Description = "Test description",
        Price = 10m,
        StockQuantity = stock,
        CategoryId = 1,
        ImageUrl = "/images/products/placeholder.png",
        IsActive = isActive,
        CreatedAtUtc = DateTime.UtcNow
    };
}
