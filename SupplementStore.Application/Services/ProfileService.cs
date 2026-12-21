using SupplementStore.Application.DTOs.Profile;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Application.Common.Exceptions;

namespace SupplementStore.Application.Services;

public class ProfileService : IProfileService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public ProfileService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<ProfileResponse> GetProfileAsync(Guid userId)
    {
        var user =
            await _userRepository.GetByIdAsync(userId);

        if (user == null)
            throw new Exception("User not found");

        return new ProfileResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role,
            IsBlocked = user.IsBlocked
        };
    }

    public async Task UpdateProfileAsync(
        Guid userId,
        UpdateProfileRequest request)
    {
        var user =
            await _userRepository.GetByIdAsync(userId);

        if (user == null)
            throw new Exception("User not found");

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;

        await _userRepository.SaveChangesAsync();
    }

    public async Task ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequest request)
    {
        var user =
            await _userRepository.GetByIdAsync(userId);

        if (user == null)
            throw new Exception("User not found");

        var isValid =
            _passwordHasher.VerifyPassword(
                request.CurrentPassword,
                user.PasswordHash);

        if (!isValid)
            throw new BadRequestException("Current password is incorrect");

        user.PasswordHash =
            _passwordHasher.HashPassword(
                request.NewPassword);

        await _userRepository.SaveChangesAsync();
    }
}