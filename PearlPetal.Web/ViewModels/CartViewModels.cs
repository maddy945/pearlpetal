using System.ComponentModel.DataAnnotations;
using PearlPetal.Web.Models;

namespace PearlPetal.Web.ViewModels;

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();

    public decimal Subtotal => Items.Sum(i => i.LineTotal);
    public decimal Total => Subtotal;
    public int ItemCount => Items.Sum(i => i.Quantity);
    public bool CanCheckout => Items.Count > 0 && Items.All(i => i.IsPurchasable);
}

public class CartItemViewModel
{
    public int CartItemId { get; set; }
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int StockAvailable { get; set; }
    public bool IsActive { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
    public bool IsPurchasable => IsActive && StockAvailable >= Quantity;

    public string? ProblemMessage => !IsActive
        ? "No longer available"
        : StockAvailable == 0
            ? "Out of stock"
            : StockAvailable < Quantity
                ? $"Only {StockAvailable} left"
                : null;
}

public class AddToCartViewModel
{
    public int ProductId { get; set; }

    [Range(1, 99, ErrorMessage = "Quantity must be between 1 and 99.")]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemViewModel
{
    public int CartItemId { get; set; }

    [Range(1, 99, ErrorMessage = "Quantity must be between 1 and 99.")]
    public int Quantity { get; set; } = 1;
}

public class CheckoutViewModel
{
    public CartViewModel Cart { get; set; } = new();
    public List<AddressViewModel> Addresses { get; set; } = new();
    public int? SelectedAddressId { get; set; }
    public PearlPetal.Web.Models.PaymentMethod PaymentMethod => PearlPetal.Web.Models.PaymentMethod.CashOnDelivery;
}

public class PlaceOrderViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Please choose a delivery address.")]
    public int AddressId { get; set; }
}
