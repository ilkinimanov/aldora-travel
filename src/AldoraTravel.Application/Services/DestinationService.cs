using AldoraTravel.Domain.Entities;
using AldoraTravel.Domain.Exceptions;
using AldoraTravel.Domain.Interfaces;

namespace AldoraTravel.Application.Services;

public class DestinationService : IDestinationService
{
    private readonly IDestinationRepository _destinationRepository;

    public DestinationService(IDestinationRepository destinationRepository)
    {
        _destinationRepository = destinationRepository;
    }

    public async Task<Destination?> CreateAsync(Destination newEntity)
    {
        var newDestination = await _destinationRepository.CreateAsync(newEntity);

        return newDestination;
    }

    public async Task DeleteByIdAsync(Guid Id)
    {
        var existingDestination = await _destinationRepository.GetByIdAsync(Id);

        if (existingDestination is null)
            throw new DestinationNotFoundException("Id", Id.ToString());

        await _destinationRepository.Delete(existingDestination);
    }

    public async Task<IEnumerable<Destination>> GetAllAsync(int page = 1, int pageSize = 10)
    {
        return await _destinationRepository.GetAllAsync(page, pageSize);
    }

    public async Task<Destination?> GetByIdAsync(Guid Id)
    {
        var destination = await _destinationRepository.GetByIdAsync(Id);

        if (destination is null)
            throw new DestinationNotFoundException("Id", Id.ToString());

        return destination;
    }

    public async Task<Destination?> UpdateAsync(Destination updatedEntity)
    {
        var existingDestination = await _destinationRepository.GetByIdAsync(updatedEntity.Id);

        if (existingDestination is null)
        {
            throw new DestinationNotFoundException("Id", updatedEntity.Id.ToString());
        }

        await _destinationRepository.UpdateAsync(updatedEntity);

        return updatedEntity;
    }

    public async Task<IEnumerable<Destination>> GetPopularDestinationsAsync(int count)
    {
        var destinations = await _destinationRepository.GetRandomAsync(count);

        return destinations;
    }

    public Task<IEnumerable<Destination>> GetAllAsync()
    {
        return _destinationRepository.GetAllAsync();
    }

    public async Task<int> GetCountAsync()
    {
        return await _destinationRepository.GetCountAsync();
    }
}
