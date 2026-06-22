using Microsoft.AspNetCore.Mvc;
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
}