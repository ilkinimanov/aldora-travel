using AldoraTravel.Domain.Common;
using AldoraTravel.Domain.Common.Interfaces;
using AldoraTravel.Domain.Entities;

namespace AldoraTravel.Domain.Interfaces;

public interface IDestinationService : IEntityService<Destination>
{
    public Task<IEnumerable<Destination>> GetPopularDestinationsAsync(int count);
}
