using System.ComponentModel.DataAnnotations;
using PearlPetal.Web.ViewModels;
using Xunit;

namespace PearlPetal.Tests;

public class ValidationTests
{
    private static bool IsValid(object model)
    {
        var results = new List<ValidationResult>();
        return Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(50)]
    [InlineData(99)]
    public void AddToCart_QuantityInRange_IsValid(int quantity)
    {
        Assert.True(IsValid(new AddToCartViewModel { ProductId = 1, Quantity = quantity }));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(100)]
    public void AddToCart_QuantityOutOfRange_IsInvalid(int quantity)
    {
        Assert.False(IsValid(new AddToCartViewModel { ProductId = 1, Quantity = quantity }));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void UpdateCartItem_QuantityOutOfRange_IsInvalid(int quantity)
    {
        Assert.False(IsValid(new UpdateCartItemViewModel { CartItemId = 1, Quantity = quantity }));
    }
}
