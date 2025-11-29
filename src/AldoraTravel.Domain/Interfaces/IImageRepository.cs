using AldoraTravel.Domain.Common.Interfaces;

namespace AldoraTravel.Domain.Entities;

public interface IImageRepository : IEntityRepository<Image>
{
    public Task<IEnumerable<Image>> GetRandomAsync(int count);
}
