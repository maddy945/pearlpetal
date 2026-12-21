using PearlPetal.Web.Models;

namespace PearlPetal.Web.Services;

public interface IInventoryService
{
    void ReduceStock(Product product, int quantity);
    void RestoreStock(Product product, int quantity);
}

public class InventoryService : IInventoryService
{
    public void ReduceStock(Product product, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(quantity, 0);

        if (product.StockQuantity < quantity)
        {
            throw new InvalidOperationException($"Not enough stock for {product.Name}.");
        }

        product.StockQuantity -= quantity;
    }

    public void RestoreStock(Product product, int quantity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(quantity, 0);
        product.StockQuantity += quantity;
    }
}
