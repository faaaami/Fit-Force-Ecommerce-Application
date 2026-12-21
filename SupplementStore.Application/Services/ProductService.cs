using SupplementStore.Application.Common.Exceptions;
using SupplementStore.Application.DTOs.Products;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;

namespace SupplementStore.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    // CREATE
    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            CategoryId = request.CategoryId,
            ImageUrl = request.ImageUrl,
            IsFeatured = request.IsFeatured
        };

        await _productRepository.AddAsync(product);
        await _productRepository.SaveChangesAsync();

        var created = await _productRepository.GetByIdAsync(product.Id);

        return Map(created!);
    }

    // GET ALL
    public async Task<List<ProductResponse>> GetAllAsync(string? search = null)
    {
        List<Product> products;

        if (!string.IsNullOrWhiteSpace(search))
        {
            products = await _productRepository.SearchAsync(search);

            // if nothing found -> return all products
            if (!products.Any())
            {
                products = await _productRepository.GetAllAsync();
            }
        }
        else
        {
            products = await _productRepository.GetAllAsync();
        }

        return products.Select(Map).ToList();
    }

    // GET BY ID
    public async Task<ProductResponse?> GetByIdAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        return product == null ? null : Map(product);
    }

    // FEATURED
    public async Task<List<ProductResponse>> GetFeaturedProducts()
    {
        var products = await _productRepository.GetFeaturedProductsAsync();

        return products.Select(Map).ToList();
    }

    // PAGED
    public async Task<List<ProductResponse>> GetPagedAsync(int page, int pageSize)
    {
        var products = await _productRepository.GetPagedAsync(page, pageSize);

        return products.Select(Map).ToList();
    }

    // SEARCH
    public async Task<List<ProductResponse>> SearchAsync(string keyword)
    {
        var products = await _productRepository.SearchAsync(keyword);

        if (!products.Any())
        {
            products = await _productRepository.GetAllAsync();
        }

        return products.Select(Map).ToList();
    }

    // DELETE (SOFT DELETE)
    public async Task DeleteAsync(Guid id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            throw new NotFoundException("Product not found");

        await _productRepository.DeleteAsync(product);
        await _productRepository.SaveChangesAsync();
    }

    // UPDATE
    public async Task UpdateAsync(Guid id, UpdateProductRequest request)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            throw new NotFoundException("Product not found");

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.CategoryId = request.CategoryId;
        product.ImageUrl = request.ImageUrl;

        product.IsFeatured = request.IsFeatured;

        _productRepository.Update(product);

        await _productRepository.SaveChangesAsync();
    }

    // RESTORE
    public async Task RestoreAsync(Guid id)
    {
        var product = await _productRepository.GetByIdIncludingDeletedAsync(id);

        if (product == null)
            throw new NotFoundException("Product not found");

        await _productRepository.RestoreAsync(product);
        await _productRepository.SaveChangesAsync();
    }

    // DELETED
    public async Task<List<ProductResponse>> GetDeletedAsync()
    {
        var products = await _productRepository.GetDeletedAsync();

        return products.Select(Map).ToList();
    }

    // CATEGORY
    public async Task<List<ProductResponse>> GetByCategoryIdAsync(Guid categoryId)
    {
        var products = await _productRepository.GetAllAsync();

        return products
            .Where(p => p.CategoryId == categoryId)
            .Select(Map)
            .ToList();
    }

    public async Task ToggleFeaturedAsync(Guid id, bool isFeatured)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product == null)
            throw new NotFoundException("Product not found");

        product.IsFeatured = isFeatured;

        _productRepository.Update(product);

        await _productRepository.SaveChangesAsync();
    }

    // MAPPER
    private static ProductResponse Map(Product p)
    {
        return new ProductResponse
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.Name ?? "",
            ImageUrl = p.ImageUrl,
            IsFeatured = p.IsFeatured,
            AverageRating = p.AverageRating,
            ReviewCount = p.ReviewCount
        };
    }
}