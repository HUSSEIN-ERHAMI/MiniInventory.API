using MiniInventory.API.Models;

namespace MiniInventory.API.Interfaces;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync(string? search = null, int? categoryId = null);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> CreateAsync(Product product);
    Task<bool> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<Product>> GetLowStockAsync();
    Task<bool> CodeExistsAsync(string code, int? excludeId = null);
    Task<bool> HasTransactionsAsync(int productId);
}