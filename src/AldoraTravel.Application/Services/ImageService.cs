using AldoraTravel.Domain;
using AldoraTravel.Domain.Entities;
using AldoraTravel.Domain.Exceptions;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AldoraTravel.Application;

public class ImageService : IImageService
{
    private readonly IImageRepository _imageRepository;
    public ImageService(IImageRepository imageRepository)
    {
        _imageRepository = imageRepository;
    }
    public async Task<Image?> CreateAsync(Image newEntity)
    {
        var newImage = await _imageRepository.CreateAsync(newEntity);

        return newImage;
    }

    public async Task DeleteByIdAsync(Guid Id)
    {
        var existingImage = await _imageRepository.GetByIdAsync(Id);

        if (existingImage is null)
            throw new ImageNotFoundException("Id", Id.ToString());

        await _imageRepository.Delete(existingImage);
    }

    public async Task<IEnumerable<Image>> GetAllAsync(int page = 1, int pageSize = 10)
    {
        var images = await _imageRepository.GetAllAsync(page, pageSize);

        return images;
    }

    public async Task<Image?> GetByIdAsync(Guid Id)
    {
        var existingImage = await _imageRepository.GetByIdAsync(Id);

        if (existingImage is null)
            throw new ImageNotFoundException("Id", Id.ToString());

        return existingImage;
    }

    public async Task<Image?> UpdateAsync(Image updatedEntity)
    {
        var updatedImage = await _imageRepository.UpdateAsync(updatedEntity);

        if (updatedImage is null)
            throw new ImageNotFoundException("Id", updatedEntity.Id.ToString());

        return updatedImage;
    }

    public async Task<IEnumerable<Image>> GetPopularImagesAsync(int count)
    {
        var popularImages = await _imageRepository.GetRandomAsync(count);

        return popularImages;
    }

    public async Task<int> GetCountAsync()
    {
        return await _imageRepository.GetCountAsync();
    }

    public async Task<IEnumerable<Image>> GetAllAsync()
    {
        return await _imageRepository.GetAllAsync();
    }
}
