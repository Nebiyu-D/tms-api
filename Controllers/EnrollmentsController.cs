using Microsoft.AspNetCore.Mvc;
using tms_api.Services;
using tms_api.Dtos;

namespace tms_api.Controllers;

[ApiController]
[Route("api/courses/{courseId:int}/enrollments")]
public class EnrollmentsController(ICourseService courseService, IEnrollmentService enrollmentService) : ControllerBase
{
    // GET /api/enrollments — returns all enrollment records
    [HttpGet("{id:int}", Name = nameof(GetEnrollment))]
    public async Task<IActionResult> GetEnrollment(int id, int courseId, CancellationToken ct)
    {
        var enrollment = await enrollmentService.GetByIdAsync(courseId,id, ct);
        return enrollment is not null ? Ok(enrollment) : NotFound();
    }

[HttpPost]
    public async Task<IActionResult> EnrollStudent(int courseId, EnrollStudentRequest request, CancellationToken ct)
    {
        // Gate 1 (Page 15): Parent lookup validation optimization
        var course = await courseService.GetByIdAsync(courseId, ct);
        if (course is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Course not found",
                Detail = $"Course with ID {courseId} does not exist.",
                Status = StatusCodes.Status404NotFound
            });
        }

        // Gate 2 (Page 16): Business Rule enforcement (409 Conflict over 500 crash)
        if (course.EnrollmentCount >= course.MaxCapacity)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Course is full",
                Status = StatusCodes.Status409Conflict,
                Detail = $"Course '{course.Title}' has reached its maximum capacity of {course.MaxCapacity}."
            });
        }

        var result = await enrollmentService.CreateAsync(courseId, request, ct);

        return CreatedAtAction(nameof(GetEnrollment), new { courseId, id = result.Id }, result);
    }
}


