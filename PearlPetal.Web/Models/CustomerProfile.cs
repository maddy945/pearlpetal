using System.ComponentModel.DataAnnotations;

namespace PearlPetal.Web.Models;

public class CustomerProfile
{
    public int Id { get; set; }

    public string ApplicationUserId { get; set; } = string.Empty;
    public ApplicationUser ApplicationUser { get; set; } = null!;

    public DateOnly? DateOfBirth { get; set; }

    [MaxLength(500)]
    public string? MarketingPreferences { get; set; }
}
