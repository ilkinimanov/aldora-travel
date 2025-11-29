using AldoraTravel.Domain.Common.Interfaces;
using AldoraTravel.Domain.Entities;

namespace AldoraTravel.Domain.Interfaces;

public interface IDestinationRepository : IEntityRepository<Destination>
{
    public Task<IEnumerable<Destination>> GetRandomAsync(int count);
}
