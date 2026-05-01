using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

public class Avis
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public int UserId { get; set; }

    [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5")]
    [Display(Name = "Note")]
    public int Note { get; set; }

    [Required, MaxLength(1000)]
    [Display(Name = "Commentaire")]
    public string Commentaire { get; set; } = string.Empty;

    public DateTime DateAvis { get; set; } = DateTime.Now;

    // Navigation
    public User? User { get; set; }
    public Hotel? Hotel { get; set; }
}
