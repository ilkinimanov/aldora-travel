using AldoraTravel.Domain.Entities;
using AldoraTravel.Domain.Interfaces;
using AldoraTravel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AldoraTravel.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;
    public UserRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<User?> CreateAsync(User newEntity)
    {
        await _context.Users.AddAsync(newEntity);

        await _context.SaveChangesAsync();

        return newEntity;
    }

    public async Task Delete(User entity)
    {
        _context.Users.Remove(entity);

        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<User>> GetAllAsync(int page = 1, int pageSize = 10)
    {
        return await _context.Users.AsTracking().ToListAsync();
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var existingUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(e => e.Email == email);

        return existingUser;
    }

    public async Task<User?> GetByIdAsync(Guid Id)
    {
        var existingUser = await _context.Users.FindAsync(Id);

        return existingUser;
    }

    public async Task<int> GetCountAsync()
    {
        return await _context.Users.CountAsync();
    }

    public async Task<User?> UpdateAsync(User updatedEntity)
    {
        var existingUser = await _context.Users.FindAsync(updatedEntity.Id);

        if (existingUser is null)
        {
            return null;
        }

        existingUser.Email = updatedEntity.Email;
        existingUser.PasswordHash = updatedEntity.PasswordHash;

        await _context.SaveChangesAsync();

        return existingUser;
    }
}
