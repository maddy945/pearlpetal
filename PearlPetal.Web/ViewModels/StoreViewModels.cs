using System.ComponentModel.DataAnnotations;

namespace PearlPetal.Web.ViewModels;

public enum ProductSort
{
    Name,
    PriceAsc,
    PriceDesc,
    Newest
}

public enum StockStatus
{
    InStock,
    LowStock,
    OutOfStock
}

public class StoreFilterViewModel
{
    public const int PageSize = 12;

    [StringLength(100)]
    public string? Search { get; set; }

    public int? CategoryId { get; set; }

    public int? PlatformId { get; set; }

    [Display(Name = "In stock only")]
    public bool InStockOnly { get; set; }

    public ProductSort Sort { get; set; } = ProductSort.Name;

    [Range(1, 1000)]
    public int Page { get; set; } = 1;
}

public class StoreProductCardViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? PlatformName { get; set; }
    public StockStatus StockStatus { get; set; }
}

public record CategoryFilterItem(int Id, string Name);
public record PlatformFilterItem(int Id, string Name);

public class StoreProductListViewModel
{
    public StoreFilterViewModel Filter { get; set; } = new();
    public List<StoreProductCardViewModel> Products { get; set; } = new();
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public IEnumerable<CategoryFilterItem> Categories { get; set; } = Enumerable.Empty<CategoryFilterItem>();
    public IEnumerable<PlatformFilterItem> Platforms { get; set; } = Enumerable.Empty<PlatformFilterItem>();

    public bool HasPreviousPage => Filter.Page > 1;
    public bool HasNextPage => Filter.Page < TotalPages;
}

public class ProductDetailsViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string? PlatformName { get; set; }
    public StockStatus StockStatus { get; set; }

    public double? AverageRating { get; set; }
    public int ReviewCount { get; set; }
    public List<ReviewItemViewModel> Reviews { get; set; } = new();
    public List<StoreProductCardViewModel> RelatedProducts { get; set; } = new();

    public ReviewEligibility Eligibility { get; set; } = new(false, false, false);
}

public class ReviewItemViewModel
{
    public string ReviewerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
