using System.ComponentModel.DataAnnotations.Schema;
using AldoraTravel.Domain.Common;

namespace AldoraTravel.Domain.Entities;

[Table("travel")]
public class Travel : BaseEntity
{
    public string? Title_en { get; set; }
    public string? Title_ru { get; set; }
    public string? Title_tr { get; set; }

    public string? Description_en { get; set; }
    public string? Description_ru { get; set; }
    public string? Description_tr { get; set; }

    public required decimal Price_en { get; set; }
    public required decimal Price_ru{ get; set; }
    public required decimal Price_tr { get; set; }

    public required string ImagePath { get; set; }
}
