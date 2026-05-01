using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

public class Reservation
{
    public int Id { get; set; }

    [Display(Name = "Client")]
    public int ClientId { get; set; }

    [Display(Name = "Chambre")]
    public int ChambreId { get; set; }

    public int? UserId { get; set; }

    [Required, Display(Name = "Date d'arrivée")]
    public DateTime DateArrivee { get; set; }

    [Required, Display(Name = "Date de départ")]
    public DateTime DateDepart { get; set; }

    [Display(Name = "Statut")]
    public StatutReservation Statut { get; set; } = StatutReservation.Confirmee;

    [Display(Name = "Montant total (DT)")]
    public decimal MontantTotal { get; set; }

    [Display(Name = "Observations")]
    public string Observations { get; set; } = string.Empty;

    /// <summary>IDs des services choisis, stockés en JSON (ex: "1,3,5")</summary>
    public string ServicesIds { get; set; } = string.Empty;

    /// <summary>Détail du calcul sérialisé pour affichage facture</summary>
    public string DetailPrixJson { get; set; } = string.Empty;

    public int NombreNuits => (DateDepart - DateArrivee).Days;

    public Client? Client { get; set; }
    public Chambre? Chambre { get; set; }
}
