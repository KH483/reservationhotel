using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

public enum TypeSaison { BasseS, MoyenneS, HauteS }

public class Saison
{
    public int Id { get; set; }

    [Required, Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Type")]
    public TypeSaison Type { get; set; }

    [Display(Name = "Début (MM-dd)")]
    public string DebutMMdd { get; set; } = "01-01"; // ex: "06-15"

    [Display(Name = "Fin (MM-dd)")]
    public string FinMMdd { get; set; } = "12-31";

    [Display(Name = "Coefficient prix")]
    public decimal Coefficient { get; set; } = 1.0m; // 1.5 = +50% en haute saison

    public bool EstActive(DateTime date)
    {
        try
        {
            int year = date.Year;
            var debut = DateTime.Parse($"{year}-{DebutMMdd}");
            var fin   = DateTime.Parse($"{year}-{FinMMdd}");

            // Gère le cas où la saison chevauche deux années (ex: hiver déc→fév)
            if (fin < debut)
                return date >= debut || date <= fin;

            return date >= debut && date <= fin;
        }
        catch { return false; }
    }
}
