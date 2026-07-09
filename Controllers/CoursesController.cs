using Microsoft.AspNetCore.Mvc;
using tms_api.Services;
using tms_api.Dtos;

namespace tms_api.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController(ICourseService courseService) : ControllerBase
{
    [HttpGet("{id:int}", Name = nameof(GetCourseById))]
    public async Task<IActionResult> GetCourseById(int id, CancellationToken ct)
    {
        var course = await courseService.GetByIdAsync(id, ct);
        return course is not null ? Ok(course) : NotFound();
        throw new NotImplementedException();
    }
    [HttpGet]
    public async Task<IActionResult> GetCourses([FromQuery] PagedRequest request, CancellationToken ct)
    {
        var result = await courseService.GetCoursesAsync(request, ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCourse(CreateCourseRequest courseRequest, CancellationToken ct)
    {
        if (await courseService.CodeExistsAsync(courseRequest.Code, ct))
        {
        return Conflict(new ProblemDetails
        {
            Title = "Course code already exists",
            Detail = $"A course with code '{courseRequest.Code}' is already registered.",
            Status = StatusCodes.Status409Conflict
        });
        }
        var result = await courseService.CreateAsync(courseRequest, ct);
        return CreatedAtRoute(nameof(GetCourseById), new { id = result.Id }, result);
        throw new NotImplementedException();
    }
    
}











/*using Microsoft.AspNetCore.Mvc;
using tms_api.Entities;

[ApiController]
[Route("api/courses")]
public class CoursesController(ICourseService courseService) : ControllerBase
{
    // GET /api/courses
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var courses = await courseService.GetAllAsync();
        return Ok(courses);
    }

    // GET /api/courses/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var course = await courseService.GetByIdAsync(id);
        return course is not null ? Ok(course) : NotFound();
    }

    // POST /api/courses
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Course course)
    {
        var created = await courseService.CreateAsync(course);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // DELETE /api/courses/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var deleted = await courseService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}*/