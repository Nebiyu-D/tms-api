namespace TmsApi.Application.DTOs;

public record LoginRequest(
    string UserName,
    string Password
);
