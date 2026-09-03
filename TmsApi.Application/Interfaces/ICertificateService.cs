using TmsApi.Application.DTOs;

namespace TmsApi.Application.Interfaces;

public interface ICertificateService
{
    Task<IReadOnlyList<CertificateResponseDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<CertificateResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<CertificateResponseDto?> CreateAsync(CreateCertificateRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, UpdateCertificateRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}