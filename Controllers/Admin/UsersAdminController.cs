using Microsoft.AspNetCore.Mvc;
using reservationhotel.Filters;
using reservationhotel.Services;

namespace reservationhotel.Controllers.Admin;

[RequireAdmin]
[Route("Admin/[controller]")]
public class UsersAdminController : Controller
{
    private readonly UserService _users;
    public UsersAdminController(UserService users) => _users = users;

    [HttpGet(""), HttpGet("Index")]
    public IActionResult Index() => View("~/Views/Admin/UsersAdmin/Index.cshtml", _users.ObtenirTous());

    [HttpPost("ToggleRole"), ValidateAntiForgeryToken]
    public IActionResult ToggleRole(int id)
    {
        var user = _users.ObtenirParId(id);
        if (user == null) return NotFound();
        string newRole = user.Role == "Admin" ? "User" : "Admin";
        _users.ModifierRole(id, newRole);
        TempData["Success"] = $"Rôle changé en {newRole}.";
        return Redirect("/Admin/UsersAdmin");
    }

    [HttpPost("Supprimer"), ValidateAntiForgeryToken]
    public IActionResult Supprimer(int id)
    {
        int currentUserId = HttpContext.Session.GetInt32("UserId")!.Value;
        if (id == currentUserId)
        {
            TempData["Error"] = "Vous ne pouvez pas supprimer votre propre compte.";
            return Redirect("/Admin/UsersAdmin");
        }
        _users.Supprimer(id);
        TempData["Success"] = "Utilisateur supprimé.";
        return Redirect("/Admin/UsersAdmin");
    }
}
