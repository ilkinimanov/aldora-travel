using AldoraTravel.Domain.Common.Interfaces;

namespace AldoraTravel.Domain;

public interface IImageService : IEntityService<Image>
{
    public Task<IEnumerable<Image>> GetPopularImagesAsync(int count);
}
