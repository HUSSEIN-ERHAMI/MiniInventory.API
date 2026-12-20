using Microsoft.EntityFrameworkCore;
using MiniInventory.API.Data;
using MiniInventory.API.Interfaces;
using MiniInventory.API.Models;

namespace MiniInventory.API.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAllAsync(string? search = null, int? categoryId = null)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => EF.Functions.Like(p.Name, $"%{term}%") || EF.Functions.Like(p.Code, $"%{term}%"));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        return await query.OrderBy(p => p.Name).ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task<Product> CreateAsync(Product product)
    {
        if (product.Price < 0)
            throw new ArgumentException("Product price cannot be negative.");

        if (product.StockQuantity < 0)
            throw new ArgumentException("Initial stock cannot be negative.");

        if (!await _context.Categories.AnyAsync(c => c.CategoryId == product.CategoryId))
            throw new KeyNotFoundException("Selected category does not exist.");

        if (await CodeExistsAsync(product.Code))
            throw new InvalidOperationException("Product code already exists.");

        product.CreatedAt = DateTime.UtcNow;
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        var existing = await _context.Products.FindAsync(product.ProductId);
        if (existing is null)
            return false;

        if (product.Price < 0)
            throw new ArgumentException("Product price cannot be negative.");

        if (!await _context.Categories.AnyAsync(c => c.CategoryId == product.CategoryId))
            throw new KeyNotFoundException("Selected category does not exist.");

        if (await CodeExistsAsync(product.Code, product.ProductId))
            throw new InvalidOperationException("Product code already exists.");

        existing.Code = product.Code;
        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.Price = product.Price;
        existing.LowStockThreshold = product.LowStockThreshold;
        existing.CategoryId = product.CategoryId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Products.FindAsync(id);
        if (existing is null)
            return false;

        if (await HasTransactionsAsync(id))
            throw new InvalidOperationException("Cannot delete a product that has stock transactions.");

        _context.Products.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Product>> GetLowStockAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.StockQuantity <= p.LowStockThreshold)
            .OrderBy(p => p.StockQuantity)
            .ToListAsync();
    }

    public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
    {
        return await _context.Products
            .AnyAsync(p => p.Code == code && (!excludeId.HasValue || p.ProductId != excludeId.Value));
    }

    public async Task<bool> HasTransactionsAsync(int productId)
    {
        return await _context.StockTransactions.AnyAsync(t => t.ProductId == productId);
    }
}