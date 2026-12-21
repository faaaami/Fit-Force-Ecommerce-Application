using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SupplementStore.Application.Common.Exceptions;
using SupplementStore.Application.DTOs.Auth;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly string _resetPasswordUrl;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IJwtService jwtService,
        IPasswordHasher passwordHasher,
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
        _scopeFactory = scopeFactory;
        _logger = logger;
        _resetPasswordUrl =
            configuration["Frontend:ResetPasswordUrl"]
            ?? "http://localhost:5173/reset-password";
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName))
            throw new BadRequestException("First name is required.");

        if (request.FirstName.Trim().Length < 2)
            throw new BadRequestException("First name must be at least 2 characters.");

        if (string.IsNullOrWhiteSpace(request.LastName))
            throw new BadRequestException("Last name is required.");

        if (request.LastName.Trim().Length < 2)
            throw new BadRequestException("Last name must be at least 2 characters.");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new BadRequestException("Email is required.");

        request.Email = request.Email.Trim().ToLower();

        if (!Regex.IsMatch(
            request.Email,
            @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$"))
        {
            throw new BadRequestException("Invalid email format.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new BadRequestException("Password is required.");

        if (request.Password.Length < 8)
            throw new BadRequestException("Password must be at least 8 characters.");

        if (!Regex.IsMatch(request.Password, "[A-Z]"))
            throw new BadRequestException("Password must contain uppercase letter.");

        if (!Regex.IsMatch(request.Password, "[a-z]"))
            throw new BadRequestException("Password must contain lowercase letter.");

        if (!Regex.IsMatch(request.Password, "[0-9]"))
            throw new BadRequestException("Password must contain a number.");

        if (!Regex.IsMatch(request.Password, @"[^a-zA-Z0-9]"))
            throw new BadRequestException("Password must contain a special character.");

        var existingUser =
            await _userRepository.GetByEmailAsync(request.Email);

        if (existingUser is not null)
            throw new BadRequestException("Email already exists.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        var accessToken =
            _jwtService.GenerateAccessToken(user);

        var refreshTokenValue =
            _jwtService.GenerateRefreshToken();

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = refreshTokenValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddMonths(7),
            IsRevoked = false
        };

        await _refreshTokenRepository.AddAsync(refreshToken);
        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResult
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            Email = user.Email,
            Role = user.Role
        };
    }

    public async Task<AuthResult> LoginAsync(LoginRequest request)
    {
        var user =
            await _userRepository.GetByEmailAsync(
                request.Email.Trim().ToLower());

        if (user is null)
            throw new UnauthorizedException(
                "Invalid email or password.");

        if (user.IsBlocked)
            throw new UnauthorizedException(
                "Your account has been blocked.");

        var isValid =
            _passwordHasher.VerifyPassword(
                request.Password,
                user.PasswordHash);

        if (!isValid)
            throw new UnauthorizedException(
                "Invalid email or password.");

        var accessToken =
            _jwtService.GenerateAccessToken(user);

        var refreshTokenValue =
            _jwtService.GenerateRefreshToken();

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = refreshTokenValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddMonths(7),
            IsRevoked = false
        };

        await _refreshTokenRepository.AddAsync(refreshToken);
        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResult
        {
            Id = user.Id,
            FirstName = user.FirstName,
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            Email = user.Email,
            Role = user.Role,

        };
    }

    public async Task ForgotPasswordAsync(
        ForgotPasswordRequest request)
    {
        var user =
            await _userRepository.GetByEmailAsync(
                request.Email.Trim().ToLower());

        if (user == null)
            return;

        // Send a random token by email; store only its SHA-256 hash
        var rawToken =
            Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

        user.ResetPasswordToken = HashResetToken(rawToken);

        user.ResetPasswordExpiry =
            DateTime.UtcNow.AddMinutes(30);

        await _userRepository.SaveChangesAsync();

        var resetLink =
            $"{_resetPasswordUrl}?token={rawToken}";

        var toEmail = user.Email;
        var body = $@"
            <h2>Password Reset</h2>
            <p>Click below link to reset your password:</p>
            <a href='{resetLink}'>Reset Password</a>
            <p>This link expires in 30 minutes.</p>
            ";

        // Send in the background so the response time does not depend on
        // whether the account exists. The task gets its own DI scope, since
        // the request scope ends when the response is sent.
        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var emailService =
                    scope.ServiceProvider.GetRequiredService<IEmailService>();

                await emailService.SendEmailAsync(
                    toEmail, "Reset Password", body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send password reset email");
            }
        });
    }
    public async Task<AuthResult?> RefreshTokenAsync(
    string refreshToken)
    {
        var storedToken =
            await _refreshTokenRepository
                .GetByTokenAsync(refreshToken);

        if (storedToken == null)
            return null;

        if (storedToken.IsRevoked)
            return null;

        if (storedToken.ExpiresAt < DateTime.UtcNow)
            return null;

        var user =
            await _userRepository.GetByIdAsync(
                storedToken.UserId);

        if (user == null)
            return null;

        storedToken.IsRevoked = true;

        var newAccessToken =
            _jwtService.GenerateAccessToken(user);

        var newRefreshTokenValue =
            _jwtService.GenerateRefreshToken();

        var newRefreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = newRefreshTokenValue,
            UserId = user.Id,
            ExpiresAt = DateTime.UtcNow.AddMonths(7),
            IsRevoked = false
        };

        await _refreshTokenRepository.AddAsync(
            newRefreshToken);

        await _refreshTokenRepository.SaveChangesAsync();

        return new AuthResult
        {
            Id = user.Id,
            FirstName = user.FirstName,
            Email = user.Email,
            Role = user.Role,
            AccessToken = newAccessToken,
            RefreshToken = newRefreshTokenValue
        };
    }

    private static string HashResetToken(string token)
    {
        return Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }

    public async Task ResetPasswordAsync(
        ResetPasswordRequest request)
    {
        var user =
            await _userRepository.GetByResetTokenAsync(
                HashResetToken(request.Token));

        if (user == null)
            throw new BadRequestException(
                "Invalid token.");

        if (user.ResetPasswordExpiry == null ||
            user.ResetPasswordExpiry < DateTime.UtcNow)
        {
            throw new BadRequestException(
                "Token expired.");
        }

        user.PasswordHash =
            _passwordHasher.HashPassword(
                request.NewPassword);

        user.ResetPasswordToken = null;
        user.ResetPasswordExpiry = null;

        await _userRepository.SaveChangesAsync();
    }
}