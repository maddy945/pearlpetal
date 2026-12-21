using PearlPetal.Web.Constants;
using PearlPetal.Web.Services;
using PearlPetal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Reports")]
public class ReportsController : Controller
{
    private readonly IReportService _reports;

    public ReportsController(IReportService reports) => _reports = reports;

    [HttpGet("Sales")]
    public async Task<IActionResult> Sales([FromQuery] ReportFilter filter)
    {
        var period = filter.Resolve(Today, out var error);
        if (error is not null)
        {
            TempData["Error"] = error;
        }

        return View(await _reports.GetSalesReportAsync(period));
    }

    [HttpGet("ProductSales.csv")]
    public async Task<IActionResult> ExportProductSales([FromQuery] ReportFilter filter)
    {
        var period = filter.Resolve(Today, out var error);
        if (error is not null)
        {
            TempData["Error"] = error;
            return RedirectToAction(nameof(Sales));
        }

        var rows = await _reports.GetProductSalesAsync(period);
        var fileName = $"product-sales-{period.From:yyyyMMdd}-{period.To:yyyyMMdd}.csv";
        return File(CsvWriter.ProductSalesToBytes(rows), "text/csv", fileName);
    }

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);
}
