using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

public class Chambre
{
    public int Id { get; set; }

    [Required, Display(Name = "Numéro")]
    public string Numero { get; set; } = string.Empty;

    [Display(Name = "Type")]
    public TypeChambre Type { get; set; }

    [Required, Display(Name = "Prix / nuit (DT)")]
    public decimal PrixParNuit { get; set; }

    [Display(Name = "Nombre de lits")]
    public int NombreLits { get; set; }

    [Display(Name = "Statut")]
    public StatutChambre Statut { get; set; } = StatutChambre.Disponible;

    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Hôtel")]
    public int HotelId { get; set; }

    public Hotel? Hotel { get; set; }
}
