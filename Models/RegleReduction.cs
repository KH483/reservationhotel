using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

public class RegleReduction
{
    public int Id { get; set; }

    [Required, Display(Name = "Nuits minimum")]
    public int NuitsMin { get; set; }

    [Required, Display(Name = "Réduction (%)")]
    public decimal PourcentageReduction { get; set; }

    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Actif")]
    public bool Actif { get; set; } = true;
}
