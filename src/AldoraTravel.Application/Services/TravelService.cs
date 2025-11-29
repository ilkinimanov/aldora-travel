using AldoraTravel.Domain.Entities;
using AldoraTravel.Domain.Exceptions;
using AldoraTravel.Domain.Interfaces;

namespace AldoraTravel.Application.Services;

/// <summary>
/// Service for managing travel package business logic and operations.
/// </summary>
public class TravelService : ITravelService
{
    private readonly ITravelRepository _travelRepository;

    /// <summary>
    /// Initializes a new instance of the <see cref="TravelService"/> class.
    /// </summary>
    /// <param name="travelRepository">The travel repository for data access.</param>
    public TravelService(ITravelRepository travelRepository)
    {
        _travelRepository = travelRepository;
    }

    /// <summary>
    /// Creates a new travel package.
    /// </summary>
    /// <param name="newEntity">The travel package entity to create.</param>
    /// <returns>The created travel package.</returns>
    public async Task<Travel?> CreateAsync(Travel newEntity)
    {
        await _travelRepository.CreateAsync(newEntity);

        return newEntity;
    }

    /// <summary>
    /// Deletes a travel package by its unique identifier.
    /// </summary>
    /// <param name="Id">The unique identifier of the travel package to delete.</param>
    /// <exception cref="TravelNotFoundException">Thrown when the travel package is not found.</exception>
    public async Task DeleteByIdAsync(Guid Id)
    {
        var existingTravel = await _travelRepository.GetByIdAsync(Id);

        if (existingTravel is null)
            throw new TravelNotFoundException("Id", Id.ToString());

        await _travelRepository.Delete(existingTravel);
    }

    /// <summary>
    /// Retrieves a paginated list of travel packages.
    /// </summary>
    /// <param name="page">The page number (default: 1).</param>
    /// <param name="pageSize">The number of items per page (default: 10).</param>
    /// <returns>A paginated list of travel packages.</returns>
    public async Task<IEnumerable<Travel>> GetAllAsync(int page = 1, int pageSize = 10)
    {
        return await _travelRepository.GetAllAsync(page, pageSize);
    }

    /// <summary>
    /// Retrieves a travel package by its unique identifier.
    /// </summary>
    /// <param name="Id">The unique identifier of the travel package.</param>
    /// <returns>The travel package if found.</returns>
    /// <exception cref="TravelNotFoundException">Thrown when the travel package is not found.</exception>
    public async Task<Travel?> GetByIdAsync(Guid Id)
    {
        var existingTravel = await _travelRepository.GetByIdAsync(Id);

        if (existingTravel is null)
            throw new TravelNotFoundException("Id", Id.ToString());

        return existingTravel;
    }

    /// <summary>
    /// Updates an existing travel package.
    /// </summary>
    /// <param name="updatedEntity">The travel package entity with updated information.</param>
    /// <returns>The updated travel package.</returns>
    /// <exception cref="AppException">Thrown when the update operation fails.</exception>
    public async Task<Travel?> UpdateAsync(Travel updatedEntity)
    {
        var updatedTravel = await _travelRepository.UpdateAsync(updatedEntity);

        if (updatedTravel is null)
            throw new AppException("");

        return updatedTravel;
    }

    /// <summary>
    /// Retrieves a random selection of popular travel packages.
    /// </summary>
    /// <param name="count">The number of travel packages to retrieve.</param>
    /// <returns>A collection of popular travel packages.</returns>
    public async Task<IEnumerable<Travel>> GetPopularTravelsAsync(int count)
    {
        var travels = await _travelRepository.GetRandomAsync(count);

        return travels;
    }

    public async Task<IEnumerable<Travel>> GetAllAsync()
    {
        return await _travelRepository.GetAllAsync();
    }

    public async Task<int> GetCountAsync()
    {
        return await _travelRepository.GetCountAsync();
    }
}
