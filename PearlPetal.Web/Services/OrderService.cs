using System.Linq.Expressions;
using PearlPetal.Web.Constants;
using PearlPetal.Web.Data;
using PearlPetal.Web.Models;
using PearlPetal.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace PearlPetal.Web.Services;

public record OrderActionResult(bool Success, string Message, int? OrderId = null);

public interface IOrderService
{
    Task<OrderActionResult> PlaceOrderAsync(string userId, int addressId);
    Task<List<OrderSummaryViewModel>> GetCustomerOrdersAsync(string userId);
    Task<OrderDetailsViewModel?> GetCustomerOrderAsync(string userId, int orderId);
    Task<OrderActionResult> CancelByCustomerAsync(string userId, int orderId);
    Task<List<OrderSummaryViewModel>> GetAllOrdersAsync(OrderStatus? status);
    Task<OrderDetailsViewModel?> GetOrderForAdminAsync(int orderId);
    Task<OrderActionResult> UpdateStatusAsync(int orderId, OrderStatus newStatus);
}

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    private readonly IInventoryService _inventory;
    private readonly ILogger<OrderService> _logger;

    public OrderService(AppDbContext db, IInventoryService inventory, ILogger<OrderService> logger)
    {
        _db = db;
        _inventory = inventory;
        _logger = logger;
    }

    // ---------- Placing an order ----------

    public async Task<OrderActionResult> PlaceOrderAsync(string userId, int addressId)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var address = await _db.Addresses
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == addressId && a.ApplicationUserId == userId);

            if (address is null)
            {
                return Failure("Please choose a valid delivery address.");
            }

            var cartItems = await _db.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.Cart.ApplicationUserId == userId)
                .ToListAsync();

            if (cartItems.Count == 0)
            {
                return Failure("Your cart is empty.");
            }

            foreach (var item in cartItems)
            {
                if (!item.Product.IsActive)
                {
                    return Failure($"{item.Product.Name} is no longer available. Please remove it from your cart.");
                }

                if (item.Product.StockQuantity < item.Quantity)
                {
                    return Failure($"Only {item.Product.StockQuantity} of {item.Product.Name} left. Please update your cart.");
                }
            }

            var order = new Order
            {
                OrderNumber = GenerateOrderNumber(),
                ApplicationUserId = userId,
                OrderDateUtc = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                ShippingAddress = new OrderShippingAddress
                {
                    FullName = address.FullName,
                    Line1 = address.Line1,
                    Line2 = address.Line2,
                    City = address.City,
                    PostalCode = address.PostalCode,
                    Country = address.Country
                }
            };

            foreach (var item in cartItems)
            {
                _inventory.ReduceStock(item.Product, item.Quantity);

                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product.Name,
                    UnitPrice = item.Product.Price,
                    Quantity = item.Quantity
                });
            }

            order.SubtotalAmount = order.Items.Sum(i => i.LineTotal);
            order.TotalAmount = order.SubtotalAmount;

            order.Payment = new Payment
            {
                Method = PaymentMethod.CashOnDelivery,
                Status = PaymentStatus.Pending,
                Amount = order.TotalAmount
            };

            _db.Orders.Add(order);
            _db.CartItems.RemoveRange(cartItems);

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Order {OrderNumber} placed by user {UserId}", order.OrderNumber, userId);
            return new OrderActionResult(true, "Your order has been placed.", order.Id);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Failure("Stock changed while you were checking out. Please review your cart and try again.");
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Order could not be saved for user {UserId}", userId);
            return Failure("We could not place your order. Please try again.");
        }
    }

    // ---------- Customer ----------

    public async Task<List<OrderSummaryViewModel>> GetCustomerOrdersAsync(string userId)
    {
        return await _db.Orders
            .AsNoTracking()
            .Where(o => o.ApplicationUserId == userId)
            .OrderByDescending(o => o.OrderDateUtc)
            .Select(o => new OrderSummaryViewModel
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                OrderDateUtc = o.OrderDateUtc,
                Status = o.Status,
                Total = o.TotalAmount,
                CustomerEmail = o.ApplicationUser.Email ?? string.Empty
            })
            .ToListAsync();
    }

    public async Task<OrderDetailsViewModel?> GetCustomerOrderAsync(string userId, int orderId)
    {
        var order = await LoadOrderAsync(o => o.Id == orderId && o.ApplicationUserId == userId);
        return order is null ? null : ToDetails(order, forAdmin: false);
    }

    public async Task<OrderActionResult> CancelByCustomerAsync(string userId, int orderId)
    {
        var order = await LoadOrderAsync(o => o.Id == orderId && o.ApplicationUserId == userId);
        if (order is null)
        {
            return Failure("That order could not be found.");
        }

        if (order.Status != OrderStatus.Pending)
        {
            return Failure("This order can no longer be cancelled online. Please contact the store.");
        }

        return await ApplyStatusChangeAsync(order, OrderStatus.Cancelled);
    }

    // ---------- Admin ----------

    public async Task<List<OrderSummaryViewModel>> GetAllOrdersAsync(OrderStatus? status)
    {
        var query = _db.Orders.AsNoTracking().AsQueryable();

        if (status is { } filterStatus)
        {
            query = query.Where(o => o.Status == filterStatus);
        }

        return await query
            .OrderByDescending(o => o.OrderDateUtc)
            .Select(o => new OrderSummaryViewModel
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                OrderDateUtc = o.OrderDateUtc,
                Status = o.Status,
                Total = o.TotalAmount,
                CustomerEmail = o.ApplicationUser.Email ?? string.Empty
            })
            .ToListAsync();
    }

    public async Task<OrderDetailsViewModel?> GetOrderForAdminAsync(int orderId)
    {
        var order = await LoadOrderAsync(o => o.Id == orderId);
        return order is null ? null : ToDetails(order, forAdmin: true);
    }

    public async Task<OrderActionResult> UpdateStatusAsync(int orderId, OrderStatus newStatus)
    {
        var order = await LoadOrderAsync(o => o.Id == orderId);
        if (order is null)
        {
            return Failure("That order could not be found.");
        }

        return await ApplyStatusChangeAsync(order, newStatus);
    }

    // ---------- Shared status logic ----------

    private async Task<OrderActionResult> ApplyStatusChangeAsync(Order order, OrderStatus newStatus)
    {
        if (!OrderStatusRules.CanTransition(order.Status, newStatus))
        {
            return Failure($"An order cannot move from {order.Status} to {newStatus}.");
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            if (newStatus == OrderStatus.Cancelled)
            {
                foreach (var item in order.Items)
                {
                    _inventory.RestoreStock(item.Product, item.Quantity);
                }

                if (order.Payment is { Status: PaymentStatus.Pending } cancelledPayment)
                {
                    cancelledPayment.Status = PaymentStatus.Failed;
                }
            }

            if (newStatus == OrderStatus.Delivered && order.Payment is { Method: PaymentMethod.CashOnDelivery } codPayment)
            {
                codPayment.Status = PaymentStatus.Paid;
                codPayment.PaidAtUtc = DateTime.UtcNow;
            }

            order.Status = newStatus;
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return new OrderActionResult(true, $"Order {order.OrderNumber} is now {newStatus}.", order.Id);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Failure("The order or its stock changed while saving. Please reload and try again.");
        }
    }

    // ---------- Helpers ----------

    private Task<Order?> LoadOrderAsync(Expression<Func<Order, bool>> filter) =>
        _db.Orders
            .Include(o => o.ApplicationUser)
            .Include(o => o.Payment)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(filter);

    private static OrderDetailsViewModel ToDetails(Order o, bool forAdmin) => new()
    {
        Id = o.Id,
        OrderNumber = o.OrderNumber,
        OrderDateUtc = o.OrderDateUtc,
        Status = o.Status,
        Subtotal = o.SubtotalAmount,
        Total = o.TotalAmount,
        CustomerEmail = o.ApplicationUser.Email ?? string.Empty,
        ShippingAddress = new ShippingAddressViewModel
        {
            FullName = o.ShippingAddress.FullName,
            Line1 = o.ShippingAddress.Line1,
            Line2 = o.ShippingAddress.Line2,
            City = o.ShippingAddress.City,
            PostalCode = o.ShippingAddress.PostalCode,
            Country = o.ShippingAddress.Country
        },
        Items = o.Items.Select(i => new OrderItemViewModel
        {
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            UnitPrice = i.UnitPrice,
            Quantity = i.Quantity
        }).ToList(),
        PaymentMethod = o.Payment?.Method ?? PaymentMethod.CashOnDelivery,
        PaymentStatus = o.Payment?.Status ?? PaymentStatus.Pending,
        CanCustomerCancel = o.Status == OrderStatus.Pending,
        NextStatuses = forAdmin ? OrderStatusRules.NextStatuses(o.Status) : Array.Empty<OrderStatus>()
    };

    private static string GenerateOrderNumber() =>
        $"MS-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

    private static OrderActionResult Failure(string message) => new(false, message);
}
