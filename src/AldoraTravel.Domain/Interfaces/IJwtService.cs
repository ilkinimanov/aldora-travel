using AldoraTravel.Domain.Entities;

namespace AldoraTravel.Domain.Interfaces;

public interface IJwtService : IService
{
    public string GenerateAccessToken(User entity);
}
