
//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Application.Interfaces;
using TmsApi.Domain.Entities;
using tms_api.Data.Entities;
using TmsApi.Application.DTOs;
using Microsoft.Extensions.Logging;

namespace TmsApi.Infrastructure.Persistence;

public class StudentService : IStudentService
{
    private readonly ILogger<StudentService> _logger;
    private readonly TmsDbContext _context;

    public StudentService(TmsDbContext context, ILogger<StudentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Student>> GetAllAsync()
    {
        return await _context.Students
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(string id)
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.RegistrationNumber == id);

        if (student is null)
            _logger.LogWarning("Student {StudentId} not found", id);
        return student;
    }

    public async Task<Student> CreateAsync(Student student)
    {
        student.Id = 0;
        await _context.Students.AddAsync(student);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created student {StudentId} {StudentName}",
            student.Id, student.Name);
        return student;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.RegistrationNumber == id);

        if (student is null)
        {
            _logger.LogWarning("Delete failed student {StudentId} not found", id);
            return false;
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Deleted student {StudentId}", id);
        return true;
    }

    public async Task<List<Student>> GetPagedStudentAsync(int pageNumber, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;

        return await _context.Students
            .OrderBy(s => s.Name)
            .ThenBy(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken); 
    }
    
    public async Task<List<CourseSummary>> GetTopCoursesAsync()
{
    return await _context.Enrollments
        .GroupBy(e => e.Course.Title)
        .Select(g => new CourseSummary
        {
            CourseTitle = g.Key,
            EnrollmentCount = g.Count()
        })
        .OrderByDescending(c => c.EnrollmentCount)
        .Take(5)
        .ToListAsync();
}
}
