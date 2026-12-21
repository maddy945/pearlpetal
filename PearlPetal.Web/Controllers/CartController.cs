using PearlPetal.Web.Extensions;
using PearlPetal.Web.Services;
using PearlPetal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ICartService _cart;

    public CartController(ICartService cart) => _cart = cart;

    [HttpGet]
    public async Task<IActionResult> Index() => View(await _cart.GetCartAsync(User.GetUserId()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AddToCartViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please choose a quantity between 1 and 99.";
            return RedirectToAction("Details", "Store", new { id = model.ProductId });
        }

        var result = await _cart.AddItemAsync(User.GetUserId(), model);
        if (result.Success)
        {
            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        TempData["Error"] = result.Message;
        return RedirectToAction("Details", "Store", new { id = model.ProductId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(UpdateCartItemViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please choose a quantity between 1 and 99.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _cart.UpdateQuantityAsync(User.GetUserId(), model);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId)
    {
        var result = await _cart.RemoveItemAsync(User.GetUserId(), cartItemId);
        TempData[result.Success ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
