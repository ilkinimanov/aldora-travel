using AldoraTravel.Domain.Common.Interfaces;
using AldoraTravel.Domain.Entities;

namespace AldoraTravel.Domain.Interfaces;

public interface ITravelRepository : IEntityRepository<Travel>
{
    public Task<IEnumerable<Travel>> GetRandomAsync(int count);
}
