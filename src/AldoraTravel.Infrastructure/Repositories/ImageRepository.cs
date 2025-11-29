using AldoraTravel.Domain;
using AldoraTravel.Domain.Entities;
using AldoraTravel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AldoraTravel.Infrastructure;

public class ImageRepository : IImageRepository
{
    private readonly AppDbContext _context;
    public ImageRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Image?> CreateAsync(Image newEntity)
    {
        await _context.Images.AddAsync(newEntity);

        await _context.SaveChangesAsync();

        return newEntity;
    }

    public async Task Delete(Image entity)
    {
        _context.Images.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Image>> GetAllAsync(int page = 1, int pageSize = 10)
    {
        var images = await _context.Images
            .OrderBy(e => e.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return images;
    }

    public async Task<Image?> GetByIdAsync(Guid Id)
    {
        var existingImage = await _context.Images.FindAsync(Id);

        return existingImage;
    }

    public async Task<Image?> UpdateAsync(Image updatedEntity)
    {
        var existingImage = await _context.Images.FindAsync(updatedEntity.Id);

        if (existingImage is null)
            return null;

        existingImage.ImagePath = updatedEntity.ImagePath;

        await _context.SaveChangesAsync();

        return existingImage;
    }

    public async Task<IEnumerable<Image>> GetRandomAsync(int count)
    {
        var randomImages = await _context.Images
            .OrderBy(e => Guid.NewGuid())
            .Take(count)
            .ToListAsync();

        return randomImages;
    }

    public async Task<IEnumerable<Image>> GetAllAsync()
    {
        return await _context.Images.ToListAsync();
    }

    public async Task<int> GetCountAsync()
    {
        return await _context.Images.CountAsync();
    }
}
