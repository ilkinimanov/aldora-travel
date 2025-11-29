using System.ComponentModel.DataAnnotations;

namespace AldoraTravel.API.DTO;

public record CreateTravelDto
{
    [Required]
    public required string Title_en { get; set; }
    [Required]
    public required string Title_ru { get; set; }
    [Required]
    public required string Title_tr { get; set; }

    [Required]
    public required string Description_en { get; set; }
    [Required]
    public required string Description_ru { get; set; }
    [Required]
    public required string Description_tr { get; set; }

    [Required]
    public required IFormFile Image { get; set; }

    [Required]
    public decimal Price_en { get; set; }
    public decimal Price_ru { get; set; }
    public decimal Price_tr { get; set; }
}

public record UpdateTravelDto
{
    [Required]
    public required string Title_en { get; set; }
    [Required]
    public required string Title_ru { get; set; }
    [Required]
    public required string Title_tr { get; set; }

    [Required]
    public required string Description_en { get; set; }
    [Required]
    public required string Description_ru { get; set; }
    [Required]
    public required string Description_tr { get; set; }

    [Required]
    public required IFormFile Image { get; set; }

    [Required]
    public decimal Price_en { get; set; }
    public decimal Price_ru { get; set; }
    public decimal Price_tr { get; set; }

}
