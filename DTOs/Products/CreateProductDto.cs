using System.ComponentModel.DataAnnotations;

namespace MiniInventory.API.DTOs.Products;

public class CreateProductDto
{
    [Required(ErrorMessage = "Product code is required.")]
    [StringLength(50, MinimumLength = 2)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(150, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Initial stock cannot be negative.")]
    public int StockQuantity { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Low stock threshold cannot be negative.")]
    public int LowStockThreshold { get; set; } = 5;

    [Range(1, int.MaxValue, ErrorMessage = "Valid CategoryId is required.")]
    public int CategoryId { get; set; }
}