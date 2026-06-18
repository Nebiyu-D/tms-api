using Scalar.AspNetCore; 
var builder = WebApplication.CreateBuilder(args);

// Validate scopes at startup — catches captive dependency bugs immediately
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateScopes = true;
    options.ValidateOnBuild = true;
});
//services
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails(); 

// Exercise 2: DI Lifetimes
builder.Services.AddSingleton<EnrollmentWorker>();
builder.Services.AddSingleton<IEnrollmentService, EnrollmentService>();

builder.Services.AddSingleton<IStudentService, StudentService>();
builder.Services.AddSingleton<ICourseService, CourseService>();
// Exercise 3: Options Pattern — validates at startup, not at first request
builder.Services.AddOptions<PaymentOptions>()
    .BindConfiguration("Payments")
    .ValidateDataAnnotations()
    .ValidateOnStart();

    
// Authentication/Authorization from Session 1
builder.Services.AddAuthentication("Training")
    .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions,
        TrainingAuthHandler>("Training", null);
builder.Services.AddAuthorization();

var app = builder.Build();

// Middleware — order matters
app.UseMiddleware<RequestLoggingMiddleware>();

// Exercise 7: environment toggle
if (app.Environment.IsDevelopment())
{
    // Dev only — interactive API explorer
    app.MapOpenApi();
    app.MapScalarApiReference();
}


app.UseExceptionHandler();

app.UseStatusCodePages();
app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Session 1 endpoint
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101",
    studentId = "S-001",
    letterGrade = "A"
}))
.RequireAuthorization();

// Exercise 6: error test route
app.MapGet("/api/error", () =>
{
    throw new TmsDatabaseException("Simulated database failure for ProblemDetails testing");
});

// Exercise 5: wire up controllers
app.MapControllers();

// Exercise 2: test the worker
app.MapGet("/api/enrollments/worker-smoke", (EnrollmentWorker worker) =>
{
    worker.ProcessBatch();
    return Results.Ok("batch processed");
});
app.Run();