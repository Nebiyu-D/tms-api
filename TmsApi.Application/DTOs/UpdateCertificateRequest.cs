using System.ComponentModel.DataAnnotations;

namespace TmsApi.Application.DTOs;

public sealed record UpdateCertificateRequest
{
    [Required, MaxLength(100)]
    public required string SerialNumber { get; init; }

    [Range(1, int.MaxValue)]
    public int StudentId { get; init; }

    [Range(1, int.MaxValue)]
    public int CourseId { get; init; }
}