using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

/// <summary>Services à la carte proposés au client lors de la réservation</summary>
public class ServiceClient
{
    public int Id { get; set; }

    [Required, Display(Name = "Nom du service")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Icône")]
    public string Icone { get; set; } = "✅";

    [Required, Display(Name = "Prix / nuit (DT)")]
    public decimal PrixParNuit { get; set; }

    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Actif")]
    public bool Actif { get; set; } = true;
}
