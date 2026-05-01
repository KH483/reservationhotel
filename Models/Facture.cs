using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

public class Facture
{
    public int Id { get; set; }

    [Display(Name = "Réservation")]
    public int ReservationId { get; set; }

    [Display(Name = "Date d'émission")]
    public DateTime DateEmission { get; set; }

    [Display(Name = "Montant HT (DT)")]
    public decimal MontantHT { get; set; }

    [Display(Name = "TVA")]
    public decimal TVA { get; set; } = 0.19m;

    [Display(Name = "Payée")]
    public bool EstPayee { get; set; }

    public decimal MontantTTC => MontantHT * (1 + TVA);

    public Reservation? Reservation { get; set; }
}
