using AldoraTravel.Domain.Entities;
using AldoraTravel.Domain.Exceptions;
using AldoraTravel.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace AldoraTravel.Application.Services;

/// <summary>
/// Service for handling user authentication and registration operations.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserService _userService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IJwtService _jwtService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthService"/> class.
    /// </summary>
    /// <param name="userService">The user service for user operations.</param>
    /// <param name="passwordHasher">The password hasher for secure password handling.</param>
    /// <param name="jwtService">The JWT service for token generation.</param>
    public AuthService(IUserService userService, IPasswordHasher<User> passwordHasher, IJwtService jwtService)
    {
        _userService = userService;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    /// <summary>
    /// Registers a new user in the system with a hashed password.
    /// </summary>
    /// <param name="email">The user's email address.</param>
    /// <param name="rawPassword">The user's plain text password.</param>
    /// <param name="firstName">The user's first name.</param>
    /// <param name="lastName">The user's last name.</param>
    /// <returns>The newly created user entity.</returns>
    /// <exception cref="UserAlreadyExistsException">Thrown when a user with the given email already exists.</exception>
    public async Task<User> Register(string email, string rawPassword, string firstName, string lastName)
    {
        try
        {
            var newUserEntity = new User
            {
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                PasswordHash = "temporaryPasswordHash"
            };

            var passwordHash = _passwordHasher.HashPassword(newUserEntity, rawPassword);

            newUserEntity.PasswordHash = passwordHash;

            var newUser = await _userService.CreateAsync(newUserEntity);

            if (newUser is null)
                throw new Exception("Internal Server error occured");

            return newUser;
        }
        catch (AppException)
        {
            throw;
        }
        catch (Exception)
        {
            throw;
        }
    }

    /// <summary>
    /// Authenticates a user with email and password, returning a JWT access token.
    /// </summary>
    /// <param name="email">The user's email address.</param>
    /// <param name="rawPassword">The user's plain text password.</param>
    /// <returns>A JWT access token if authentication is successful.</returns>
    /// <exception cref="InvalidCredentialsException">Thrown when the credentials are invalid.</exception>
    public async Task<string?> Authenticate(string email, string rawPassword)
    {
        try
        {
            var existingUser = await _userService.GetByEmailAsync(email);

            if (_passwordHasher.VerifyHashedPassword(existingUser!, existingUser!.PasswordHash, rawPassword) == PasswordVerificationResult.Failed)
            {
                throw new InvalidCredentialsException();
            }

            var accessToken = _jwtService.GenerateAccessToken(existingUser);
            return accessToken;
        }
        catch (UserNotFoundException)
        {
            throw new InvalidCredentialsException();
        }
    }
}
