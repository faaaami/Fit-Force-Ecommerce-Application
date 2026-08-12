using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplementStore.Application.Common.Responses;
using SupplementStore.Application.DTOs.Categories;
using SupplementStore.Application.Interfaces.Services;

namespace SupplementStore.API.Controllers;

[ApiController]
[Route("api/admin/categories")]
[Authorize(Roles = "Admin,SuperAdmin")]
public class AdminCategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public AdminCategoryController(
        ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories =
            await _categoryService.GetAllCategoriesAsync();

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Categories fetched successfully",
            Data = categories
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var category =
            await _categoryService.GetCategoryByIdAsync(id);

        if (category == null)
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
            Data = category
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateCategoryRequest request)
    {
        var result =
            await _categoryService.CreateCategoryAsync(request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Category created successfully",
            Data = result
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        Guid id,
        CreateCategoryRequest request)
    {
        await _categoryService.UpdateCategoryAsync(
            id,
            request);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Category updated successfully",
            Data = null
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _categoryService.DeleteCategoryAsync(id);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Category deleted successfully",
            Data = null
        });
    }
}