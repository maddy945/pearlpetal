using System.ComponentModel.DataAnnotations;

namespace PearlPetal.Web.Models;

public class Order
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string OrderNumber { get; set; } = string.Empty;

    public string ApplicationUserId { get; set; } = string.Empty;
    public ApplicationUser ApplicationUser { get; set; } = null!;

    public DateTime OrderDateUtc { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public decimal SubtotalAmount { get; set; }
    public decimal TotalAmount { get; set; }

    public OrderShippingAddress ShippingAddress { get; set; } = new();

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public Payment? Payment { get; set; }
}
