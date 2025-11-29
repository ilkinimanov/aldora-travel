using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AldoraTravel.Domain.Entities;
using AldoraTravel.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace AldoraTravel.Application.Services;

/// <summary>
/// Service for generating and managing JWT (JSON Web Token) access tokens.
/// </summary>
public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;

    /// <summary>
    /// Initializes a new instance of the <see cref="JwtService"/> class.
    /// </summary>
    /// <param name="configuration">The configuration containing JWT settings.</param>
    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>
    /// Generates a JWT access token for the specified user.
    /// </summary>
    /// <param name="entity">The user entity for which to generate the token.</param>
    /// <returns>A JWT access token string.</returns>
    public string GenerateAccessToken(User entity)
    {
        var issuer = _configuration["Jwt:Issuer"];
        var audience = _configuration["Jwt:Audience"];
        var key = _configuration["Jwt:Key"];
        var tokenValidityDays = int.Parse(_configuration["Jwt:TokenValidityDays"]!);
        var tokenExpiryTimeStamp = DateTime.UtcNow.AddDays(tokenValidityDays);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(JwtRegisteredClaimNames.Email, entity.Email),
                new Claim(JwtRegisteredClaimNames.GivenName, entity.FirstName),
                new Claim(JwtRegisteredClaimNames.FamilyName, entity.LastName)
            }),
            Expires = tokenExpiryTimeStamp,
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key!)), SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(tokenDescriptor);
        var accessToken = tokenHandler.WriteToken(securityToken);

        return accessToken;
    }
}
