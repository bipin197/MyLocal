using ProductService.Data;
using ProductService.Models;
using Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ProductService.Services;

public interface IProductService
{
    Task<ProductDto> CreateProductAsync(Guid shopId, CreateProductRequest request);
    Task<ProductDto?> GetProductByIdAsync(Guid productId);
    Task<List<ProductDto>> GetProductsByShopAsync(Guid shopId);
    Task<List<ProductDto>> SearchProductsAsync(Guid shopId, ProductSearchRequest request);
    Task<ProductDto> UpdateProductAsync(Guid productId, UpdateProductRequest request);
    Task<bool> DeleteProductAsync(Guid productId);
    Task<List<ProductDto>> GetProductsByShopAndCategoryAsync(Guid shopId, string category);
}

public class ProductServiceImpl : IProductService
{
    private readonly ProductDbContext _dbContext;
    private readonly ILogger<ProductServiceImpl> _logger;

    public ProductServiceImpl(ProductDbContext dbContext, ILogger<ProductServiceImpl> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<ProductDto> CreateProductAsync(Guid shopId, CreateProductRequest request)
    {
        try
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                ShopId = shopId,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Stock = request.Stock,
                Category = request.Category,
                ImageUrl = request.ImageUrl,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Products.Add(product);
            await _dbContext.SaveChangesAsync();

            return MapToDto(product);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating product: {ex.Message}");
            throw;
        }
    }

    public async Task<ProductDto?> GetProductByIdAsync(Guid productId)
    {
        try
        {
            var product = await _dbContext.Products.FindAsync(productId);
            return product == null ? null : MapToDto(product);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting product: {ex.Message}");
            throw;
        }
    }

    public async Task<List<ProductDto>> GetProductsByShopAsync(Guid shopId)
    {
        try
        {
            var products = await _dbContext.Products
                .Where(p => p.ShopId == shopId)
                .ToListAsync();

            return products.Select(MapToDto).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting products by shop: {ex.Message}");
            throw;
        }
    }

    public async Task<List<ProductDto>> SearchProductsAsync(Guid shopId, ProductSearchRequest request)
    {
        try
        {
            var query = _dbContext.Products.Where(p => p.ShopId == shopId);

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                query = query.Where(p => p.Name.Contains(request.SearchTerm) || 
                                        p.Description.Contains(request.SearchTerm));
            }

            if (!string.IsNullOrWhiteSpace(request.Category))
            {
                query = query.Where(p => p.Category == request.Category);
            }

            if (request.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= request.MinPrice);
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= request.MaxPrice);
            }

            var products = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return products.Select(MapToDto).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error searching products: {ex.Message}");
            throw;
        }
    }

    public async Task<ProductDto> UpdateProductAsync(Guid productId, UpdateProductRequest request)
    {
        try
        {
            var product = await _dbContext.Products.FindAsync(productId);
            if (product == null)
                throw new Exception("Product not found");

            if (!string.IsNullOrWhiteSpace(request.Name))
                product.Name = request.Name;
            if (!string.IsNullOrWhiteSpace(request.Description))
                product.Description = request.Description;
            if (request.Price.HasValue)
                product.Price = request.Price.Value;
            if (request.Stock.HasValue)
                product.Stock = request.Stock.Value;
            if (!string.IsNullOrWhiteSpace(request.Category))
                product.Category = request.Category;
            if (!string.IsNullOrWhiteSpace(request.ImageUrl))
                product.ImageUrl = request.ImageUrl;

            product.UpdatedAt = DateTime.UtcNow;

            _dbContext.Products.Update(product);
            await _dbContext.SaveChangesAsync();

            return MapToDto(product);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating product: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> DeleteProductAsync(Guid productId)
    {
        try
        {
            var product = await _dbContext.Products.FindAsync(productId);
            if (product == null)
                return false;

            _dbContext.Products.Remove(product);
            await _dbContext.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting product: {ex.Message}");
            throw;
        }
    }

    public async Task<List<ProductDto>> GetProductsByShopAndCategoryAsync(Guid shopId, string category)
    {
        try
        {
            var products = await _dbContext.Products
                .Where(p => p.ShopId == shopId && p.Category == category)
                .ToListAsync();

            return products.Select(MapToDto).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting products by category: {ex.Message}");
            throw;
        }
    }

    private ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            ShopId = product.ShopId,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            Category = product.Category,
            ImageUrl = product.ImageUrl,
            CreatedAt = product.CreatedAt
        };
    }
}
