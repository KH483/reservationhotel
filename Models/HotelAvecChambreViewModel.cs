using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

public class HotelAvecChambreViewModel
{
    // --- Hôtel ---
    public Hotel Hotel { get; set; } = new();

    // --- Première chambre ---
    [Required(ErrorMessage = "Le numéro de chambre est obligatoire.")]
    [Display(Name = "Numéro de chambre")]
    public string ChambreNumero { get; set; } = string.Empty;

    [Display(Name = "Type")]
    public TypeChambre ChambreType { get; set; } = TypeChambre.Simple;

    [Required, Range(0.01, 99999, ErrorMessage = "Le prix doit être supérieur à 0.")]
    [Display(Name = "Prix / nuit (DT)")]
    public decimal ChambrePrix { get; set; }

    [Range(1, 20)]
    [Display(Name = "Nombre de lits")]
    public int ChambreLits { get; set; } = 1;

    [Display(Name = "Description")]
    public string ChambreDescription { get; set; } = string.Empty;
}
