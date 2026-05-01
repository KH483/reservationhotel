using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

public class Hotel
{
    public int Id { get; set; }

    [Required, Display(Name = "Nom de l'hôtel")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Adresse")]
    public string Adresse { get; set; } = string.Empty;

    [Display(Name = "Ville")]
    public string Ville { get; set; } = string.Empty;

    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Étoiles")]
    public int Etoiles { get; set; } = 3;

    [Display(Name = "Image URL")]
    public string ImageUrl { get; set; } = string.Empty;

    public List<Chambre> Chambres { get; set; } = new();
    public List<ServiceHotel> Services { get; set; } = new();
}
