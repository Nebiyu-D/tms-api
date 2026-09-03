using Microsoft.EntityFrameworkCore;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Infrastructure.Services;

public sealed class AssessmentService(TmsDbContext dbContext) : IAssessmentService
{
    public async Task<IReadOnlyList<AssessmentResponseDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Assessments
            .AsNoTracking()
            .Select(ToResponseExpression())
            .ToListAsync(cancellationToken);
    }

    public Task<AssessmentResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return dbContext.Assessments
            .AsNoTracking()
            .Where(assessment => assessment.Id == id)
            .Select(ToResponseExpression())
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<AssessmentResponseDto?> CreateAsync(
        CreateAssessmentRequest request,
        CancellationToken cancellationToken)
    {
        var courseExists = await dbContext.Courses
            .AnyAsync(course => course.Id == request.CourseId, cancellationToken);
        if (!courseExists)
        {
            return null;
        }

        var assessment = new Assessment
        {
            Title = request.Title,
            MaxScore = request.MaxScore,
            Weight = request.Weight,
            CourseId = request.CourseId
        };

        dbContext.Assessments.Add(assessment);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(assessment);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateAssessmentRequest request,
        CancellationToken cancellationToken)
    {
        var assessment = await dbContext.Assessments.FindAsync([id], cancellationToken);
        if (assessment is null)
        {
            return false;
        }

        assessment.Title = request.Title;
        assessment.MaxScore = request.MaxScore;
        assessment.Weight = request.Weight;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var assessment = await dbContext.Assessments.FindAsync([id], cancellationToken);
        if (assessment is null)
        {
            return false;
        }

        dbContext.Assessments.Remove(assessment);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static AssessmentResponseDto ToResponse(Assessment assessment) => new(
        assessment.Id,
        assessment.Title,
        assessment.MaxScore,
        assessment.Weight,
        assessment.CourseId);

    private static System.Linq.Expressions.Expression<Func<Assessment, AssessmentResponseDto>> ToResponseExpression() =>
        assessment => new AssessmentResponseDto(
            assessment.Id,
            assessment.Title,
            assessment.MaxScore,
            assessment.Weight,
            assessment.CourseId);
}