namespace MatchDayHub.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using MatchDayHub.Domain.Entities;
using MatchDayHub.Domain.Ports;
using MatchDayHub.Infrastructure.Data;

/// <summary>
/// Repositorio EF Core para Product
/// Reemplaza InMemoryProductRepository
/// </summary>
public class EfCoreProductRepository : IProductRepository
{
    private readonly MatchDayHubDbContext _context;

    public EfCoreProductRepository(MatchDayHubDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.FootballPlayer)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.FootballPlayer)
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetByPlayerIdAsync(int playerId)
    {
        return await _context.Products
            .Include(p => p.FootballPlayer)
            .Where(p => p.FootballPlayerId == playerId)
            .ToListAsync();
    }

    public async Task<int> CreateAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product.Id;
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}
