namespace AldoraTravel.Domain.Interfaces;

public interface ITokenService
{
    public Task<string> GenerateAccessTokenAsync();
    public Task<string> GenerateRefreshTokenAsync();
    public Task<string> RefreshAccessTokenAsync(string accessToken);
    public Task RevokeRefreshTokenAsync(string accessToken);
}
