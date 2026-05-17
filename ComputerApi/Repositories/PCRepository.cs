using Microsoft.EntityFrameworkCore;
using ComputerApi.Data;
using ComputerApi.Models;

namespace ComputerApi.Repositories;

public class PCRepository : IPCRepository
{
    private readonly AppDbContext _context;

    public PCRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PC>> GetAllAsync()
    {
        return await _context.PCs.ToListAsync();
    }

    public async Task<PC?> GetByIdWithComponentsAsync(int id)
    {
        return await _context.PCs
            .Include(p => p.PCComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.Manufacturer)
            .Include(p => p.PCComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.Type)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<PC> AddAsync(PC pc)
    {
        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();
        return pc;
    }

    public async Task<PC?> UpdateAsync(int id, PC updatedPc)
    {
        var existing = await _context.PCs.FindAsync(id);
        if (existing is null) return null;

        existing.Name = updatedPc.Name;
        existing.Weight = updatedPc.Weight;
        existing.Warranty = updatedPc.Warranty;
        existing.CreatedAt = updatedPc.CreatedAt;
        existing.Stock = updatedPc.Stock;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc is null) return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.PCs.AnyAsync(p => p.Id == id);
    }
}
