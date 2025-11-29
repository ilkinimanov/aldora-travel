using AldoraTravel.Domain.Common;
using AldoraTravel.Domain.Common.Interfaces;
using AldoraTravel.Domain.Entities;

namespace AldoraTravel.Domain.Interfaces;

public interface ITravelService : IEntityService<Travel>
{
    public Task<IEnumerable<Travel>> GetPopularTravelsAsync(int count);
}
