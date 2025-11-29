using AldoraTravel.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace AldoraTravel.Domain.Entities;

[Table("destinations")]
public class Destination : BaseEntity
{
    public string? Title_en { get; set; }
    public string? Title_ru { get; set; }
    public string? Title_tr { get; set; }
    public string? Country_en { get; set; }
    public string? Country_ru { get; set; }
    public string? Country_tr { get; set; }
    public string? City_en { get; set; }
    public string? City_ru { get; set; }
    public string? City_tr { get; set; }

    public required string ImagePath { get; set; }
}
