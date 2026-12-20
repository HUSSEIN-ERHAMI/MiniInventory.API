using System.ComponentModel.DataAnnotations;

namespace MiniInventory.API.DTOs.Inventory;

public class StockMovementDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Valid ProductId is required.")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
    public int Quantity { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }
}