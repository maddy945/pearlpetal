using PearlPetal.Web.Extensions;
using PearlPetal.Web.Services;
using PearlPetal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly ICartService _cart;
    private readonly IAddressService _addresses;
    private readonly IOrderService _orders;

    public CheckoutController(ICartService cart, IAddressService addresses, IOrderService orders)
    {
        _cart = cart;
        _addresses = addresses;
        _orders = orders;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId();
        var cart = await _cart.GetCartAsync(userId);

        if (cart.Items.Count == 0)
        {
            TempData["Error"] = "Your cart is empty.";
            return RedirectToAction("Index", "Cart");
        }

        var addresses = await _addresses.GetAddressesAsync(userId);
        var model = new CheckoutViewModel
        {
            Cart = cart,
            Addresses = addresses,
            SelectedAddressId = addresses.FirstOrDefault(a => a.IsDefault)?.Id ?? addresses.FirstOrDefault()?.Id
        };

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder(PlaceOrderViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please choose a delivery address.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _orders.PlaceOrderAsync(User.GetUserId(), model.AddressId);
        if (result.Success)
        {
            TempData["Success"] = "Thank you! Your order has been placed.";
            return RedirectToAction("Details", "Orders", new { id = result.OrderId });
        }

        TempData["Error"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}
