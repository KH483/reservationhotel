using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

public class Client
{
    public int Id { get; set; }

    [Required, Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Required, Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required, EmailAddress, Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;

    [Display(Name = "N° Passeport")]
    public string NumeroPasseport { get; set; } = string.Empty;

    [Display(Name = "Date de naissance")]
    public DateTime DateNaissance { get; set; }

    public string NomComplet => $"{Prenom} {Nom}";
}
