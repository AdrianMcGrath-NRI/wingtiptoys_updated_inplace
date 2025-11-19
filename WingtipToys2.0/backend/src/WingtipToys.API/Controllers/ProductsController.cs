using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WingtipToys.Core.DTOs;
using WingtipToys.Core.Entities;
using WingtipToys.Core.Interfaces;

namespace WingtipToys.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(
        [FromQuery] int? categoryId,
        [FromQuery] string? search,
        [FromQuery] bool? featured)
    {
        IEnumerable<Product> products;

        if (featured.HasValue && featured.Value)
        {
            products = await _unitOfWork.Products.GetFeaturedProductsAsync();
        }
        else if (categoryId.HasValue)
        {
            products = await _unitOfWork.Products.GetProductsByCategoryAsync(categoryId.Value);
        }
        else if (!string.IsNullOrWhiteSpace(search))
        {
            products = await _unitOfWork.Products.SearchProductsAsync(search);
        }
        else
        {
            products = await _unitOfWork.Products.GetAllAsync();
        }

        var productDtos = products.Select(p => MapToDto(p));
        return Ok(productDtos);
    }

    // GET: api/products/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return Ok(MapToDto(product));
    }

    // POST: api/products
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto productDto)
    {
        var product = new Product
        {
            ProductName = productDto.ProductName,
            Description = productDto.Description,
            ImagePath = productDto.ImagePath,
            UnitPrice = productDto.UnitPrice,
            CategoryID = productDto.CategoryID
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.ProductID }, MapToDto(product));
    }

    // PUT: api/products/5
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto productDto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        product.ProductName = productDto.ProductName;
        product.Description = productDto.Description;
        product.ImagePath = productDto.ImagePath;
        product.UnitPrice = productDto.UnitPrice;
        product.CategoryID = productDto.CategoryID;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/products/5
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        _unitOfWork.Products.Remove(product);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }

    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            ProductID = product.ProductID,
            ProductName = product.ProductName,
            Description = product.Description,
            ImagePath = product.ImagePath,
            UnitPrice = product.UnitPrice,
            CategoryID = product.CategoryID,
            CategoryName = product.Category?.CategoryName
        };
    }
}
