using System.ComponentModel.DataAnnotations;

namespace TmsApi.Application.DTOs;

public record CreateAssessmentRequest
{
    [Required, MaxLength(200)]
    public required string Title { get; init; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal MaxScore { get; init; }

    [Range(typeof(decimal), "0", "100")]
    public decimal Weight { get; init; }

    [Range(1, int.MaxValue)]
    public int CourseId { get; init; }
}