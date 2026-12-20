using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniInventory.API.DTOs.Inventory;
using MiniInventory.API.Interfaces;
using MiniInventory.API.Models;


namespace MiniInventory.API.Controllers;
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryRepository _inventoryRepository;

    public InventoryController(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
    }

    [HttpPost("stock-in")]
    public async Task<ActionResult<StockTransactionDto>> StockIn([FromBody] StockMovementDto dto)
    {
        try
        {
            var tx = await _inventoryRepository.StockInAsync(dto.ProductId, dto.Quantity, dto.Notes?.Trim());
            var fullTx = await _inventoryRepository.GetTransactionByIdAsync(tx.StockTransactionId) ?? tx;
            return Ok(MapToDto(fullTx));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("stock-out")]
    public async Task<ActionResult<StockTransactionDto>> StockOut([FromBody] StockMovementDto dto)
    {
        try
        {
            var tx = await _inventoryRepository.StockOutAsync(dto.ProductId, dto.Quantity, dto.Notes?.Trim());
            var fullTx = await _inventoryRepository.GetTransactionByIdAsync(tx.StockTransactionId) ?? tx;
            return Ok(MapToDto(fullTx));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("stock/{productId:int}")]
    public async Task<ActionResult<object>> GetCurrentStock(int productId)
    {
        var stock = await _inventoryRepository.GetCurrentStockAsync(productId);
        if (!stock.HasValue)
            return NotFound(new { message = "Product not found." });

        return Ok(new { productId, currentStock = stock.Value });
    }

    [HttpGet("transactions")]
    public async Task<ActionResult<IEnumerable<StockTransactionDto>>> GetAllTransactions([FromQuery] int? productId)
    {
        var transactions = await _inventoryRepository.GetAllTransactionsAsync(productId);
        return Ok(transactions.Select(MapToDto));
    }

    [HttpGet("transactions/{id:int}")]
    public async Task<ActionResult<StockTransactionDto>> GetTransactionById(int id)
    {
        var tx = await _inventoryRepository.GetTransactionByIdAsync(id);
        if (tx is null)
            return NotFound(new { message = "Transaction not found." });

        return Ok(MapToDto(tx));
    }

    private static StockTransactionDto MapToDto(StockTransaction t) => new()
    {
        StockTransactionId = t.StockTransactionId,
        ProductId = t.ProductId,
        ProductCode = t.Product?.Code ?? string.Empty,
        ProductName = t.Product?.Name ?? string.Empty,
        TransactionType = t.TransactionType,
        Quantity = t.Quantity,
        Notes = t.Notes,
        CreatedAt = t.CreatedAt
    };
}