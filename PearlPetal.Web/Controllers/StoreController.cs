using PearlPetal.Web.Extensions;
using PearlPetal.Web.Services;
using PearlPetal.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers;

public class StoreController : Controller
{
    private readonly IStoreService _store;
    private readonly IReviewService _reviews;

    public StoreController(IStoreService store, IReviewService reviews)
    {
        _store = store;
        _reviews = reviews;
    }

    [HttpGet]
    public async Task<IActionResult> Index(StoreFilterViewModel filter)
    {
        if (!ModelState.IsValid)
        {
            filter = new StoreFilterViewModel();
        }

        return View(await _store.GetProductsAsync(filter));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var product = await _store.GetProductDetailsAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        product.Eligibility = User.Identity?.IsAuthenticated == true
            ? await _reviews.GetEligibilityAsync(User.GetUserId(), id)
            : new ReviewEligibility(false, false, false);

        return View(product);
    }
}
