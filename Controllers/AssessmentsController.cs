using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;

namespace TmsApi.Api.Controllers;

[Authorize(Roles = "Instructor,Admin")]
[ApiController]
[Route("api/assessments")]
[Tags("Assessments")]
[Produces("application/json")]
public class AssessmentsController(IAssessmentService assessmentService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AssessmentResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await assessmentService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}", Name = nameof(GetAssessmentById))]
    [ProducesResponseType(typeof(AssessmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAssessmentById(int id, CancellationToken cancellationToken)
    {
        var assessment = await assessmentService.GetByIdAsync(id, cancellationToken);

        return assessment is null ? NotFound() : Ok(assessment);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AssessmentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        CreateAssessmentRequest request,
        CancellationToken cancellationToken)
    {
        var response = await assessmentService.CreateAsync(request, cancellationToken);
        if (response is null)
        {
            return NotFound($"Course with ID {request.CourseId} was not found.");
        }

        return CreatedAtAction(nameof(GetAssessmentById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        UpdateAssessmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!await assessmentService.UpdateAsync(id, request, cancellationToken))
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await assessmentService.DeleteAsync(id, cancellationToken))
        {
            return NotFound();
        }
        return NoContent();
    }
}