using tms_api.Entities;
public interface IStudentService

{
    Task<IReadOnlyList<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(string id);
    Task<Student> CreateAsync(Student student);
    Task<bool> DeleteAsync(string id);
}

public class StudentService : IStudentService
{
    private readonly Dictionary<string, Student> _store = new();
    private readonly ILogger<StudentService> _logger;

    public StudentService(ILogger<StudentService> logger)
    {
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
}