using PearlPetal.Web.Extensions;
using PearlPetal.Web.Services;
using PearlPetal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PearlPetal.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService) => _profileService = profileService;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _profileService.GetProfileAsync(User.GetUserId());
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ProfileViewModel model)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (model.DateOfBirth is { } dob && (dob > today || dob < new DateOnly(1900, 1, 1)))
        {
            ModelState.AddModelError(nameof(model.DateOfBirth), "Please enter a realistic date of birth.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _profileService.UpdateProfileAsync(User.GetUserId(), model);
        if (result.Succeeded)
        {
            TempData["Success"] = "Your profile has been updated.";
            return RedirectToAction(nameof(Index));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        return View(model);
    }

    [HttpGet]
    public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _profileService.ChangePasswordAsync(User.GetUserId(), model);
        if (result.Succeeded)
        {
            TempData["Success"] = "Your password has been changed.";
            return RedirectToAction(nameof(Index));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        return View(model);
    }
}
