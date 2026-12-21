using SupplementStore.Application.DTOs.Auth;

namespace SupplementStore.Application.Interface.Service;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(RegisterRequest request);

    Task<AuthResult> LoginAsync(LoginRequest request);

    Task<AuthResult?> RefreshTokenAsync(string refreshToken);

    Task ForgotPasswordAsync(
        ForgotPasswordRequest request);

    Task ResetPasswordAsync(
        ResetPasswordRequest request);
}