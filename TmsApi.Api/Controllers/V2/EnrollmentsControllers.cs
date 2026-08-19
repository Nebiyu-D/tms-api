using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TmsApi.Application.Enrollments.Commands;
using TmsApi.Application.Enrollments.Queries;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Application.Hubs;

namespace TmsApi.Api.Controllers.V2;

[ApiController]
[Route("api/v{version:apiVersion}/enrollments")]
[ApiVersion("2.0")]
public class EnrollmentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IEnrollmentService _enrollmentService;
    private readonly IHubContext<TmsHub, ITmsHubClient> _hubContext;

    public EnrollmentsController(
        IMediator mediator, 
        IEnrollmentService enrollmentService,
        IHubContext<TmsHub, ITmsHubClient> hubContext)
    {
        _mediator = mediator;
        _enrollmentService = enrollmentService;
        _hubContext = hubContext;
    }

    [HttpPost]
    public async Task<IActionResult> Enroll(
        EnrollStudentCommand command, CancellationToken ct)
    {
        var result = await _mediator.Send(command, ct);

        return result.Match<IActionResult>(
            onSuccess: created => CreatedAtAction(
                nameof(GetSchedule),
                new { studentId = created.StudentId },
                created),
            onFailure: error =>
            {
                var status = error.Code switch
                {
                    "course_not_found" => StatusCodes.Status404NotFound,
                    "course_full" or "already_enrolled" => StatusCodes.Status409Conflict,
                    _ => StatusCodes.Status400BadRequest
                };

                return Problem(
                    statusCode: status,
                    title: "Enrollment rejected",
                    detail: error.Message,
                    type: $"https://tms.local/errors/{error.Code}");
            });
    }

    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(string id, CancellationToken ct)
    {
        await _enrollmentService.ApproveAsync(id, ct);

        await _hubContext.Clients.All.ReceiveEnrollmentStatusUpdated(id, "Approved");

        return NoContent();
    }

    [HttpGet("{studentId}/schedule")]
    public async Task<IActionResult> GetSchedule(
        int studentId, CancellationToken ct)
    {
        var schedule = await _mediator.Send(
            new GetStudentScheduleQuery(studentId), ct);
        return Ok(schedule);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EnrollmentResponseDto>), StatusCodes.Status200OK)]
    [EndpointSummary("List all enrollments")]
    public async Task<IActionResult> GetEnrollments(CancellationToken ct)
    {
        var enrollments = await _enrollmentService.GetAllAsync(ct);
        return Ok(enrollments);
    }
}