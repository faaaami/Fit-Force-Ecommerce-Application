using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Profile;
using SupplementStore.Application.Interfaces.Services;
using System.Security.Claims;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(
        IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var userId = GetUserId();

        var profile =
            await _profileService.GetProfileAsync(userId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Profile retrieved successfully",
            Data = profile
        });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile(
        UpdateProfileRequest request)
    {
        var userId = GetUserId();

        await _profileService.UpdateProfileAsync(
            userId,
            request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Profile updated successfully",
            Data = null
        });
    }

    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordRequest request)
    {
        var userId = GetUserId();

        await _profileService.ChangePasswordAsync(
            userId,
            request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Password changed successfully",
            Data = null
        });
    }

    private Guid GetUserId()
    {
        var userId =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        return Guid.Parse(userId!);
    }
}