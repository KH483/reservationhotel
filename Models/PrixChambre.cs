using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

public class PrixChambre
{
    public int Id { get; set; }

    [Display(Name = "Type de chambre")]
    public TypeChambre TypeChambre { get; set; }

    [Required, Display(Name = "Prix de base (DT/nuit)")]
    public decimal PrixBase { get; set; }

    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;
}
