using PearlPetal.Web.Constants;
using PearlPetal.Web.Models;
using PearlPetal.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Orders")]
public class AdminOrdersController : Controller
{
    private readonly IOrderService _orders;

    public AdminOrdersController(IOrderService orders) => _orders = orders;

    [HttpGet("")]
    public async Task<IActionResult> Index(OrderStatus? status)
    {
        ViewData["Status"] = status;
        return View(await _orders.GetAllOrdersAsync(status));
    }

    [HttpGet("Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _orders.GetOrderForAdminAsync(id);
        return order is null ? NotFound() : View(order);
    }

    [HttpPost("UpdateStatus"), ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int orderId, OrderStatus newStatus)
    {
        var result = await _orders.UpdateStatusAsync(orderId, newStatus);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Details), new { id = orderId });
    }
}
