using Microsoft.AspNetCore.Mvc;
using MiniInventory.API.DTOs.Categories;
using MiniInventory.API.DTOs.Products;
using MiniInventory.API.Interfaces;
using MiniInventory.API.Models;
using Microsoft.AspNetCore.Authorization;

namespace MiniInventory.API.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoriesController(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
    {
        var categories = await _categoryRepository.GetAllAsync();
        var result = categories.Select(c => new CategoryDto
        {
            CategoryId = c.CategoryId,
            Name = c.Name,
            Description = c.Description,
            CreatedAt = c.CreatedAt
        });

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category is null)
            return NotFound(new { message = "Category not found." });

        return Ok(new CategoryDto
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Description = category.Description,
            CreatedAt = category.CreatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CreateUpdateCategoryDto dto)
    {
        if (await _categoryRepository.NameExistsAsync(dto.Name.Trim()))
            return Conflict(new { message = "Category name already exists." });

        var category = new Category
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim()
        };

        var created = await _categoryRepository.CreateAsync(category);

        var result = new CategoryDto
        {
            CategoryId = created.CategoryId,
            Name = created.Name,
            Description = created.Description,
            CreatedAt = created.CreatedAt
        };

        return CreatedAtAction(nameof(GetById), new { id = result.CategoryId }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateUpdateCategoryDto dto)
    {
        if (!await _categoryRepository.ExistsAsync(id))
            return NotFound(new { message = "Category not found." });

        if (await _categoryRepository.NameExistsAsync(dto.Name.Trim(), id))
            return Conflict(new { message = "Category name already exists." });

        var updated = await _categoryRepository.UpdateAsync(new Category
        {
            CategoryId = id,
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim()
        });

        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _categoryRepository.DeleteAsync(id);
            return deleted ? NoContent() : NotFound(new { message = "Category not found." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:int}/products")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts(int id)
    {
        if (!await _categoryRepository.ExistsAsync(id))
            return NotFound(new { message = "Category not found." });

        var products = await _categoryRepository.GetProductsByCategoryIdAsync(id);
        var result = products.Select(p => new ProductDto
        {
            ProductId = p.ProductId,
            Code = p.Code,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            LowStockThreshold = p.LowStockThreshold,
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.Name ?? string.Empty,
            CreatedAt = p.CreatedAt
        });

        return Ok(result);
    }
}