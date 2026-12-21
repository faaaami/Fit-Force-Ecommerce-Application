using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Addresses;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AddressController : ControllerBase
{
    private readonly IAddressService _addressService;

    public AddressController(
        IAddressService addressService)
    {
        _addressService = addressService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateAddressRequest request)
    {
        var userId = Guid.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        await _addressService.CreateAsync(
            userId,
            request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Address created successfully",
            Data = null
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = Guid.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var result =
            await _addressService.GetAllAsync(userId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Addresses fetched successfully",
            Data = result
        });
    }

    [HttpDelete("{addressId}")]
    public async Task<IActionResult> Delete(
        Guid addressId)
    {
        await _addressService.DeleteAsync(
            Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value),
            addressId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Address deleted successfully",
            Data = null
        });
    }
}