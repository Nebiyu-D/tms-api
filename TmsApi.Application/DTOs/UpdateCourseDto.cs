namespace TmsApi.Application.DTOs;

public sealed record UpdateCourseDto(
    string Title,
    string Description,
    string InstructorId);