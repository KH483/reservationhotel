using Microsoft.AspNetCore.Mvc;
using reservationhotel.Services;

namespace reservationhotel.Controllers;

public class AuthController : Controller
{
    private readonly UserService _users;
    public AuthController(UserService users) => _users = users;

    public IActionResult Login(string? returnUrl = null)
    {
        if (HttpContext.Session.GetInt32("UserId") != null)
            return RedirectToAction("Index", "Home");
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Login(string email, string password, string? returnUrl = null)
    {
        var user = _users.Login(email, password);
        if (user == null)
        {
            ModelState.AddModelError("", "Email ou mot de passe incorrect.");
            return View();
        }

        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserRole", user.Role);
        HttpContext.Session.SetString("UserName", user.NomComplet.Length > 0 ? user.NomComplet : user.Username);
        HttpContext.Session.SetString("UserEmail", user.Email);

        if (user.Role == "Admin")
            return Redirect("/Admin/Dashboard/Index");

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    public IActionResult Register() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Register(string username, string email, string password, string confirmPassword,
        string prenom, string nom, string telephone)
    {
        if (password != confirmPassword)
        {
            ModelState.AddModelError("", "Les mots de passe ne correspondent pas.");
            return View();
        }

        var user = _users.Register(username, email, password, prenom, nom, telephone);
        if (user == null)
        {
            ModelState.AddModelError("", "Cet email est déjà utilisé.");
            return View();
        }

        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserRole", user.Role);
        HttpContext.Session.SetString("UserName", user.NomComplet.Length > 0 ? user.NomComplet : user.Username);
        HttpContext.Session.SetString("UserEmail", user.Email);

        TempData["Success"] = "Compte créé avec succès. Bienvenue !";
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
