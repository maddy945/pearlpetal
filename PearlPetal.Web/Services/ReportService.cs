using System.Globalization;
using PearlPetal.Web.Constants;
using PearlPetal.Web.Data;
using PearlPetal.Web.Models;
using PearlPetal.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace PearlPetal.Web.Services;

public interface IReportService
{
    Task<DashboardViewModel> GetDashboardAsync();
    Task<SalesReportViewModel> GetSalesReportAsync(ReportPeriod period);
    Task<List<ProductSalesRow>> GetProductSalesAsync(ReportPeriod period);
}

public class ReportService : IReportService
{
    private const int LowStockThreshold = 5;
    private const int TopProductCount = 20;

    private readonly AppDbContext _db;

    public ReportService(AppDbContext db) => _db = db;

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var customerRoleId = await _db.Roles
            .Where(r => r.Name == Roles.Customer)
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var totalCustomers = await _db.UserRoles.CountAsync(ur => ur.RoleId == customerRoleId);

        var activeProducts = await _db.Products.CountAsync(p => p.IsActive);
        var outOfStock = await _db.Products.CountAsync(p => p.IsActive && p.StockQuantity == 0);
        var lowStock = await _db.Products.CountAsync(p =>
            p.IsActive && p.StockQuantity > 0 && p.StockQuantity <= LowStockThreshold);

        var totalOrders = await _db.Orders.CountAsync();
        var pendingOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Pending);

        var grossSales = (await _db.Orders
            .Where(o => o.Status != OrderStatus.Cancelled)
            .SumAsync(o => (decimal?)o.TotalAmount)) ?? 0m;

        var collectedCash = (await _db.Payments
            .Where(p => p.Status == PaymentStatus.Paid)
            .SumAsync(p => (decimal?)p.Amount)) ?? 0m;

        var recentOrders = await _db.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.OrderDateUtc)
            .Take(5)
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

        return new DashboardViewModel
        {
            TotalCustomers = totalCustomers,
            ActiveProducts = activeProducts,
            LowStockProducts = lowStock,
            OutOfStockProducts = outOfStock,
            TotalOrders = totalOrders,
            PendingOrders = pendingOrders,
            GrossSales = grossSales,
            CollectedCash = collectedCash,
            RecentOrders = recentOrders
        };
    }

    public async Task<SalesReportViewModel> GetSalesReportAsync(ReportPeriod period)
    {
        var (start, end) = period.ToUtcRange();

        var ordersInPeriod = _db.Orders
            .AsNoTracking()
            .Where(o => o.OrderDateUtc >= start && o.OrderDateUtc < end);

        var monthlyRaw = await ordersInPeriod
            .Where(o => o.Status != OrderStatus.Cancelled)
            .GroupBy(o => new { o.OrderDateUtc.Year, o.OrderDateUtc.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
                Revenue = g.Sum(o => o.TotalAmount)
            })
            .ToListAsync();

        var monthly = new List<MonthlySalesRow>();
        for (var month = new DateTime(start.Year, start.Month, 1); month < end; month = month.AddMonths(1))
        {
            var match = monthlyRaw.FirstOrDefault(m => m.Year == month.Year && m.Month == month.Month);
            monthly.Add(new MonthlySalesRow(
                month.ToString("MMM yyyy", CultureInfo.InvariantCulture),
                match?.Count ?? 0,
                match?.Revenue ?? 0m));
        }

        var statusRaw = await ordersInPeriod
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count(), Value = g.Sum(o => o.TotalAmount) })
            .ToListAsync();

        var statuses = Enum.GetValues<OrderStatus>()
            .Select(s =>
            {
                var match = statusRaw.FirstOrDefault(x => x.Status == s);
                return new OrderStatusRow(s, match?.Count ?? 0, match?.Value ?? 0m);
            })
            .ToList();

        return new SalesReportViewModel
        {
            Period = period,
            Monthly = monthly,
            Products = await GetProductSalesAsync(period),
            Statuses = statuses
        };
    }

    public async Task<List<ProductSalesRow>> GetProductSalesAsync(ReportPeriod period)
    {
        var (start, end) = period.ToUtcRange();

        return await _db.OrderItems
            .AsNoTracking()
            .Where(oi => oi.Order.OrderDateUtc >= start
                      && oi.Order.OrderDateUtc < end
                      && oi.Order.Status != OrderStatus.Cancelled)
            .GroupBy(oi => oi.ProductId)
            .Select(g => new ProductSalesRow(
                g.Key,
                g.Max(x => x.ProductName),
                g.Sum(x => x.Quantity),
                g.Sum(x => x.UnitPrice * x.Quantity)))
            .OrderByDescending(r => r.Revenue)
            .Take(TopProductCount)
            .ToListAsync();
    }
}
