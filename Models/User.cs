using System.ComponentModel.DataAnnotations;

namespace reservationhotel.Models;

public class User
{
    public int Id { get; set; }

    [Required, Display(Name = "Nom d'utilisateur")]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    [Display(Name = "Rôle")]
    public string Role { get; set; } = "User"; // "Admin" ou "User"

    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Téléphone")]
    public string Telephone { get; set; } = string.Empty;

    public string NomComplet => $"{Prenom} {Nom}".Trim();
}
