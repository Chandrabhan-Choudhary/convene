using Convene.Application.DTOs;

namespace Convene.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task UpdateProfileAsync(string userId, UpdateProfileRequest request);
    Task ResetPasswordAsync(string userId, ResetPasswordRequest request);
}