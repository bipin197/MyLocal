using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;
using ProductService.Services;

namespace ProductService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IProductService productService, ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    [HttpPost("shop/{shopId}")]
    [Authorize]
    public async Task<IActionResult> CreateProduct(Guid shopId, [FromBody] CreateProductRequest request)
    {
        try
        {
            var product = await _productService.CreateProductAsync(shopId, request);
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating product: {ex.Message}");
            return StatusCode(500, new { message = "Error creating product" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProduct(Guid id)
    {
        try
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound(new { message = "Product not found" });

            return Ok(product);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting product: {ex.Message}");
            return StatusCode(500, new { message = "Error getting product" });
        }
    }

    [HttpGet("shop/{shopId}")]
    public async Task<IActionResult> GetProductsByShop(Guid shopId)
    {
        try
        {
            var products = await _productService.GetProductsByShopAsync(shopId);
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting products: {ex.Message}");
            return StatusCode(500, new { message = "Error getting products" });
        }
    }

    [HttpPost("shop/{shopId}/search")]
    public async Task<IActionResult> SearchProducts(Guid shopId, [FromBody] ProductSearchRequest request)
    {
        try
        {
            var products = await _productService.SearchProductsAsync(shopId, request);
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error searching products: {ex.Message}");
            return StatusCode(500, new { message = "Error searching products" });
        }
    }

    [HttpGet("shop/{shopId}/category/{category}")]
    public async Task<IActionResult> GetProductsByCategory(Guid shopId, string category)
    {
        try
        {
            var products = await _productService.GetProductsByShopAndCategoryAsync(shopId, category);
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting products by category: {ex.Message}");
            return StatusCode(500, new { message = "Error getting products" });
        }
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] UpdateProductRequest request)
    {
        try
        {
            var product = await _productService.UpdateProductAsync(id, request);
            return Ok(product);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating product: {ex.Message}");
            return StatusCode(500, new { message = "Error updating product" });
        }
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteProduct(Guid id)
    {
        try
        {
            var result = await _productService.DeleteProductAsync(id);
            if (!result)
                return NotFound(new { message = "Product not found" });

            return Ok(new { message = "Product deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting product: {ex.Message}");
            return StatusCode(500, new { message = "Error deleting product" });
        }
    }
}
