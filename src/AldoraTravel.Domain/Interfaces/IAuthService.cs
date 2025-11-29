using AldoraTravel.Domain.Entities;

namespace AldoraTravel.Domain.Interfaces;

public interface IAuthService : IService
{
    public Task<string?> Authenticate(string email, string rawPassword);
    public Task<User> Register(string email, string rawPassword, string firstName, string lastName);
}
