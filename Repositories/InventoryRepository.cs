using Microsoft.EntityFrameworkCore;
using MiniInventory.API.Data;
using MiniInventory.API.Interfaces;
using MiniInventory.API.Models;

namespace MiniInventory.API.Repositories;

public class InventoryRepository : IInventoryRepository
{
    private readonly ApplicationDbContext _context;

    public InventoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StockTransaction> StockInAsync(int productId, int quantity, string? notes = null)
    {
        if (quantity <= 0)
            throw new ArgumentException("Stock In quantity must be greater than zero.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId)
            ?? throw new KeyNotFoundException("Product not found.");

        product.StockQuantity += quantity;

        var stockTransaction = new StockTransaction
        {
            ProductId = productId,
            TransactionType = "StockIn",
            Quantity = quantity,
            Notes = notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.StockTransactions.Add(stockTransaction);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return stockTransaction;
    }

    public async Task<StockTransaction> StockOutAsync(int productId, int quantity, string? notes = null)
    {
        if (quantity <= 0)
            throw new ArgumentException("Stock Out quantity must be greater than zero.");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId)
            ?? throw new KeyNotFoundException("Product not found.");

        if (quantity > product.StockQuantity)
            throw new InvalidOperationException("Stock Out quantity cannot exceed available stock.");

        product.StockQuantity -= quantity;

        var stockTransaction = new StockTransaction
        {
            ProductId = productId,
            TransactionType = "StockOut",
            Quantity = quantity,
            Notes = notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.StockTransactions.Add(stockTransaction);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return stockTransaction;
    }

    public async Task<int?> GetCurrentStockAsync(int productId)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == productId);

        return product?.StockQuantity;
    }

    public async Task<IEnumerable<StockTransaction>> GetAllTransactionsAsync(int? productId = null)
    {
        var query = _context.StockTransactions
            .AsNoTracking()
            .Include(t => t.Product)
            .AsQueryable();

        if (productId.HasValue)
        {
            query = query.Where(t => t.ProductId == productId.Value);
        }

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<StockTransaction?> GetTransactionByIdAsync(int id)
    {
        return await _context.StockTransactions
            .AsNoTracking()
            .Include(t => t.Product)
            .FirstOrDefaultAsync(t => t.StockTransactionId == id);
    }
}
