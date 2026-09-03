using Microsoft.EntityFrameworkCore;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Infrastructure.Services;

public sealed class CertificateService(TmsDbContext dbContext) : ICertificateService
{
    public async Task<IReadOnlyList<CertificateResponseDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Certificates
            .AsNoTracking()
            .Select(ToResponseExpression())
            .ToListAsync(cancellationToken);
    }

    public Task<CertificateResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return dbContext.Certificates
            .AsNoTracking()
            .Where(certificate => certificate.Id == id)
            .Select(ToResponseExpression())
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<CertificateResponseDto?> CreateAsync(
        CreateCertificateRequest request,
        CancellationToken cancellationToken)
    {
        var studentExists = await dbContext.Students
            .AnyAsync(student => student.Id == request.StudentId, cancellationToken);
        var courseExists = await dbContext.Courses
            .AnyAsync(course => course.Id == request.CourseId, cancellationToken);
        if (!studentExists || !courseExists)
        {
            return null;
        }

        var certificate = new Certificate
        {
            SerialNumber = request.SerialNumber,
            StudentId = request.StudentId,
            CourseId = request.CourseId
        };

        dbContext.Certificates.Add(certificate);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ToResponse(certificate);
    }

    public async Task<bool> UpdateAsync(
        int id,
        UpdateCertificateRequest request,
        CancellationToken cancellationToken)
    {
        var certificate = await dbContext.Certificates.FindAsync([id], cancellationToken);
        if (certificate is null)
        {
            return false;
        }

        var studentExists = await dbContext.Students
            .AnyAsync(student => student.Id == request.StudentId, cancellationToken);
        var courseExists = await dbContext.Courses
            .AnyAsync(course => course.Id == request.CourseId, cancellationToken);
        if (!studentExists || !courseExists)
        {
            return false;
        }

        certificate.SerialNumber = request.SerialNumber;
        certificate.StudentId = request.StudentId;
        certificate.CourseId = request.CourseId;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var certificate = await dbContext.Certificates.FindAsync([id], cancellationToken);
        if (certificate is null)
        {
            return false;
        }

        dbContext.Certificates.Remove(certificate);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static CertificateResponseDto ToResponse(Certificate certificate) => new(
        certificate.Id,
        certificate.SerialNumber,
        certificate.IssuedAt,
        certificate.StudentId,
        certificate.CourseId);

    private static System.Linq.Expressions.Expression<Func<Certificate, CertificateResponseDto>> ToResponseExpression() =>
        certificate => new CertificateResponseDto(
            certificate.Id,
            certificate.SerialNumber,
            certificate.IssuedAt,
            certificate.StudentId,
            certificate.CourseId);
}