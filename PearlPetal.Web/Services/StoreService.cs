using PearlPetal.Web.Data;
using PearlPetal.Web.Models;
using PearlPetal.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace PearlPetal.Web.Services;

public interface IStoreService
{
    Task<StoreProductListViewModel> GetProductsAsync(StoreFilterViewModel filter);
    Task<ProductDetailsViewModel?> GetProductDetailsAsync(int id);
}

public class StoreService : IStoreService
{
    private const int LowStockThreshold = 5;

    private readonly AppDbContext _db;

    public StoreService(AppDbContext db) => _db = db;

    public async Task<StoreProductListViewModel> GetProductsAsync(StoreFilterViewModel filter)
    {
        IQueryable<Product> query = _db.Products.AsNoTracking().Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(p => p.Name.Contains(term));
        }

        if (filter.CategoryId is { } categoryId)
        {
            query = query.Where(p => p.CategoryId == categoryId);
        }

        if (filter.PlatformId is { } platformId)
        {
            query = query.Where(p => p.PlatformId == platformId);
        }

        if (filter.InStockOnly)
        {
            query = query.Where(p => p.StockQuantity > 0);
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)StoreFilterViewModel.PageSize));
        var page = Math.Min(filter.Page, totalPages);

        query = filter.Sort switch
        {
            ProductSort.PriceAsc => query.OrderBy(p => p.Price).ThenBy(p => p.Name),
            ProductSort.PriceDesc => query.OrderByDescending(p => p.Price).ThenBy(p => p.Name),
            ProductSort.Newest => query.OrderByDescending(p => p.CreatedAtUtc).ThenBy(p => p.Name),
            _ => query.OrderBy(p => p.Name)
        };

        var products = await query
            .Skip((page - 1) * StoreFilterViewModel.PageSize)
            .Take(StoreFilterViewModel.PageSize)
            .Select(p => new StoreProductCardViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                CategoryName = p.Category.Name,
                PlatformName = p.Platform != null ? p.Platform.Name : null,
                StockStatus = p.StockQuantity == 0
                    ? StockStatus.OutOfStock
                    : p.StockQuantity <= LowStockThreshold ? StockStatus.LowStock : StockStatus.InStock
            })
            .ToListAsync();

        return new StoreProductListViewModel
        {
            Filter = new StoreFilterViewModel
            {
                Search = filter.Search,
                CategoryId = filter.CategoryId,
                PlatformId = filter.PlatformId,
                InStockOnly = filter.InStockOnly,
                Sort = filter.Sort,
                Page = page
            },
            Products = products,
            TotalCount = totalCount,
            TotalPages = totalPages,
            Categories = await _db.Categories.AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategoryFilterItem(c.Id, c.Name))
                .ToListAsync(),
            Platforms = await _db.Platforms.AsNoTracking()
                .OrderBy(p => p.Name)
                .Select(p => new PlatformFilterItem(p.Id, p.Name))
                .ToListAsync()
        };
    }

    public async Task<ProductDetailsViewModel?> GetProductDetailsAsync(int id)
    {
        var product = await _db.Products
            .AsNoTracking()
            .Where(p => p.Id == id && p.IsActive)
            .Select(p => new ProductDetailsViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.Name,
                PlatformName = p.Platform != null ? p.Platform.Name : null,
                StockStatus = p.StockQuantity == 0
                    ? StockStatus.OutOfStock
                    : p.StockQuantity <= LowStockThreshold ? StockStatus.LowStock : StockStatus.InStock
            })
            .FirstOrDefaultAsync();

        if (product is null)
        {
            return null;
        }

        var approvedReviews = _db.Reviews.AsNoTracking().Where(r => r.ProductId == id && r.IsApproved);

        product.ReviewCount = await approvedReviews.CountAsync();
        product.AverageRating = product.ReviewCount == 0
            ? null
            : await approvedReviews.AverageAsync(r => (double)r.Rating);

        product.Reviews = await approvedReviews
            .OrderByDescending(r => r.CreatedAtUtc)
            .Take(10)
            .Select(r => new ReviewItemViewModel
            {
                ReviewerName = r.ApplicationUser.FirstName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAtUtc = r.CreatedAtUtc
            })
            .ToListAsync();

        product.RelatedProducts = await _db.Products.AsNoTracking()
            .Where(p => p.IsActive && p.CategoryId == product.CategoryId && p.Id != id)
            .OrderBy(p => p.Name)
            .Take(4)
            .Select(p => new StoreProductCardViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                ImageUrl = p.ImageUrl,
                CategoryName = p.Category.Name,
                PlatformName = p.Platform != null ? p.Platform.Name : null,
                StockStatus = p.StockQuantity == 0
                    ? StockStatus.OutOfStock
                    : p.StockQuantity <= LowStockThreshold ? StockStatus.LowStock : StockStatus.InStock
            })
            .ToListAsync();

        return product;
    }
}
