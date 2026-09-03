using System.ComponentModel.DataAnnotations;

namespace TmsApi.Application.DTOs;

public sealed record UpdateAssessmentRequest
{
    [Required, MaxLength(200)]
    public required string Title { get; init; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal MaxScore { get; init; }

    [Range(typeof(decimal), "0", "100")]
    public decimal Weight { get; init; }
}