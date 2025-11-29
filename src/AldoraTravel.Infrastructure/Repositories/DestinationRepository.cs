using AldoraTravel.Domain.Entities;
using AldoraTravel.Domain.Interfaces;
using AldoraTravel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AldoraTravel.Infrastructure.Repositories;

public class DestinationRepository : IDestinationRepository
{
    private readonly AppDbContext _context;
    public DestinationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Destination>> GetAllAsync(int page = 1, int pageSize = 10)
    {
        var destinations = await _context.Destinations
            .OrderBy(e => e.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return destinations;
    }

    public async Task<Destination?> GetByIdAsync(Guid Id)
    {
        return await _context.Destinations.FindAsync(Id);
    }

    public async Task<Destination?> CreateAsync(Destination newEntity)
    {
        await _context.Destinations.AddAsync(newEntity);
        await _context.SaveChangesAsync();

        return newEntity;
    }

    public async Task<Destination?> UpdateAsync(Destination updatedEntity)
    {
        var existingDestination = await _context.Destinations.FindAsync(updatedEntity.Id);

        if (existingDestination is null)
            return null;

        existingDestination.Title_en = updatedEntity.Title_en;
        existingDestination.Title_ru = updatedEntity.Title_ru;
        existingDestination.Title_tr = updatedEntity.Title_tr;

        existingDestination.Country_en = updatedEntity.Country_en;
        existingDestination.Country_ru = updatedEntity.Country_ru;
        existingDestination.Country_tr = updatedEntity.Country_tr;

        existingDestination.City_en = updatedEntity.City_en;
        existingDestination.City_ru = updatedEntity.City_ru;
        existingDestination.City_tr = updatedEntity.City_tr;

        existingDestination.ImagePath = updatedEntity.ImagePath;

        await _context.SaveChangesAsync();

        return existingDestination;
    }

    public async Task<IEnumerable<Destination>> GetRandomAsync(int count)
    {
        var destinations = await _context.Destinations
            .OrderBy(e => Guid.NewGuid())
            .Take(10)
            .ToListAsync();

        return destinations;
    }

    public async Task Delete(Destination entity)
    {
        _context.Destinations.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Destination>> GetAllAsync()
    {
        return await _context.Destinations.ToListAsync();
    }

    public async Task<int> GetCountAsync()
    {
        return await _context.Destinations.CountAsync();
    }
}
