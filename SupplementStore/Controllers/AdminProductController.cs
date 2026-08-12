using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Products;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/admin/products")]
[Authorize(Roles = "Admin,SuperAdmin")]
public class AdminProductController : ControllerBase
{
    private readonly IProductService _productService;

    public AdminProductController(
        IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _productService.GetAllAsync();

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
        var product = await _productService.GetByIdAsync(id);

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

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateProductRequest request)
    {
        var result =
            await _productService.CreateAsync(request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Product created successfully",
            Data = result
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateProductRequest request)
    {
        await _productService.UpdateAsync(id, request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Product updated successfully",
            Data = null
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _productService.DeleteAsync(id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Product deleted successfully",
            Data = null
        });
    }

    [HttpGet("deleted")]
    public async Task<IActionResult> GetDeletedProducts()
    {
        var products =
            await _productService.GetDeletedAsync();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Deleted products fetched successfully",
            Data = products
        });
    }

    [HttpPut("restore/{id}")]
    public async Task<IActionResult> Restore(Guid id)
    {
        await _productService.RestoreAsync(id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Product restored successfully",
            Data = null
        });
    }

    [HttpPut("{id}/featured")]
    public async Task<IActionResult> ToggleFeatured(
    Guid id,
    [FromQuery] bool isFeatured)
    {
        await _productService.ToggleFeaturedAsync(id, isFeatured);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = isFeatured
                ? "Product added to featured"
                : "Product removed from featured",
            Data = null
        });
    }
}