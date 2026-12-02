using tms_api.Dtos;
using tms_api.Entities;

namespace tms_api.Services;
public interface IStudentService
{
    Task<IReadOnlyList<Student>> GetAllAsync();
    Task<Student?> GetByIdAsync(string id);
    Task<Student> CreateAsync(Student student);
    Task<bool> DeleteAsync(string id);
    
    // Added signature to the interface contract for Exercise 3
    Task<List<Student>> GetPagedStudentAsync(int pageNumber, int pageSize = 20, CancellationToken cancellationToken = default);
}