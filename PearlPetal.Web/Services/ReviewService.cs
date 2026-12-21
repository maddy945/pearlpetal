using PearlPetal.Web.Data;
using PearlPetal.Web.Models;
using PearlPetal.Web.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace PearlPetal.Web.Services;

public record ReviewResult(bool Success, string Message);

public interface IReviewService
{
    Task<ReviewEligibility> GetEligibilityAsync(string userId, int productId);
    Task<ReviewResult> SubmitAsync(string userId, SubmitReviewViewModel model);
    Task<List<PendingReviewViewModel>> GetPendingAsync();
    Task<ReviewResult> ApproveAsync(int reviewId);
    Task<ReviewResult> DeleteAsync(int reviewId);
}

public class ReviewService : IReviewService
{
    private readonly AppDbContext _db;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(AppDbContext db, ILogger<ReviewService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<ReviewEligibility> GetEligibilityAsync(string userId, int productId)
    {
        var hasPurchased = await _db.OrderItems.AnyAsync(oi =>
            oi.ProductId == productId &&
            oi.Order.ApplicationUserId == userId &&
            oi.Order.Status == OrderStatus.Delivered);

        var hasReviewed = await _db.Reviews.AnyAsync(r =>
            r.ProductId == productId && r.ApplicationUserId == userId);

        return new ReviewEligibility(IsSignedIn: true, HasPurchased: hasPurchased, HasReviewed: hasReviewed);
    }

    public async Task<ReviewResult> SubmitAsync(string userId, SubmitReviewViewModel model)
    {
        var eligibility = await GetEligibilityAsync(userId, model.ProductId);

        if (!eligibility.HasPurchased)
        {
            return new ReviewResult(false, "You can review a piece once it has been delivered to you.");
        }

        if (eligibility.HasReviewed)
        {
            return new ReviewResult(false, "You have already reviewed this product.");
        }

        _db.Reviews.Add(new Review
        {
            ProductId = model.ProductId,
            ApplicationUserId = userId,
            Rating = model.Rating,
            Comment = string.IsNullOrWhiteSpace(model.Comment) ? null : model.Comment.Trim(),
            IsApproved = false,
            CreatedAtUtc = DateTime.UtcNow
        });

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Duplicate review attempt by user {UserId}", userId);
            return new ReviewResult(false, "You have already reviewed this product.");
        }

        return new ReviewResult(true, "Thank you! Your review will appear once it has been approved.");
    }

    public async Task<List<PendingReviewViewModel>> GetPendingAsync()
    {
        return await _db.Reviews
            .AsNoTracking()
            .Where(r => !r.IsApproved)
            .OrderBy(r => r.CreatedAtUtc)
            .Select(r => new PendingReviewViewModel
            {
                Id = r.Id,
                ProductName = r.Product.Name,
                CustomerEmail = r.ApplicationUser.Email ?? string.Empty,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAtUtc = r.CreatedAtUtc
            })
            .ToListAsync();
    }

    public async Task<ReviewResult> ApproveAsync(int reviewId)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId);
        if (review is null)
        {
            return new ReviewResult(false, "Review not found.");
        }

        review.IsApproved = true;
        await _db.SaveChangesAsync();
        return new ReviewResult(true, "Review approved and published.");
    }

    public async Task<ReviewResult> DeleteAsync(int reviewId)
    {
        var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == reviewId);
        if (review is null)
        {
            return new ReviewResult(false, "Review not found.");
        }

        _db.Reviews.Remove(review);
        await _db.SaveChangesAsync();
        return new ReviewResult(true, "Review removed.");
    }
}
