using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(
        ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result =
            await _categoryService.GetAllCategoriesAsync();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Categories fetched successfully",
            Data = result
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result =
            await _categoryService.GetCategoryByIdAsync(id);

        if (result == null)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Category not found",
                Data = null
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Category fetched successfully",
            Data = result
        });
    }
}