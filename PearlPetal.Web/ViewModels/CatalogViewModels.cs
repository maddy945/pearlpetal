using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PearlPetal.Web.ViewModels;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price is required.")]
    [Range(0.01, 100000, ErrorMessage = "Price must be between 0.01 and 100,000.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Stock quantity is required.")]
    [Range(0, 100000, ErrorMessage = "Stock must be between 0 and 100,000.")]
    [Display(Name = "Stock quantity")]
    public int StockQuantity { get; set; }

    [Display(Name = "Product is active (visible in the store)")]
    public bool IsActive { get; set; } = true;

    [Required(ErrorMessage = "Please choose a category.")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Display(Name = "Platform")]
    public int? PlatformId { get; set; }

    public string? CurrentImageUrl { get; set; }

    [Display(Name = "Product image")]
    public IFormFile? ImageFile { get; set; }

    // Base64 copy of the row version, carried in a hidden field for optimistic concurrency.
    public string? RowVersionBase64 { get; set; }

    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Platforms { get; set; } = Enumerable.Empty<SelectListItem>();
}

public class ProductListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? PlatformName { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool HasOrders { get; set; }
}

public class CategoryViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    public int ProductCount { get; set; }
}

public class PlatformViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Platform name is required.")]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public int ProductCount { get; set; }
}
