using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Auth;
using SupplementStore.Application.Interfaces.Services;
using System.Security.Claims;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);

        SetRefreshTokenCookie(result.RefreshToken);

        return Ok(new ApiResponse<AuthResponse>
        {
            Success = true,
            Message = "Registration successful",
            Data = new AuthResponse
            {
                AccessToken = result.AccessToken,
                Email = result.Email,
                Role = result.Role
            }
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        Response.Cookies.Delete("refreshToken");

        SetRefreshTokenCookie(result.RefreshToken);

        return Ok(new ApiResponse<AuthResponse>
        {
            Success = true,
            Message = "Login successful",
            Data = new AuthResponse
            {
                Id = result.Id,
                Name = result.FirstName,
                AccessToken = result.AccessToken,
                Email = result.Email,
                Role = result.Role
            }
        });
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken()
    {
        var refreshToken = Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
        {
            return Unauthorized(new ApiResponse<object>
            {
                Success = false,
                Message = "Refresh token missing"
            });
        }

        var result =
            await _authService.RefreshTokenAsync(refreshToken);

        if (result == null)
        {
            return Unauthorized(new ApiResponse<object>
            {
                Success = false,
                Message = "Invalid refresh token"
            });
        }

        SetRefreshTokenCookie(result.RefreshToken);

        return Ok(new ApiResponse<AuthResponse>
        {
            Success = true,
            Message = "Token refreshed",
            Data = new AuthResponse
            {
                Id = result.Id,
                Name = result.FirstName,
                Email = result.Email,
                Role = result.Role,
                AccessToken = result.AccessToken
            }
        });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordRequest request)
    { 
        await _authService.ForgotPasswordAsync(request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Password reset token generated",
            Data = null
        });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordRequest request)
    {
        await _authService.ResetPasswordAsync(request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Password reset successful",
            Data = null
        });
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "User retrieved successfully",
            Data = new
            {
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                Email = User.FindFirstValue(ClaimTypes.Email),
                Role = User.FindFirstValue(ClaimTypes.Role)
            }
        });
    }

    private void SetRefreshTokenCookie(string refreshToken)
    {
        Response.Cookies.Append(
            "refreshToken",
            refreshToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(7)
            });
    }
}