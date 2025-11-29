using System.ComponentModel.DataAnnotations;

namespace AldoraTravel.API.Models;

public record SignUpRequest
{
    [Required]
    public required string Email { get; set; }

    [Required]
    public required string RawPassword { get; set; }

    [Required]
    public required string FirstName { get; set; }

    [Required]
    public required string LastName { get; set; }
}
