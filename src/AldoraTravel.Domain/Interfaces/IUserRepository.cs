using AldoraTravel.Domain.Common;
using AldoraTravel.Domain.Common.Interfaces;
using AldoraTravel.Domain.Entities;

namespace AldoraTravel.Domain.Interfaces;

public interface IUserRepository : IEntityRepository<User>
{
    public Task<User?> GetByEmailAsync(string email);
}
