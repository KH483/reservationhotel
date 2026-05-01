using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

public class ServiceHotel
{
    public int Id { get; set; }

    public int HotelId { get; set; }

    [Required, Display(Name = "Nom du service")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Icône (emoji)")]
    public string Icone { get; set; } = "✅";

    [Display(Name = "Prix / nuit (DT)")]
    public decimal PrixParNuit { get; set; } = 0m; // 0 = inclus gratuit

    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;
}
