using PearlPetal.Web.Extensions;
using PearlPetal.Web.Services;
using PearlPetal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers;

[Authorize]
public class AddressesController : Controller
{
    private readonly IAddressService _addressService;

    public AddressesController(IAddressService addressService) => _addressService = addressService;

    [HttpGet]
    public async Task<IActionResult> Index() =>
        View(await _addressService.GetAddressesAsync(User.GetUserId()));

    [HttpGet]
    public IActionResult Create() => View("Form", new AddressViewModel());

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var address = await _addressService.GetAddressAsync(User.GetUserId(), id);
        return address is null ? NotFound() : View("Form", address);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(AddressViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        if (!await _addressService.SaveAsync(User.GetUserId(), model))
        {
            return NotFound();
        }

        TempData["Success"] = "Address saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await _addressService.DeleteAsync(User.GetUserId(), id))
        {
            return NotFound();
        }

        TempData["Success"] = "Address deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDefault(int id)
    {
        if (!await _addressService.SetDefaultAsync(User.GetUserId(), id))
        {
            return NotFound();
        }

        TempData["Success"] = "Default address updated.";
        return RedirectToAction(nameof(Index));
    }
}
