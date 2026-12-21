using PearlPetal.Web.Data;
using PearlPetal.Web.Models;
using PearlPetal.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace PearlPetal.Web.Services;

public enum SaveProductResult
{
    Success,
    NotFound,
    ConcurrencyConflict,
    InvalidImage
}

public interface ICatalogAdminService
{
    Task<List<ProductListItemViewModel>> GetProductsAsync(string? search = null);
    Task<ProductFormViewModel?> GetProductForEditAsync(int id);
    Task<ProductFormViewModel> GetEmptyProductFormAsync();
    Task<(SaveProductResult Result, string? Error)> SaveProductAsync(ProductFormViewModel model);
    Task<(bool Success, string Message)> DeleteOrDeactivateProductAsync(int id);

    Task<List<CategoryViewModel>> GetCategoriesAsync();
    Task<bool> SaveCategoryAsync(CategoryViewModel model);
    Task<(bool Success, string Message)> DeleteCategoryAsync(int id);

    Task<List<PlatformViewModel>> GetPlatformsAsync();
    Task<bool> SavePlatformAsync(PlatformViewModel model);
    Task<(bool Success, string Message)> DeletePlatformAsync(int id);
}

public class CatalogAdminService : ICatalogAdminService
{
    private const string PlaceholderImage = "/images/products/placeholder.png";

    private readonly AppDbContext _db;
    private readonly IImageStorageService _images;
    private readonly ILogger<CatalogAdminService> _logger;

    public CatalogAdminService(AppDbContext db, IImageStorageService images, ILogger<CatalogAdminService> logger)
    {
        _db = db;
        _images = images;
        _logger = logger;
    }

    // ---------- Products ----------

