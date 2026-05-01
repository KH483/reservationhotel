using Microsoft.AspNetCore.Mvc;
using reservationhotel.Filters;
using reservationhotel.Models;
using reservationhotel.Services;

namespace reservationhotel.Controllers.Admin;

/// <summary>Gestion centralisée des tarifs : prix chambres, services client, réductions</summary>
[RequireAdmin]
[Route("Admin/[controller]")]
public class TarifsAdminController : Controller
{
    private readonly PrixChambreService _prixChambres;
    private readonly ServiceClientService _servicesClient;
    private readonly RegleReductionService _reductions;

    public TarifsAdminController(PrixChambreService prixChambres,
        ServiceClientService servicesClient, RegleReductionService reductions)
    {
        _prixChambres = prixChambres; _servicesClient = servicesClient; _reductions = reductions;
    }

    // ── PAGE PRINCIPALE ──────────────────────────────────────────────
    [HttpGet(""), HttpGet("Index")]
    public IActionResult Index()
    {
        ViewBag.PrixChambres    = _prixChambres.ObtenirTous();
        ViewBag.ServicesClient  = _servicesClient.ObtenirTous();
        ViewBag.Reductions      = _reductions.ObtenirToutes();
        return View("~/Views/Admin/TarifsAdmin/Index.cshtml");
    }

    // ── PRIX CHAMBRES ────────────────────────────────────────────────
    [HttpPost("UpdatePrix"), ValidateAntiForgeryToken]
    public IActionResult UpdatePrix(int id, decimal prixBase, string description)
    {
        var p = _prixChambres.ObtenirParId(id);
        if (p == null) return NotFound();
        p.PrixBase = prixBase;
        p.Description = description;
        _prixChambres.Modifier(p);
        TempData["Success"] = "Prix mis à jour.";
        return Redirect("/Admin/TarifsAdmin");
    }

    // ── SERVICES CLIENT ──────────────────────────────────────────────
    [HttpGet("CreateService")]
    public IActionResult CreateService()
        => View("~/Views/Admin/TarifsAdmin/CreateService.cshtml", new ServiceClient());

    [HttpPost("CreateService"), ValidateAntiForgeryToken]
    public IActionResult CreateService(ServiceClient service)
    {
        _servicesClient.Ajouter(service);
        TempData["Success"] = "Service ajouté.";
        return Redirect("/Admin/TarifsAdmin");
    }

    [HttpGet("EditService/{id}")]
    public IActionResult EditService(int id)
    {
        var s = _servicesClient.ObtenirParId(id);
        if (s == null) return NotFound();
        return View("~/Views/Admin/TarifsAdmin/EditService.cshtml", s);
    }

    [HttpPost("EditService/{id}"), ValidateAntiForgeryToken]
    public IActionResult EditService(ServiceClient service)
    {
        _servicesClient.Modifier(service);
        TempData["Success"] = "Service modifié.";
        return Redirect("/Admin/TarifsAdmin");
    }

    [HttpPost("DeleteService/{id}"), ValidateAntiForgeryToken]
    public IActionResult DeleteService(int id)
    {
        _servicesClient.Supprimer(id);
        TempData["Success"] = "Service supprimé.";
        return Redirect("/Admin/TarifsAdmin");
    }

    // ── RÈGLES DE RÉDUCTION ──────────────────────────────────────────
    [HttpGet("CreateReduction")]
    public IActionResult CreateReduction()
        => View("~/Views/Admin/TarifsAdmin/CreateReduction.cshtml", new RegleReduction());

    [HttpPost("CreateReduction"), ValidateAntiForgeryToken]
    public IActionResult CreateReduction(RegleReduction regle)
    {
        _reductions.Ajouter(regle);
        TempData["Success"] = "Règle de réduction ajoutée.";
        return Redirect("/Admin/TarifsAdmin");
    }

    [HttpGet("EditReduction/{id}")]
    public IActionResult EditReduction(int id)
    {
        var r = _reductions.ObtenirParId(id);
        if (r == null) return NotFound();
        return View("~/Views/Admin/TarifsAdmin/EditReduction.cshtml", r);
    }

    [HttpPost("EditReduction/{id}"), ValidateAntiForgeryToken]
    public IActionResult EditReduction(RegleReduction regle)
    {
        _reductions.Modifier(regle);
        TempData["Success"] = "Règle modifiée.";
        return Redirect("/Admin/TarifsAdmin");
    }

    [HttpPost("DeleteReduction/{id}"), ValidateAntiForgeryToken]
    public IActionResult DeleteReduction(int id)
    {
        _reductions.Supprimer(id);
        TempData["Success"] = "Règle supprimée.";
        return Redirect("/Admin/TarifsAdmin");
    }
}
