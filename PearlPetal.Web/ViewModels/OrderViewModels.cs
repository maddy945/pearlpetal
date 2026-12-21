using PearlPetal.Web.Models;

namespace PearlPetal.Web.ViewModels;

public class OrderSummaryViewModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDateUtc { get; set; }
    public OrderStatus Status { get; set; }
    public decimal Total { get; set; }
    public string CustomerEmail { get; set; } = string.Empty;
}

public class OrderDetailsViewModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDateUtc { get; set; }
    public OrderStatus Status { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Total { get; set; }
    public string CustomerEmail { get; set; } = string.Empty;

    public ShippingAddressViewModel ShippingAddress { get; set; } = new();
    public List<OrderItemViewModel> Items { get; set; } = new();

    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; }

    public bool CanCustomerCancel { get; set; }
    public IReadOnlyList<OrderStatus> NextStatuses { get; set; } = Array.Empty<OrderStatus>();
}

public class OrderItemViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public class ShippingAddressViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Line1 { get; set; } = string.Empty;
    public string? Line2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}
