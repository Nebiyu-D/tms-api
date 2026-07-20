namespace tms_api.Dtos;

public record StudentResponseDto
(
    int Id,
    string RegistrationNumber,
    string Name, 
    int Age,
    decimal GPA,
    bool IsActive,
    bool IsDeleted,
    int StudentCount
);


