using TmsApi.Application.DTOs;

namespace TmsApi.Application.Interfaces;

public interface IAssessmentService
{
    Task<IReadOnlyList<AssessmentResponseDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<AssessmentResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<AssessmentResponseDto?> CreateAsync(CreateAssessmentRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, UpdateAssessmentRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}