using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace PearlPetal.Web.Services;

public class LocalImageStorageService : IImageStorageService
{
    private const string PublicFolder = "/images/products";
    private readonly IWebHostEnvironment _env;
    private readonly long _maxBytes;
    private readonly ILogger<LocalImageStorageService> _logger;

    public LocalImageStorageService(
        IWebHostEnvironment env,
        IConfiguration configuration,
        ILogger<LocalImageStorageService> logger)
    {
        _env = env;
        _maxBytes = configuration.GetValue<long>("ProductImages:MaxFileSizeBytes", 2_097_152);
        _logger = logger;
    }

    public async Task<string> SaveProductImageAsync(IFormFile file)
    {
        var extension = ProductImageValidator.ValidateAndGetExtension(file, _maxBytes);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var folder = Path.Combine(_env.WebRootPath, "images", "products");
        Directory.CreateDirectory(folder);

        await using var target = File.Create(Path.Combine(folder, fileName));
        await using var source = file.OpenReadStream();
        await source.CopyToAsync(target);

        _logger.LogInformation("Saved product image {FileName}", fileName);
        return $"{PublicFolder}/{fileName}";
    }

    public Task DeleteProductImageAsync(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl) ||
            !imageUrl.StartsWith(PublicFolder + "/", StringComparison.Ordinal))
        {
            return Task.CompletedTask;
        }

        var fullPath = Path.Combine(_env.WebRootPath, "images", "products", Path.GetFileName(imageUrl));
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}
