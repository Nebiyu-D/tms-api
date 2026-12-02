using Microsoft.Extensions.DependencyInjection;

public class EnrollmentWorker(IServiceScopeFactory scopeFactory)
{
    public void ProcessBatch()
    {
        // Create an explicit short-lived runtime scope
        using var scope = scopeFactory.CreateScope();
        
        // Resolve the scoped service safely from the scope provider
        var svc = scope.ServiceProvider.GetRequiredService<IEnrollmentService>();
        
        // Execute batch processing tasks safely here...
    }
}