using System.ComponentModel.DataAnnotations;

namespace AldoraTravel.API.Models;

public record SignInResponse
{
    [Required]
    public required string AccessToken { get; set; }
}
