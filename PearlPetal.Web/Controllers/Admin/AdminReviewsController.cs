using PearlPetal.Web.Constants;
using PearlPetal.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Reviews")]
public class AdminReviewsController : Controller
{
    private readonly IReviewService _reviews;

    public AdminReviewsController(IReviewService reviews) => _reviews = reviews;

    [HttpGet("")]
    public async Task<IActionResult> Index() => View(await _reviews.GetPendingAsync());

    [HttpPost("Approve/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var result = await _reviews.ApproveAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _reviews.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
