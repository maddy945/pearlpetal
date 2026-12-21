using PearlPetal.Web.Models;

namespace PearlPetal.Web.ViewModels;

public record ReportPeriod(DateOnly From, DateOnly To)
{
    public static ReportPeriod LastThirtyDays(DateOnly today) => new(today.AddDays(-29), today);

    public (DateTime StartUtc, DateTime EndUtcExclusive) ToUtcRange() =>
        (From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
         To.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));
}

public class ReportFilter
{
    public const int MaxDays = 366;

    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }

    public ReportPeriod Resolve(DateOnly today, out string? error)
    {
        var to = To ?? today;
        var from = From ?? to.AddDays(-29);

        if (from > to)
        {
            error = "The start date must be before the end date.";
            return ReportPeriod.LastThirtyDays(today);
        }

        if (to.DayNumber - from.DayNumber > MaxDays)
        {
            error = $"Please choose a period of {MaxDays} days or less.";
            return ReportPeriod.LastThirtyDays(today);
        }

        error = null;
        return new ReportPeriod(from, to);
    }
}

public record StatCard(string Label, string Value, string? Note = null);

public class DashboardViewModel
{
    public int TotalCustomers { get; set; }
    public int ActiveProducts { get; set; }
    public int LowStockProducts { get; set; }
    public int OutOfStockProducts { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public decimal GrossSales { get; set; }
    public decimal CollectedCash { get; set; }
    public List<OrderSummaryViewModel> RecentOrders { get; set; } = new();
}

public class SalesReportViewModel
{
    public ReportPeriod Period { get; set; } = null!;
    public List<MonthlySalesRow> Monthly { get; set; } = new();
    public List<ProductSalesRow> Products { get; set; } = new();
    public List<OrderStatusRow> Statuses { get; set; } = new();

    public int OrderCount => Monthly.Sum(m => m.Orders);
    public decimal Revenue => Monthly.Sum(m => m.Revenue);
}

public record MonthlySalesRow(string Label, int Orders, decimal Revenue);
public record ProductSalesRow(int ProductId, string Name, int UnitsSold, decimal Revenue);
public record OrderStatusRow(OrderStatus Status, int Orders, decimal Value);
