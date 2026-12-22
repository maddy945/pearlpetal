using PearlPetal.Web.Models;

namespace PearlPetal.Web.Data.Seed;

public static class CatalogSeedData
{
    // Fixed date so re-running migrations never shows the seed rows as changed.
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static readonly Category[] Categories =
    {
        new() { Id = 1, Name = "Earrings", Description = "Pearl drops, studs, and everyday earrings." },
        new() { Id = 2, Name = "Necklaces", Description = "Pendants and chains with pearl details." },
        new() { Id = 3, Name = "Rings", Description = "Rings in gold, rose gold, and silver." },
        new() { Id = 4, Name = "Bracelets", Description = "Stretch and chain bracelets." }
    };

    // Metal or material for each piece (stored in the Platform table).
    public static readonly Platform[] Platforms =
    {
        new() { Id = 1, Name = "Gold" },
        new() { Id = 2, Name = "Rose Gold" },
        new() { Id = 3, Name = "Silver" }
    };

    // Prices are approximate (USD). Check them before you publish.
    public static readonly Product[] Products =
    {
        new() { Id = 1, Name = "Pearl Drop Earrings", Description = "Freshwater pearls on 14k gold-filled hooks.", Price = 89m, StockQuantity = 20, CategoryId = 1, PlatformId = 1, ImageUrl = "/images/products/pearl-drop-earrings.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 2, Name = "Petal Pearl Necklace", Description = "A delicate chain with a single petal-shaped pearl.", Price = 149m, StockQuantity = 15, CategoryId = 2, PlatformId = 1, ImageUrl = "/images/products/petal-pearl-necklace.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 3, Name = "Rose Gold Ring", Description = "Rose gold band with a blush pearl centre.", Price = 120m, StockQuantity = 12, CategoryId = 3, PlatformId = 2, ImageUrl = "/images/products/rose-gold-ring.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 4, Name = "Pearl Bracelet", Description = "Stretch bracelet of hand-matched pearls.", Price = 98m, StockQuantity = 18, CategoryId = 4, PlatformId = 3, ImageUrl = "/images/products/pearl-bracelet.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 5, Name = "Blossom Pendant", Description = "Floral pendant with a small pearl accent.", Price = 75m, StockQuantity = 10, CategoryId = 2, PlatformId = 2, ImageUrl = "/images/products/blossom-pendant.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 6, Name = "Pearl Stud Set", Description = "Three pairs of studs in graduated sizes.", Price = 55m, StockQuantity = 25, CategoryId = 1, PlatformId = 3, ImageUrl = "/images/products/pearl-stud-set.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 7, Name = "Freshwater Pearl Choker", Description = "A classic choker of freshwater pearls on a gold clasp.", Price = 110m, StockQuantity = 15, CategoryId = 2, PlatformId = 1, ImageUrl = "/images/products/pearl-choker.jpg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 8, Name = "Pearl Cocktail Ring", Description = "A statement ring with a large pearl set in sterling silver.", Price = 135m, StockQuantity = 10, CategoryId = 3, PlatformId = 3, ImageUrl = "/images/products/pearl-cocktail-ring.jpg", IsActive = true, CreatedAtUtc = SeedDate },
    };
}
