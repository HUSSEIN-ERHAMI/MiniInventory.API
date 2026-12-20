using MiniInventory.API.Models;

namespace MiniInventory.API.Interfaces;

public interface IInventoryRepository
{
    Task<StockTransaction> StockInAsync(int productId, int quantity, string? notes = null);
    Task<StockTransaction> StockOutAsync(int productId, int quantity, string? notes = null);
    Task<int?> GetCurrentStockAsync(int productId);
    Task<IEnumerable<StockTransaction>> GetAllTransactionsAsync(int? productId = null);
    Task<StockTransaction?> GetTransactionByIdAsync(int id);
}