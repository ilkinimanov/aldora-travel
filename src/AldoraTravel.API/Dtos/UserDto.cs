using System.ComponentModel.DataAnnotations;

namespace AldoraTravel.API.DTO;

public record UserDto
{
    [EmailAddress]
    [Required]
    public required string Email { get; set; }

    [Required]
    public required string FirstName { get; set; }

    [Required]
    public required string LastName { get; set; }
}
