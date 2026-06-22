using tms_api.Entities;
public interface ICourseService
{
    Task<IReadOnlyList<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(string id);
    Task<Course> CreateAsync(Course course);
    Task<bool> DeleteAsync(string id);
}

public class CourseService : ICourseService
{
    private readonly Dictionary<string, Course> _store = new();
    private readonly ILogger<CourseService> _logger;

    public CourseService(ILogger<CourseService> logger)
    {
        _logger = logger;
        // Seed data — courses available for enrollment
        var seeds = new[]
        {/*
            new Course { Id = "CS-101", Title = "C# Fundamentals", Capacity = 30 },
            new Course { Id = "CS-201", Title = "ASP.NET Core", Capacity = 25 },
            new Course { Id = "CS-301", Title = "TypeScript Essentials", Capacity = 20 },*/
            new Course { Id = 1, Code = "CS-101", Title = "C# Fundamentals", Capacity = 30 },
            new Course { Id = 2, Code = "CS-201", Title = "ASP.NET Core", Capacity = 25 },
            new Course { Id = 3, Code = "CS-301", Title = "TypeScript Essentials", Capacity = 20 }
        };
        foreach (var c in seeds) _store[c.Code] = c;
    }

    public Task<IReadOnlyList<Course>> GetAllAsync()
    {
        IReadOnlyList<Course> all = _store.Values.ToList();
        return Task.FromResult(all);
    }

    public Task<Course?> GetByIdAsync(string id)
    {
        _store.TryGetValue(id, out var course);
        if (course is null)
            _logger.LogWarning("Course {CourseId} not found", id);
        return Task.FromResult(course);
    }

    public Task<Course> CreateAsync(Course course)
    {
        _store[course.Code] = course;
        _logger.LogInformation("Created course {CourseId} {CourseTitle}",
            course.Id, course.Title);
        return Task.FromResult(course);
    }

    public Task<bool> DeleteAsync(string id)
    {
        var removed = _store.Remove(id);
        if (removed)
            _logger.LogInformation("Deleted course {CourseId}", id);
        else
            _logger.LogWarning("Delete failed course {CourseId} not found", id);
        return Task.FromResult(removed);
    }
}
