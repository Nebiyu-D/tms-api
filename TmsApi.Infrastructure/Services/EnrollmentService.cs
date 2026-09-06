using Microsoft.EntityFrameworkCore;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using TmsApi.Application.DTOs;
using Microsoft.Extensions.Logging;


namespace TmsApi.Infrastructure.Persistence;
   
    public class EnrollmentService(TmsDbContext context, ILogger<EnrollmentService> logger) : IEnrollmentService
{
    public Task<EnrollmentResponseDto?> GetByIdAsync(int courseId, int id, CancellationToken ct) =>
            context.Enrollments
            .AsNoTracking()
            .Where(e => e.Id == id && e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.Course.Title,
                e.StudentId,
                e.Student.Name,
                e.IsApproved ? "Approved" : "Pending",
                e.EnrolledAt))
            .FirstOrDefaultAsync(ct);
    public async Task<EnrollmentResponseDto> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct)
    {
        var studentExists = await context.Students
            .AsNoTracking()
            .AnyAsync(s => s.Id == request.StudentId, ct);

        if (!studentExists)
        {
            throw new InvalidOperationException($"Student {request.StudentId} not found.");
        }

        var enrollment = new Enrollment
        {
            CourseId = courseId,
            StudentId = request.StudentId,
            EnrolledAt = DateTime.UtcNow
        };

        await context.Enrollments.AddAsync(enrollment, ct);
        await context.SaveChangesAsync(ct);

        return (await GetByIdAsync(courseId, enrollment.Id, ct))!;
    }
    // Place this right underneath your CreateAsync method:
    public async Task<IReadOnlyList<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct)
    {
        return await context.Enrollments
            .AsNoTracking() 
            .Where(e => e.CourseId == courseId) 
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.Course.Title,
                e.StudentId,
                e.Student.Name,
                e.IsApproved ? "Approved" : "Pending",
                e.EnrolledAt))
            .ToListAsync(ct);
    }
    public async Task<bool> ExistsAsync(int studentId, string courseCode, CancellationToken ct)
    {
        return await context.Enrollments
            .AsNoTracking()
            .AnyAsync(e => e.StudentId == studentId && e.Course.Code == courseCode, ct);
    }
    public async Task AddAsync(Enrollment enrollment, CancellationToken ct)
    {
        await context.Enrollments.AddAsync(enrollment, ct);
        await context.SaveChangesAsync(ct);
    }
    public async Task<IReadOnlyList<Enrollment>> GetByStudentIdAsync(int studentId, CancellationToken ct)
    {
        // implementation here
        return new List<Enrollment>();
    }
    public async Task<IReadOnlyList<EnrollmentResponseDto>> GetAllAsync(CancellationToken ct)
    {
        var items = await context.Enrollments
            .AsNoTracking()
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.Course.Title,
                e.StudentId,
                e.Student.Name,
                e.IsApproved ? "Approved" : "Pending",
                e.EnrolledAt))
            .ToListAsync(ct);

        return items;
    }

    public async Task ApproveAsync(string id, CancellationToken ct)
{
    if (!int.TryParse(id, out var enrollmentId))
    {
        throw new ArgumentException($"Invalid enrollment ID format: '{id}'");
    }

    var entity = await context.Enrollments.FindAsync([enrollmentId], ct);
    if (entity is null)
    {
        throw new InvalidOperationException($"Enrollment {id} not found.");
    }

    entity.IsApproved = true;
    await context.SaveChangesAsync(ct);
}
}
  
  