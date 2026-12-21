using PearlPetal.Web.Extensions;
using PearlPetal.Web.Services;
using PearlPetal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers;

[Authorize]
public class ReviewsController : Controller
{
    private readonly IReviewService _reviews;

    public ReviewsController(IReviewService reviews) => _reviews = reviews;

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SubmitReviewViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = ModelState.Values
                .SelectMany(v => v.Errors)
                .FirstOrDefault()?.ErrorMessage ?? "Please check your review and try again.";
            return RedirectToAction("Details", "Store", new { id = model.ProductId });
        }

        var result = await _reviews.SubmitAsync(User.GetUserId(), model);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction("Details", "Store", new { id = model.ProductId });
    }
}
