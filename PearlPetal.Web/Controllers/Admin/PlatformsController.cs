using PearlPetal.Web.Constants;
using PearlPetal.Web.Services;
using PearlPetal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Platforms")]
public class PlatformsController : Controller
{
    private readonly ICatalogAdminService _catalog;

    public PlatformsController(ICatalogAdminService catalog) => _catalog = catalog;

    [HttpGet("")]
    public async Task<IActionResult> Index() => View(await _catalog.GetPlatformsAsync());

    [HttpGet("Create")]
    public IActionResult Create() => View("Form", new PlatformViewModel());

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = (await _catalog.GetPlatformsAsync()).FirstOrDefault(p => p.Id == id);
        return item is null ? NotFound() : View("Form", item);
    }

    [HttpPost("Save"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(PlatformViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        if (!await _catalog.SavePlatformAsync(model))
        {
            ModelState.AddModelError(nameof(model.Name), "A platform with this name already exists.");
            return View("Form", model);
        }

        TempData["Success"] = "Platform saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var (success, message) = await _catalog.DeletePlatformAsync(id);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Index));
    }
}
