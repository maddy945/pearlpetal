using PearlPetal.Web.Services;
using Xunit;

namespace PearlPetal.Tests;

public class InventoryServiceTests
{
    private readonly InventoryService _inventory = new();

    [Fact]
    public void ReduceStock_ReducesQuantity()
    {
        var product = TestHelpers.CreateProduct(1, stock: 5);

        _inventory.ReduceStock(product, 3);

        Assert.Equal(2, product.StockQuantity);
    }

    [Fact]
    public void ReduceStock_ThrowsWhenNotEnoughStock()
    {
        var product = TestHelpers.CreateProduct(1, stock: 2);

        Assert.Throws<InvalidOperationException>(() => _inventory.ReduceStock(product, 3));
        Assert.Equal(2, product.StockQuantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ReduceStock_ThrowsForZeroOrNegativeQuantity(int quantity)
    {
        var product = TestHelpers.CreateProduct(1, stock: 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => _inventory.ReduceStock(product, quantity));
    }

    [Fact]
    public void RestoreStock_IncreasesQuantity()
    {
        var product = TestHelpers.CreateProduct(1, stock: 1);

        _inventory.RestoreStock(product, 4);

        Assert.Equal(5, product.StockQuantity);
    }
}
