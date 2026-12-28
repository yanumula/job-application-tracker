using System.ComponentModel.DataAnnotations;

namespace JobApplicationTracker.Api.Models;

public class JobApplicationRequest : IValidatableObject
{
    [Required]
    [StringLength(100)]
    public string Company { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Role { get; set; } = string.Empty;

    [Required]
    public ApplicationStatus? Status { get; set; }

    [Required]
    public DateOnly? AppliedDate { get; set; }

    [StringLength(2000)]
    public string? Notes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AppliedDate.HasValue && AppliedDate.Value > DateOnly.FromDateTime(DateTime.UtcNow))
        {
            yield return new ValidationResult(
                "Applied date cannot be in the future.",
                [nameof(AppliedDate)]);
        }
    }
}
