using PearlPetal.Web.Data;
using PearlPetal.Web.Models;
using PearlPetal.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace PearlPetal.Web.Services;

public record CartResult(bool Success, string Message);

public interface ICartService
{
    Task<CartViewModel> GetCartAsync(string userId);
    Task<int> GetItemCountAsync(string userId);
    Task<CartResult> AddItemAsync(string userId, AddToCartViewModel model);
    Task<CartResult> UpdateQuantityAsync(string userId, UpdateCartItemViewModel model);
    Task<CartResult> RemoveItemAsync(string userId, int cartItemId);
    Task ClearAsync(string userId);
}

public class CartService : ICartService
{
    private const int MaxQuantityPerLine = 99;

    private readonly AppDbContext _db;
    private readonly ILogger<CartService> _logger;

    public CartService(AppDbContext db, ILogger<CartService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<CartViewModel> GetCartAsync(string userId)
    {
        var items = await _db.CartItems
            .AsNoTracking()
            .Where(ci => ci.Cart.ApplicationUserId == userId)
            .OrderBy(ci => ci.Product.Name)
            .Select(ci => new CartItemViewModel
            {
                CartItemId = ci.Id,
                ProductId = ci.ProductId,
                Name = ci.Product.Name,
                ImageUrl = ci.Product.ImageUrl,
                UnitPrice = ci.Product.Price,
                Quantity = ci.Quantity,
                StockAvailable = ci.Product.StockQuantity,
                IsActive = ci.Product.IsActive
            })
            .ToListAsync();

        return new CartViewModel { Items = items };
    }

    public async Task<int> GetItemCountAsync(string userId)
    {
        return (await _db.CartItems
            .Where(ci => ci.Cart.ApplicationUserId == userId)
            .SumAsync(ci => (int?)ci.Quantity)) ?? 0;
    }

    public async Task<CartResult> AddItemAsync(string userId, AddToCartViewModel model)
    {
        var product = await _db.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == model.ProductId && p.IsActive);

        if (product is null)
        {
            return new CartResult(false, "Sorry, this product is not available.");
        }

        if (product.StockQuantity == 0)
        {
            return new CartResult(false, "Sorry, this product is out of stock.");
        }

        var cart = await GetOrCreateCartAsync(userId);

        var line = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.CartId == cart.Id && ci.ProductId == model.ProductId);

        var currentQuantity = line?.Quantity ?? 0;
        var newQuantity = currentQuantity + model.Quantity;

        if (newQuantity > MaxQuantityPerLine)
        {
            return new CartResult(false, $"You can order at most {MaxQuantityPerLine} of one item.");
        }

        if (newQuantity > product.StockQuantity)
        {
            return new CartResult(false,
                $"Only {product.StockQuantity} in stock. You already have {currentQuantity} in your cart.");
        }

        if (line is null)
        {
            _db.CartItems.Add(new CartItem { CartId = cart.Id, ProductId = model.ProductId, Quantity = newQuantity });
        }
        else
        {
            line.Quantity = newQuantity;
        }

        cart.UpdatedAtUtc = DateTime.UtcNow;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Concurrent cart update for user {UserId}", userId);
            return new CartResult(false, "Something changed while adding this item. Please try again.");
        }

        return new CartResult(true, $"{product.Name} added to your cart.");
    }

    public async Task<CartResult> UpdateQuantityAsync(string userId, UpdateCartItemViewModel model)
    {
        var item = await _db.CartItems
            .Include(ci => ci.Product)
            .Include(ci => ci.Cart)
            .FirstOrDefaultAsync(ci => ci.Id == model.CartItemId && ci.Cart.ApplicationUserId == userId);

        if (item is null)
        {
            return new CartResult(false, "That cart item could not be found.");
        }

        if (!item.Product.IsActive)
        {
            return new CartResult(false, "This product is no longer available. Please remove it.");
        }

        if (model.Quantity > item.Product.StockQuantity)
        {
            return new CartResult(false, $"Only {item.Product.StockQuantity} in stock.");
        }

        item.Quantity = model.Quantity;
        item.Cart.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new CartResult(true, "Cart updated.");
    }

    public async Task<CartResult> RemoveItemAsync(string userId, int cartItemId)
    {
        var item = await _db.CartItems
            .Include(ci => ci.Cart)
            .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.Cart.ApplicationUserId == userId);

        if (item is null)
        {
            return new CartResult(false, "That cart item could not be found.");
        }

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return new CartResult(true, "Item removed from your cart.");
    }

    public async Task ClearAsync(string userId)
    {
        await _db.CartItems
            .Where(ci => ci.Cart.ApplicationUserId == userId)
            .ExecuteDeleteAsync();
    }

    private async Task<Cart> GetOrCreateCartAsync(string userId)
    {
        var cart = await _db.Carts.FirstOrDefaultAsync(c => c.ApplicationUserId == userId);
        if (cart is not null)
        {
            return cart;
        }

        cart = new Cart { ApplicationUserId = userId, UpdatedAtUtc = DateTime.UtcNow };
        _db.Carts.Add(cart);
        await _db.SaveChangesAsync();
        return cart;
    }
}
