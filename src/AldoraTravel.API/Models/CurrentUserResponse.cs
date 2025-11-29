using AldoraTravel.API.DTO;

namespace AldoraTravel.API.Models;

public record CurrentUserResponse
{
    public required UserDto User { get; set; }
}
