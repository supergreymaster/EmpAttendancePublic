namespace EmpAttendance.Auth.Contracts;

public record RegisterRequest(string UserName, string Password, string? DisplayName);
public record LoginRequest(string UserName, string Password);
public record RefreshRequest(string RefreshToken);
public record AuthResponse(string AccessToken, DateTime AccessExpiresAt, string RefreshToken, DateTime RefreshExpiresAt);