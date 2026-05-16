using DogGroomingQueue.Domain.Entities;
using DogGroomingQueue.Domain.Interfaces;
using DogGroomingQueue.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DogGroomingQueue.Infrastructure.Repositories;

public class HaircutTypeRepository : IHaircutTypeRepository
{
    private readonly AppDbContext _context;

    public HaircutTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<HaircutType>> GetAllAsync()
    {
        return await _context.HaircutTypes.ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.HaircutTypes.AnyAsync(h => h.Id == id);
    }
}