    public async Task<List<ProductListItemViewModel>> GetProductsAsync(string? search = null)
    {
        var query = _db.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Platform)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term));
        }

        return await query
            .OrderBy(p => p.Name)
            .Select(p => new ProductListItemViewModel
            {
                Id = p.Id,
                Name = p.Name,
                CategoryName = p.Category.Name,
                PlatformName = p.Platform != null ? p.Platform.Name : null,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                IsActive = p.IsActive,
                ImageUrl = p.ImageUrl,
                HasOrders = p.OrderItems.Any()
            })
            .ToListAsync();
    }

    public async Task<ProductFormViewModel?> GetProductForEditAsync(int id)
    {
        var product = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return null;
        }

        var form = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            IsActive = product.IsActive,
            CategoryId = product.CategoryId,
            PlatformId = product.PlatformId,
            CurrentImageUrl = product.ImageUrl,
            RowVersionBase64 = product.RowVersion is null ? null : Convert.ToBase64String(product.RowVersion)
        };

        await FillDropdownsAsync(form);
        return form;
    }

    public async Task<ProductFormViewModel> GetEmptyProductFormAsync()
    {
        var form = new ProductFormViewModel();
        await FillDropdownsAsync(form);
        return form;
    }

    public async Task<(SaveProductResult Result, string? Error)> SaveProductAsync(ProductFormViewModel model)
    {
        Product product;
        var isNew = model.Id == 0;

        if (isNew)
        {
            product = new Product { CreatedAtUtc = DateTime.UtcNow };
            _db.Products.Add(product);
        }
        else
        {
            product = await _db.Products.FirstOrDefaultAsync(p => p.Id == model.Id);
            if (product is null)
            {
                return (SaveProductResult.NotFound, "That product no longer exists.");
            }

            // Tell EF Core which version the admin saw. A different version in the database fails the save.
            if (!string.IsNullOrEmpty(model.RowVersionBase64))
            {
                _db.Entry(product).Property(p => p.RowVersion).OriginalValue =
                    Convert.FromBase64String(model.RowVersionBase64);
            }
        }

        product.Name = model.Name.Trim();
        product.Description = model.Description.Trim();
        product.Price = model.Price;
        product.StockQuantity = model.StockQuantity;
        product.IsActive = model.IsActive;
        product.CategoryId = model.CategoryId;
        product.PlatformId = model.PlatformId;

        string? newImageUrl = null;
        if (model.ImageFile is { Length: > 0 })
        {
            try
            {
                newImageUrl = await _images.SaveProductImageAsync(model.ImageFile);
                product.ImageUrl = newImageUrl;
            }
            catch (InvalidOperationException ex)
            {
                return (SaveProductResult.InvalidImage, ex.Message);
            }
        }
        else if (isNew)
        {
            product.ImageUrl = PlaceholderImage;
        }

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (newImageUrl is not null)
            {
                await _images.DeleteProductImageAsync(newImageUrl);
            }
            return (SaveProductResult.ConcurrencyConflict,
                "Someone else changed this product while you were editing. Reload the page and try again.");
        }

        if (newImageUrl is not null && !isNew && model.CurrentImageUrl is not null)
        {
            await _images.DeleteProductImageAsync(model.CurrentImageUrl);
        }

        _logger.LogInformation("Saved product {ProductId} ({Name})", product.Id, product.Name);
        return (SaveProductResult.Success, null);
    }

    public async Task<(bool Success, string Message)> DeleteOrDeactivateProductAsync(int id)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return (false, "Product not found.");
        }

        var hasOrders = await _db.OrderItems.AnyAsync(oi => oi.ProductId == id);
        if (hasOrders)
        {
            product.IsActive = false;
            await _db.SaveChangesAsync();
            return (true, "This product has been in orders, so it was deactivated instead of deleted.");
        }

        await _images.DeleteProductImageAsync(product.ImageUrl);
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return (true, "Product deleted.");
    }

    // ---------- Categories ----------

    public async Task<List<CategoryViewModel>> GetCategoriesAsync()
    {
        return await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryViewModel
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ProductCount = c.Products.Count
            })
            .ToListAsync();
    }

    public async Task<bool> SaveCategoryAsync(CategoryViewModel model)
    {
        var name = model.Name.Trim();
        if (await _db.Categories.AnyAsync(c => c.Name == name && c.Id != model.Id))
        {
            return false;
        }

        if (model.Id == 0)
        {
            _db.Categories.Add(new Category { Name = name, Description = model.Description?.Trim() });
        }
        else
        {
            var category = await _db.Categories.FindAsync(model.Id);
            if (category is null)
            {
                return false;
            }
            category.Name = name;
            category.Description = model.Description?.Trim();
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string Message)> DeleteCategoryAsync(int id)
    {
        var category = await _db.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
        {
            return (false, "Category not found.");
        }

        if (category.Products.Any())
        {
            return (false, "This category still has products. Move or delete them first.");
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        return (true, "Category deleted.");
    }

    // ---------- Platforms ----------

    public async Task<List<PlatformViewModel>> GetPlatformsAsync()
    {
        return await _db.Platforms
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new PlatformViewModel
            {
                Id = p.Id,
                Name = p.Name,
                ProductCount = p.Products.Count
            })
            .ToListAsync();
    }

    public async Task<bool> SavePlatformAsync(PlatformViewModel model)
    {
        var name = model.Name.Trim();
        if (await _db.Platforms.AnyAsync(p => p.Name == name && p.Id != model.Id))
        {
            return false;
        }

        if (model.Id == 0)
        {
            _db.Platforms.Add(new Platform { Name = name });
        }
        else
        {
            var platform = await _db.Platforms.FindAsync(model.Id);
            if (platform is null)
            {
                return false;
            }
            platform.Name = name;
        }

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<(bool Success, string Message)> DeletePlatformAsync(int id)
    {
        var platform = await _db.Platforms.Include(p => p.Products).FirstOrDefaultAsync(p => p.Id == id);
        if (platform is null)
        {
            return (false, "Platform not found.");
        }

        if (platform.Products.Any())
        {
            return (false, "This platform is used by products. Change those products first.");
        }

        _db.Platforms.Remove(platform);
        await _db.SaveChangesAsync();
        return (true, "Platform deleted.");
    }

    private async Task FillDropdownsAsync(ProductFormViewModel form)
    {
        form.Categories = await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();

        form.Platforms = await _db.Platforms
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new SelectListItem(p.Name, p.Id.ToString()))
            .ToListAsync();
    }
}
