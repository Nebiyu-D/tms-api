using tms_api.Dtos;

namespace tms_api.Services;
 
 public interface IEnrollmentService
{
    Task<EnrollmentResponseDto?>GetByIdAsync(int CourseId,int id, CancellationToken ct);
    Task<EnrollmentResponseDto>CreateAsync(int CourseId, EnrollStudentRequest request, CancellationToken ct); 
    Task<IReadOnlyList<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct);  
}