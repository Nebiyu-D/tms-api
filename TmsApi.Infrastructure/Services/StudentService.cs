/*using Microsoft.EntityFrameworkCore;
using tms_api.Data;
using tms_api.Dtos;
using tms_api.Entities;


namespace tms_api.Services;

public class StudentService(TmsDbContext context) : IStudentService
{
    public async Task<StudentResponseDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await context.Students
            .AsNoTracking()
            .Where(s => s.Id == id && !s.IsDeleted)
            .Select(s => new StudentResponseDto(
                s.Id, s.RegistrationNumber, s.Name, s.Age, s.GPA, s.IsActive, s.IsDeleted, s.StudentCount))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<bool> RegistrationNumberExistsAsync(string regNum, CancellationToken ct)
    {
        return await context.Students.AsNoTracking().AnyAsync(s => s.RegistrationNumber == regNum, ct);
    }

    public async Task<PagedResponse<StudentResponseDto>> GetPagedStudentsAsync(PagedRequest request, CancellationToken ct)
    {
        var query = context.Students.AsNoTracking().Where(s => !s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(s => EF.Functions.ILike(s.Name, $"%{request.Search}%") 
                                  || EF.Functions.ILike(s.RegistrationNumber, $"%{request.Search}%"));
        }

    
        var totalCount = await query.CountAsync(ct);

    
        query = request.OrderBy switch
        {
            "RegistrationNumber" => request.Descending ? query.OrderByDescending(s => s.RegistrationNumber) : query.OrderBy(s => s.RegistrationNumber),
            "GPA" => request.Descending ? query.OrderByDescending(s => s.GPA) : query.OrderBy(s => s.GPA),
            "Age" => request.Descending ? query.OrderByDescending(s => s.Age) : query.OrderBy(s => s.Age),
            _ => request.Descending ? query.OrderByDescending(s => s.Name) : query.OrderBy(s => s.Name)
        };

        // 4. Bound segment offsets and map structures[cite: 2]
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(s => new StudentResponseDto(
                s.Id, s.RegistrationNumber, s.Name, s.Age, s.GPA, s.IsActive, s.IsDeleted, s.StudentCount))
            .ToListAsync(ct);

        return new PagedResponse<StudentResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }
    
}
*/

//using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Domain.Entities;
using tms_api.Data.Entities;
using TmsApi.Application.DTOs;
using Microsoft.Extensions.Logging;
using tms_api.Data;

namespace TmsApi.Infrastructure.Persistence;

public class StudentService : IStudentService
{
    private readonly Dictionary<string, Student> _store = new();
    private readonly ILogger<StudentService> _logger;
    private readonly TmsDbContext _context; // 1. Added database context field

    // 2. Combined constructor to accept both the DB Context and the Logger
    public StudentService(TmsDbContext context, ILogger<StudentService> logger)
    {
        _context = context;
        _logger = logger;
        
        // Seed data — all students enrolled in a course
        var seeds = new[]
        {
            new Student { Id = 1, RegistrationNumber = "STU-001", Name = "Abeba", Age = 22, GPA = 3.8m },
            new Student { Id = 2, RegistrationNumber = "STU-002", Name = "Kidane", Age = 21, GPA = 2.4m },
            new Student { Id = 3, RegistrationNumber = "STU-003", Name = "Dawit", Age = 20, GPA = 3.1m },
            new Student { Id = 4, RegistrationNumber = "STU-004", Name = "Sara", Age = 23, GPA = 3.9m },
            new Student { Id = 5, RegistrationNumber = "STU-005", Name = "Frehiwot", Age = 19, GPA = 2.0m },
        };
        foreach (var s in seeds) _store[s.RegistrationNumber] = s;
    }

    public Task<IReadOnlyList<Student>> GetAllAsync()
    {
        IReadOnlyList<Student> all = _store.Values.ToList();
        return Task.FromResult(all);
    }

    public Task<Student?> GetByIdAsync(string id)
    {
        _store.TryGetValue(id, out var student);
        if (student is null)
            _logger.LogWarning("Student {StudentId} not found", id);
        return Task.FromResult(student);
    }

    public Task<Student> CreateAsync(Student student)
    {
        _store[student.RegistrationNumber] = student;
        _logger.LogInformation("Created student {StudentId} {StudentName}",
            student.Id, student.Name);
        return Task.FromResult(student);
    }

    public Task<bool> DeleteAsync(string id)
    {
        var removed = _store.Remove(id);
        if (removed)
            _logger.LogInformation("Deleted student {StudentId}", id);
        else
            _logger.LogWarning("Delete failed student {StudentId} not found", id);
        return Task.FromResult(removed);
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
