/*using Microsoft.AspNetCore.Authentication;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();



var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
 
  //////////////////////////////////////////////////////////////////////////////////   */


using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<EnrollmentWorker>();
builder.Services.AddScoped<IEnrollmentService, EnrollmentService>();

builder.Host.UseDefaultServiceProvider(options =>
{
options.ValidateScopes = true;
options.ValidateOnBuild = true;
});

// 1. SERVICES REGISTRATION
builder.Services.AddControllers(); // Required for your template

// Register our training auth scheme
builder.Services.AddAuthentication("Training")
    .AddScheme<AuthenticationSchemeOptions, TrainingAuthHandler>("Training", null);
builder.Services.AddAuthorization();

var app = builder.Build();

// 2. MIDDLEWARE PIPELINE
app.UseMiddleware<RequestLoggingMiddleware>();

// 2. Error handling and system standard middleware
app.UseExceptionHandler("/error"); // Wire slot early for future ProblemDetails
app.UseHttpsRedirection();
app.UseRouting();


// Authentication & Authorization MUST come before Endpoints/Mapping
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers(); // Maps controller routes if any

// 3. SECURED ENDPOINT
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101",
    studentId = "S-001",
    letterGrade = "A"
})).RequireAuthorization(); // Ensures anonymous callers are blocked

app.Run();

// M4 session 2 


app.MapGet("/api/enrollments/worker-smoke", (EnrollmentWorker worker) =>
{
worker.ProcessBatch();
return Results.Ok("processed");
});


builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")
    .ValidateDataAnnotations()
    .ValidateOnStart();
