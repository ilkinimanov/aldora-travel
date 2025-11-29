using AldoraTravel.Domain.Entities;
using AldoraTravel.Domain.Exceptions;
using AldoraTravel.Domain.Interfaces;

namespace AldoraTravel.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User?> CreateAsync(User newEntity)
    {
        var existingUser = await _userRepository.GetByEmailAsync(newEntity.Email);

        if (existingUser is not null)
            throw new ConflictException($"User with the email: {newEntity.Email} already exists");

        var newUser = await _userRepository.CreateAsync(newEntity);

        return newUser;
    }

    public async Task DeleteByIdAsync(Guid Id)
    {
        var existingUser = await _userRepository.GetByIdAsync(Id);

        if (existingUser is null)
        {
            throw new UserNotFoundException("Id", Id.ToString());
        }
    }

    public async Task<IEnumerable<User>> GetAllAsync(int page = 1, int pageSize = 10)
    {
        return await _userRepository.GetAllAsync(page, pageSize);
    }

    public async Task<User?> GetByIdAsync(Guid Id)
    {
        var existingUser = await _userRepository.GetByIdAsync(Id);

        if (existingUser is null)
            throw new UserNotFoundException("Id", Id.ToString());

        return existingUser;
    }

    public async Task<User?> UpdateAsync(User updatedEntity)
    {
        var updatedUser = await _userRepository.UpdateAsync(updatedEntity);

        if (updatedEntity is null)
            throw new Exception("");

        return updatedUser;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        var existingUser = await _userRepository.GetByEmailAsync(email);

        if (existingUser is null)
            throw new UserNotFoundException("Email", email);

        return existingUser;
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _userRepository.GetAllAsync();
    }

    public async Task<int> GetCountAsync()
    {
        return await _userRepository.GetCountAsync();
    }
}
