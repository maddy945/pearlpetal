using System.ComponentModel.DataAnnotations;

namespace PearlPetal.Web.ViewModels;

public class SubmitReviewViewModel
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 5, ErrorMessage = "Please choose a rating from 1 to 5 stars.")]
    public int Rating { get; set; }

    [StringLength(1000, ErrorMessage = "Your review can be at most 1000 characters.")]
    public string? Comment { get; set; }
}

public record ReviewEligibility(bool IsSignedIn, bool HasPurchased, bool HasReviewed)
{
    public bool CanReview => IsSignedIn && HasPurchased && !HasReviewed;
}

public class PendingReviewViewModel
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
