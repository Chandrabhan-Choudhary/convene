namespace Convene.Application.DTOs;

public record RegisterRequest(string FullName, string Email, string Password, string Role = "Participant");
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string UserId, string FullName, string Email, string Role);
public record UpdateProfileRequest(string FullName);
public record ResetPasswordRequest(string CurrentPassword, string NewPassword);