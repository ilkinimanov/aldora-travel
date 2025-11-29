using System.ComponentModel.DataAnnotations;

namespace AldoraTravel.API.Models;

public record SignInRequest
{
    [Required]
    public required string Email { get; set; }

    [Required]
    public required string RawPassword { get; set; }
}
