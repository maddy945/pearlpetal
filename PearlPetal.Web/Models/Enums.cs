namespace PearlPetal.Web.Models;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}

public enum PaymentMethod
{
    CashOnDelivery
}

public enum PaymentStatus
{
    Pending,
    Paid,
    Failed,
    Refunded
}
