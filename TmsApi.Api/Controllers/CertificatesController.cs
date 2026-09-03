using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.DTOs;
using TmsApi.Application.Interfaces;

namespace TmsApi.Api.Controllers;

[Authorize(Roles = "Instructor,Admin")]
[ApiController]
[Route("api/certificates")]
[Tags("Certificates")]
[Produces("application/json")]
public class CertificatesController(ICertificateService certificateService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CertificateResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await certificateService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}", Name = nameof(GetCertificateById))]
    [ProducesResponseType(typeof(CertificateResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCertificateById(int id, CancellationToken cancellationToken)
    {
        var certificate = await certificateService.GetByIdAsync(id, cancellationToken);

        return certificate is null ? NotFound() : Ok(certificate);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CertificateResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        CreateCertificateRequest request,
        CancellationToken cancellationToken)
    {
        var response = await certificateService.CreateAsync(request, cancellationToken);
        if (response is null)
        {
            return NotFound("The specified student or course was not found.");
        }

        return CreatedAtAction(nameof(GetCertificateById), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        UpdateCertificateRequest request,
        CancellationToken cancellationToken)
    {
        if (!await certificateService.UpdateAsync(id, request, cancellationToken))
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!await certificateService.DeleteAsync(id, cancellationToken))
        {
            return NotFound();
        }
        return NoContent();
    }
}