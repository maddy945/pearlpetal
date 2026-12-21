using PearlPetal.Web.Data.Seed;
using PearlPetal.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace PearlPetal.Web.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Platform> Platforms => Set<Platform>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        ConfigureUsers(builder);
        ConfigureCatalog(builder);
        ConfigureCart(builder);
        ConfigureOrders(builder);
        ConfigureReviews(builder);

        builder.Entity<Category>().HasData(CatalogSeedData.Categories);
        builder.Entity<Platform>().HasData(CatalogSeedData.Platforms);
        builder.Entity<Product>().HasData(CatalogSeedData.Products);
    }

    private static void ConfigureUsers(ModelBuilder builder)
    {
        builder.Entity<ApplicationUser>(e =>
        {
            e.Property(u => u.FirstName).HasMaxLength(50).IsRequired();
            e.Property(u => u.LastName).HasMaxLength(50).IsRequired();
        });

        builder.Entity<CustomerProfile>(e =>
        {
            e.HasOne(p => p.ApplicationUser)
             .WithOne(u => u.Profile)
             .HasForeignKey<CustomerProfile>(p => p.ApplicationUserId)
             .OnDelete(DeleteBehavior.Cascade);

            e.Property(p => p.MarketingPreferences).HasMaxLength(500);
        });

        builder.Entity<Address>(e =>
        {
            e.HasOne(a => a.ApplicationUser)
             .WithMany(u => u.Addresses)
             .HasForeignKey(a => a.ApplicationUserId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(a => a.ApplicationUserId);
        });
    }

    private static void ConfigureCatalog(ModelBuilder builder)
    {
        builder.Entity<Category>(e => e.HasIndex(c => c.Name).IsUnique());
        builder.Entity<Platform>(e => e.HasIndex(p => p.Name).IsUnique());

        builder.Entity<Product>(e =>
        {
            e.Property(p => p.Price).HasPrecision(18, 2);

            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Product_Price_NonNegative", "[Price] >= 0");
                t.HasCheckConstraint("CK_Product_Stock_NonNegative", "[StockQuantity] >= 0");
            });

            e.HasIndex(p => p.Name);

            e.HasOne(p => p.Category)
             .WithMany(c => c.Products)
             .HasForeignKey(p => p.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(p => p.Platform)
             .WithMany(pl => pl.Products)
             .HasForeignKey(p => p.PlatformId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureCart(ModelBuilder builder)
    {
        builder.Entity<Cart>(e =>
        {
            e.HasOne(c => c.ApplicationUser)
             .WithOne(u => u.Cart)
             .HasForeignKey<Cart>(c => c.ApplicationUserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CartItem>(e =>
        {
            e.HasIndex(ci => new { ci.CartId, ci.ProductId }).IsUnique();
            e.ToTable(t => t.HasCheckConstraint("CK_CartItem_Quantity", "[Quantity] > 0"));

            e.HasOne(ci => ci.Cart)
             .WithMany(c => c.Items)
             .HasForeignKey(ci => ci.CartId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(ci => ci.Product)
             .WithMany(p => p.CartItems)
             .HasForeignKey(ci => ci.ProductId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureOrders(ModelBuilder builder)
    {
        builder.Entity<Order>(e =>
        {
            e.HasIndex(o => o.OrderNumber).IsUnique();
            e.Property(o => o.OrderNumber).HasMaxLength(20);
            e.Property(o => o.SubtotalAmount).HasPrecision(18, 2);
            e.Property(o => o.TotalAmount).HasPrecision(18, 2);
            e.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);

            e.HasOne(o => o.ApplicationUser)
             .WithMany(u => u.Orders)
             .HasForeignKey(o => o.ApplicationUserId)
             .OnDelete(DeleteBehavior.Restrict);

            e.OwnsOne(o => o.ShippingAddress, sa =>
            {
                sa.Property(a => a.FullName).HasMaxLength(100).IsRequired();
                sa.Property(a => a.Line1).HasMaxLength(200).IsRequired();
                sa.Property(a => a.Line2).HasMaxLength(200);
                sa.Property(a => a.City).HasMaxLength(100).IsRequired();
                sa.Property(a => a.PostalCode).HasMaxLength(20).IsRequired();
                sa.Property(a => a.Country).HasMaxLength(100).IsRequired();
            });
        });

        builder.Entity<OrderItem>(e =>
        {
            e.Property(oi => oi.UnitPrice).HasPrecision(18, 2);
            e.ToTable(t => t.HasCheckConstraint("CK_OrderItem_Quantity", "[Quantity] > 0"));

            e.HasOne(oi => oi.Order)
             .WithMany(o => o.Items)
             .HasForeignKey(oi => oi.OrderId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(oi => oi.Product)
             .WithMany(p => p.OrderItems)
             .HasForeignKey(oi => oi.ProductId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Payment>(e =>
        {
            e.Property(p => p.Amount).HasPrecision(18, 2);
            e.Property(p => p.Method).HasConversion<string>().HasMaxLength(30);
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);

            e.HasOne(p => p.Order)
             .WithOne(o => o.Payment)
             .HasForeignKey<Payment>(p => p.OrderId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureReviews(ModelBuilder builder)
    {
        builder.Entity<Review>(e =>
        {
            e.HasIndex(r => new { r.ProductId, r.ApplicationUserId }).IsUnique();
            e.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5"));

            e.HasOne(r => r.Product)
             .WithMany(p => p.Reviews)
             .HasForeignKey(r => r.ProductId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(r => r.ApplicationUser)
             .WithMany(u => u.Reviews)
             .HasForeignKey(r => r.ApplicationUserId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
