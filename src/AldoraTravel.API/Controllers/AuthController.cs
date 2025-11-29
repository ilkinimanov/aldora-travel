using AldoraTravel.API.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AldoraTravel.API.Models;
using System.Security.Claims;
using AldoraTravel.Domain.Interfaces;

namespace AldoraTravel.API.Controllers;

/// <summary>
/// Controller for handling authentication-related operations including sign in, sign up, and current user retrieval.
/// </summary>
[Route("/api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUserService _userService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthController"/> class.
    /// </summary>
    /// <param name="authService">The authentication service.</param>
    /// <param name="userService">The user service.</param>
    public AuthController(IAuthService authService, IUserService userService)
    {
        _authService = authService;
        _userService = userService;
    }

    /// <summary>
    /// Authenticates a user and returns an access token.
    /// </summary>
    /// <param name="signInDto">The sign-in request containing email and password.</param>
    /// <returns>An access token if authentication is successful.</returns>
    /// <response code="200">Returns the access token.</response>
    /// <response code="401">If the credentials are invalid.</response>
    [AllowAnonymous]
    [HttpPost("signin")]
    [ProducesResponseType(typeof(SignInResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SignInResponse>> SignIn([FromBody] SignInRequest signInDto)
    {
        var accessToken = await _authService.Authenticate(signInDto.Email, signInDto.RawPassword);

        var result = new SignInResponse
        {
            AccessToken = accessToken!
        };

        return Ok(result);
    }

    /// <summary>
    /// Registers a new user in the system.
    /// </summary>
    /// <param name="signUpDto">The sign-up request containing user details.</param>
    /// <returns>The newly created user information.</returns>
    /// <response code="201">Returns the newly created user.</response>
    /// <response code="409">If the user already exists.</response>
    [AllowAnonymous]
    [HttpPost("signup")]
    [ProducesResponseType(typeof(SignUpResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SignUpResponse>> SignUp([FromBody] SignUpRequest signUpDto)
    {
        var result = await _authService.Register(signUpDto.Email, signUpDto.RawPassword, signUpDto.FirstName, signUpDto.LastName);

        return new SignUpResponse
        {
            User = new()
            {
                Email = result.Email,
                FirstName = result.FirstName,
                LastName = result.LastName
            }
        };
    }

    /// <summary>
    /// Retrieves the current authenticated user's information.
    /// </summary>
    /// <returns>The current user's details.</returns>
    /// <response code="200">Returns the current user information.</response>
    /// <response code="401">If the user is not authenticated.</response>
    [Authorize]
    [HttpGet("check")]
    [ProducesResponseType(typeof(CurrentUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CurrentUserResponse>> GetCurrentUserAsync()
    {
        var userEmail = User.FindFirstValue(ClaimTypes.Email);

        var user = await _userService.GetByEmailAsync(userEmail!);

        var userDto = new UserDto
        {
            Email = user!.Email,
            FirstName = user!.FirstName,
            LastName = user!.LastName
        };

        var response = new CurrentUserResponse { User = userDto };

        return Ok(response);
    }
}

