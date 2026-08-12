using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _service;

    public ProductController(
        IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search)
    {
        var products =
            await _service.GetAllAsync(search);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Products fetched successfully",
            Data = products
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var product =
            await _service.GetByIdAsync(id);

        if (product == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Product not found",
                Data = null
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Product fetched successfully",
            Data = product
        });
    }

    [HttpGet("category/{categoryId}")]
    public async Task<IActionResult> GetByCategory(
        Guid categoryId)
    {
        var products =
            await _service.GetByCategoryIdAsync(
                categoryId);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Category products fetched successfully",
            Data = products
        });
    }

    [HttpGet("paged")]
    public async Task<IActionResult> GetPaged(
        int page = 1,
        int pageSize = 10)
    {
        var products =
            await _service.GetPagedAsync(
                page,
                pageSize);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Products fetched successfully",
            Data = products
        });
    }
    [HttpGet("featured")]
    public async Task<IActionResult> GetFeatured()
    {
        var products = await _service.GetFeaturedProducts();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Featured products fetched successfully",
            Data = products
        });
    }
}