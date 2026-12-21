using PearlPetal.Web.Constants;
using PearlPetal.Web.Services;
using PearlPetal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers.Admin;

[Authorize(Roles = Roles.Admin)]
[Route("Admin/Products")]
public class ProductsController : Controller
{
    private readonly ICatalogAdminService _catalog;

    public ProductsController(ICatalogAdminService catalog) => _catalog = catalog;

    [HttpGet("")]
    public async Task<IActionResult> Index(string? search)
    {
        ViewData["Search"] = search;
        return View(await _catalog.GetProductsAsync(search));
    }

    [HttpGet("Create")]
    public async Task<IActionResult> Create() => View("Form", await _catalog.GetEmptyProductFormAsync());

    [HttpGet("Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var form = await _catalog.GetProductForEditAsync(id);
        return form is null ? NotFound() : View("Form", form);
    }

    [HttpPost("Save"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(ProductFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillDropdowns(model);
            return View("Form", model);
        }

        var (result, error) = await _catalog.SaveProductAsync(model);

        switch (result)
        {
            case SaveProductResult.Success:
                TempData["Success"] = "Product saved.";
                return RedirectToAction(nameof(Index));

            case SaveProductResult.NotFound:
                return NotFound();

            case SaveProductResult.ConcurrencyConflict:
            case SaveProductResult.InvalidImage:
                ModelState.AddModelError(string.Empty, error ?? "Something went wrong.");
                await FillDropdowns(model);
                return View("Form", model);

            default:
                return StatusCode(500);
        }
    }

    [HttpPost("Delete/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var (success, message) = await _catalog.DeleteOrDeactivateProductAsync(id);
        TempData[success ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(Index));
    }

    private async Task FillDropdowns(ProductFormViewModel model)
    {
        var fresh = await _catalog.GetEmptyProductFormAsync();
        model.Categories = fresh.Categories;
        model.Platforms = fresh.Platforms;
    }
}
