using PearlPetal.Web.Constants;
using PearlPetal.Web.Services;
using PearlPetal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Categories")]
public class CategoriesController : Controller
{
    private readonly ICatalogAdminService _catalog;

    public CategoriesController(ICatalogAdminService catalog) => _catalog = catalog;

    [HttpGet("")]
    public async Task<IActionResult> Index() => View(await _catalog.GetCategoriesAsync());

    [HttpGet("Create")]
    public IActionResult Create() => View("Form", new CategoryViewModel());

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = (await _catalog.GetCategoriesAsync()).FirstOrDefault(c => c.Id == id);
        return item is null ? NotFound() : View("Form", item);
    }

    [HttpPost("Save"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(CategoryViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        if (!await _catalog.SaveCategoryAsync(model))
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            return View("Form", model);
        }

        TempData["Success"] = "Category saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Delete/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var (success, message) = await _catalog.DeleteCategoryAsync(id);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Index));
    }
}
