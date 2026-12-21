using PearlPetal.Web.Models;
using PearlPetal.Web.Services;
using PearlPetal.Web.ViewModels;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace PearlPetal.Tests;

public class CartServiceTests
{
    private const string UserId = "user-1";

    [Fact]
    public async Task AddItem_ValidProduct_AddsLineToCart()
    {
        using var db = TestHelpers.CreateDb();
        db.Products.Add(TestHelpers.CreateProduct(1, stock: 10));
        await db.SaveChangesAsync();
        var cart = new CartService(db, NullLogger<CartService>.Instance);

        var result = await cart.AddItemAsync(UserId, new AddToCartViewModel { ProductId = 1, Quantity = 2 });

        Assert.True(result.Success);
        Assert.Equal(2, db.CartItems.Single().Quantity);
    }

    [Fact]
    public async Task AddItem_SameProductTwice_AddsToExistingLine()
    {
        using var db = TestHelpers.CreateDb();
        db.Products.Add(TestHelpers.CreateProduct(1, stock: 10));
        await db.SaveChangesAsync();
        var cart = new CartService(db, NullLogger<CartService>.Instance);

        await cart.AddItemAsync(UserId, new AddToCartViewModel { ProductId = 1, Quantity = 2 });
        await cart.AddItemAsync(UserId, new AddToCartViewModel { ProductId = 1, Quantity = 3 });

        var line = Assert.Single(db.CartItems);
        Assert.Equal(5, line.Quantity);
    }

    [Fact]
    public async Task AddItem_OutOfStockProduct_Fails()
    {
        using var db = TestHelpers.CreateDb();
        db.Products.Add(TestHelpers.CreateProduct(1, stock: 0));
        await db.SaveChangesAsync();
        var cart = new CartService(db, NullLogger<CartService>.Instance);

        var result = await cart.AddItemAsync(UserId, new AddToCartViewModel { ProductId = 1, Quantity = 1 });

        Assert.False(result.Success);
        Assert.Empty(db.CartItems);
    }

    [Fact]
    public async Task AddItem_MoreThanStock_Fails()
    {
        using var db = TestHelpers.CreateDb();
        db.Products.Add(TestHelpers.CreateProduct(1, stock: 3));
        await db.SaveChangesAsync();
        var cart = new CartService(db, NullLogger<CartService>.Instance);

        var result = await cart.AddItemAsync(UserId, new AddToCartViewModel { ProductId = 1, Quantity = 4 });

        Assert.False(result.Success);
        Assert.Empty(db.CartItems);
    }

    [Fact]
    public async Task AddItem_InactiveProduct_Fails()
    {
        using var db = TestHelpers.CreateDb();
        db.Products.Add(TestHelpers.CreateProduct(1, stock: 10, isActive: false));
        await db.SaveChangesAsync();
        var cart = new CartService(db, NullLogger<CartService>.Instance);

        var result = await cart.AddItemAsync(UserId, new AddToCartViewModel { ProductId = 1, Quantity = 1 });

        Assert.False(result.Success);
    }

    [Fact]
    public async Task AddItem_ExceedsMaxPerLine_Fails()
    {
        using var db = TestHelpers.CreateDb();
        db.Products.Add(TestHelpers.CreateProduct(1, stock: 500));
        await db.SaveChangesAsync();
        var cart = new CartService(db, NullLogger<CartService>.Instance);

        await cart.AddItemAsync(UserId, new AddToCartViewModel { ProductId = 1, Quantity = 99 });
        var result = await cart.AddItemAsync(UserId, new AddToCartViewModel { ProductId = 1, Quantity = 1 });

        Assert.False(result.Success);
        Assert.Equal(99, db.CartItems.Single().Quantity);
    }

    [Fact]
    public async Task UpdateQuantity_MoreThanStock_Fails()
    {
        using var db = TestHelpers.CreateDb();
        db.Products.Add(TestHelpers.CreateProduct(1, stock: 5));
        await db.SaveChangesAsync();
        var cart = new CartService(db, NullLogger<CartService>.Instance);
        await cart.AddItemAsync(UserId, new AddToCartViewModel { ProductId = 1, Quantity = 2 });
        var itemId = db.CartItems.Single().Id;

        var result = await cart.UpdateQuantityAsync(UserId, new UpdateCartItemViewModel { CartItemId = itemId, Quantity = 9 });

        Assert.False(result.Success);
        Assert.Equal(2, db.CartItems.Single().Quantity);
    }

    [Fact]
    public async Task UpdateQuantity_OtherUsersItem_Fails()
    {
        using var db = TestHelpers.CreateDb();
        db.Products.Add(TestHelpers.CreateProduct(1, stock: 5));
        await db.SaveChangesAsync();
        var cart = new CartService(db, NullLogger<CartService>.Instance);
        await cart.AddItemAsync(UserId, new AddToCartViewModel { ProductId = 1, Quantity = 1 });
        var itemId = db.CartItems.Single().Id;

        var result = await cart.UpdateQuantityAsync("someone-else", new UpdateCartItemViewModel { CartItemId = itemId, Quantity = 2 });

        Assert.False(result.Success);
    }
}
