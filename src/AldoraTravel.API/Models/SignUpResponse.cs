using AldoraTravel.API.DTO;

namespace AldoraTravel.API;

public record SignUpResponse
{
    public UserDto User { get; set; }
}
