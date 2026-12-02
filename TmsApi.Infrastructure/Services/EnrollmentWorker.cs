using Microsoft.Extensions.DependencyInjection;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Application.Interfaces;

//namespace TmsApi.Infrastructure.Persistence;
public class EnrollmentWorker
{
    // IServiceScopeFactory — the correct way for a singleton to use a scoped service
    private readonly IServiceScopeFactory _scopeFactory;

    public EnrollmentWorker(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public void ProcessBatch()
    {
        // Create a short-lived scope — gets its own scoped services
        using var scope = _scopeFactory.CreateScope();

        // Resolve the scoped service from THIS scope, not the root
        var svc = scope.ServiceProvider.GetRequiredService<IEnrollmentService>();

        // Use the service — scope disposes when 'using' block ends
        Console.WriteLine("EnrollmentWorker: processing batch...");
    }
}