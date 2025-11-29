using System.Data;
using AldoraTravel.Domain.Entities;
using AldoraTravel.Domain.Interfaces;
using AldoraTravel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AldoraTravel.Infrastructure.Repositories;

public class TravelRepository : ITravelRepository
{
    private readonly AppDbContext _context;
    public TravelRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Travel?> CreateAsync(Travel newEntity)
    {
        await _context.Travels.AddAsync(newEntity);
        await _context.SaveChangesAsync();

        return newEntity;
    }

    public async Task Delete(Travel entity)
    {
        _context.Travels.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Travel>> GetAllAsync(int page = 1, int pageSize = 10)
    {
        var travels = await _context.Travels
            .OrderBy(e => e.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return travels;
    }

    public async Task<Travel?> GetByIdAsync(Guid Id)
    {
        var existingTravel = await _context.Travels.FindAsync(Id);

        return existingTravel;
    }

    public async Task<Travel?> UpdateAsync(Travel updatedEntity)
    {
        var existingTravel = await _context.Travels.FindAsync(updatedEntity.Id);

        if (existingTravel is null)
            return null;

        existingTravel.Title_en = updatedEntity.Title_en;
        existingTravel.Title_ru = updatedEntity.Title_ru;
        existingTravel.Title_tr = updatedEntity.Title_tr;

        existingTravel.Description_en = updatedEntity.Description_en;
        existingTravel.Description_ru = updatedEntity.Description_ru;
        existingTravel.Description_tr = updatedEntity.Description_tr;

        existingTravel.Price_en = updatedEntity.Price_en;
        existingTravel.Price_ru = updatedEntity.Price_ru;
        existingTravel.Price_tr = updatedEntity.Price_tr;

        existingTravel.ImagePath = updatedEntity.ImagePath;

        await _context.SaveChangesAsync();

        return existingTravel;
    }

    public async Task<IEnumerable<Travel>> GetRandomAsync(int count)
    {
        var randomTravels = await _context
            .Travels
            .OrderBy(e => Guid.NewGuid())
            .Take(count)
            .ToListAsync();

        return randomTravels;
    }

    public async Task<IEnumerable<Travel>> GetAllAsync()
    {
        return await _context.Travels.ToListAsync();
    }

    public async Task<int> GetCountAsync()
    {
        return await _context.Travels.CountAsync();
    }
}
