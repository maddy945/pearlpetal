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
        new() { Id = 4, Name = "Bracelets", Description = "Stretch and chain bracelets." },
        new() { Id = 5, Name = "Gift Cards", Description = "Pearl Petal gift cards for any purchase." }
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
        new() { Id = 1, Name = "Pearl Drop Earrings", Description = "Freshwater pearls on 14k gold-filled hooks.", Price = 89m, StockQuantity = 20, CategoryId = 1, PlatformId = 1, ImageUrl = "/images/products/pearl-drop-earrings.svg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 2, Name = "Petal Pearl Necklace", Description = "A delicate chain with a single petal-shaped pearl.", Price = 149m, StockQuantity = 15, CategoryId = 2, PlatformId = 1, ImageUrl = "/images/products/petal-pearl-necklace.svg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 3, Name = "Rose Gold Ring", Description = "Rose gold band with a blush pearl centre.", Price = 120m, StockQuantity = 12, CategoryId = 3, PlatformId = 2, ImageUrl = "/images/products/rose-gold-ring.svg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 4, Name = "Pearl Bracelet", Description = "Stretch bracelet of hand-matched pearls.", Price = 98m, StockQuantity = 18, CategoryId = 4, PlatformId = 3, ImageUrl = "/images/products/pearl-bracelet.svg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 5, Name = "Blossom Pendant", Description = "Floral pendant with a small pearl accent.", Price = 75m, StockQuantity = 10, CategoryId = 2, PlatformId = 2, ImageUrl = "/images/products/blossom-pendant.svg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 6, Name = "Pearl Stud Set", Description = "Three pairs of studs in graduated sizes.", Price = 55m, StockQuantity = 25, CategoryId = 1, PlatformId = 3, ImageUrl = "/images/products/pearl-stud-set.svg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 7, Name = "Pearl Petal Gift Card $25", Description = "Digital gift card delivered by email.", Price = 25m, StockQuantity = 100, CategoryId = 5, PlatformId = null, ImageUrl = "/images/products/gift-card-25.svg", IsActive = true, CreatedAtUtc = SeedDate },
        new() { Id = 8, Name = "Pearl Petal Gift Card $50", Description = "Digital gift card delivered by email.", Price = 50m, StockQuantity = 100, CategoryId = 5, PlatformId = null, ImageUrl = "/images/products/gift-card-50.svg", IsActive = true, CreatedAtUtc = SeedDate }
    };
}
