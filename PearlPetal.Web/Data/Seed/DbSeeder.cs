using PearlPetal.Web.Constants;
using PearlPetal.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace PearlPetal.Web.Data.Seed;

public class DbSeeder
{
    private readonly AppDbContext _db;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DbSeeder> _logger;

    public DbSeeder(
        AppDbContext db,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger<DbSeeder> logger)
    {
        _db = db;
        _roleManager = roleManager;
        _userManager = userManager;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        // Applies migrations (creates tables and catalogue seed rows) when they are pending.
        await _db.Database.MigrateAsync();

        await EnsureRoleAsync(Roles.Admin);
        await EnsureRoleAsync(Roles.Customer);

        var adminEmail = _configuration["SeedAccounts:AdminEmail"];
        var adminPassword = _configuration["SeedAccounts:AdminPassword"];
        var customerEmail = _configuration["SeedAccounts:CustomerEmail"];
        var customerPassword = _configuration["SeedAccounts:CustomerPassword"];

        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
        {
            _logger.LogWarning(
                "Admin seed account is not configured. Set SeedAccounts:AdminEmail and SeedAccounts:AdminPassword in user secrets.");
        }
        else
        {
            await EnsureUserAsync(adminEmail, adminPassword, "Pearl", "Admin", Roles.Admin);
        }

        if (string.IsNullOrWhiteSpace(customerEmail) || string.IsNullOrWhiteSpace(customerPassword))
        {
            _logger.LogWarning(
                "Customer seed account is not configured. Set SeedAccounts:CustomerEmail and SeedAccounts:CustomerPassword in user secrets.");
        }
        else
        {
            await EnsureUserAsync(customerEmail, customerPassword, "Sample", "Customer", Roles.Customer);
        }
    }

    private async Task EnsureRoleAsync(string roleName)
    {
        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            await _roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    private async Task EnsureUserAsync(string email, string password, string firstName, string lastName, string role)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = firstName,
                LastName = lastName,
                CreatedAtUtc = DateTime.UtcNow,
                Profile = role == Roles.Customer ? new CustomerProfile() : null
            };

            var createResult = await _userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                _logger.LogError("Could not create seed user {Email}: {Errors}",
                    email, string.Join("; ", createResult.Errors.Select(e => e.Description)));
                return;
            }
        }

        if (!await _userManager.IsInRoleAsync(user, role))
        {
            await _userManager.AddToRoleAsync(user, role);
        }
    }
}