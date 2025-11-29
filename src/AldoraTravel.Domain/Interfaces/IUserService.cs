using AldoraTravel.Domain.Common.Interfaces;
using AldoraTravel.Domain.Entities;

namespace AldoraTravel.Domain.Interfaces;

public interface IUserService : IEntityService<User>
{
    public Task<User?> GetByEmailAsync(string email);
}
