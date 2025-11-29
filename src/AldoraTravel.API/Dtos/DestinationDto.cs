using System.ComponentModel.DataAnnotations;

namespace AldoraTravel.API.DTO;

public record CreateDestinationDto
{
    [Required]
    public string Title_en { get; init; } = string.Empty;
    [Required]
    public string Title_ru { get; init; } = string.Empty;
    [Required]
    public string Title_tr { get; init; } = string.Empty;

    [Required]
    public string Country_en { get; init; } = string.Empty;
    [Required]
    public string Country_ru { get; init; } = string.Empty;
    [Required]
    public string Country_tr { get; init; } = string.Empty;


    [Required]
    public string City_en { get; init; } = string.Empty;
    [Required]
    public string City_ru { get; init; } = string.Empty;
    [Required]
    public string City_tr { get; init; } = string.Empty;

    [Required]
    public required IFormFile Image { get; init; }
}

public record UpdateDestinationDto
{
    [Required]
    public string Title_en { get; init; } = string.Empty;
    [Required]
    public string Title_ru { get; init; } = string.Empty;
    [Required]
    public string Title_tr { get; init; } = string.Empty;

    [Required]
    public string Country_en { get; init; } = string.Empty;
    [Required]
    public string Country_ru { get; init; } = string.Empty;
    [Required]
    public string Country_tr { get; init; } = string.Empty;

    [Required]
    public string City_en { get; init; } = string.Empty;
    [Required]
    public string City_ru { get; init; } = string.Empty;
    [Required]
    public string City_tr { get; init; } = string.Empty;

    [Required]
    public required IFormFile Image { get; init; }
}
