using Microsoft.AspNetCore.Mvc;
using reservationhotel.Filters;
using reservationhotel.Models;
using reservationhotel.Services;

namespace reservationhotel.Controllers.Admin;

[RequireAdmin]
[Route("Admin/[controller]")]
public class SaisonsAdminController : Controller
{
    private readonly SaisonService _saisons;
    public SaisonsAdminController(SaisonService saisons) => _saisons = saisons;

    [HttpGet(""), HttpGet("Index")]
    public IActionResult Index()
        => View("~/Views/Admin/SaisonsAdmin/Index.cshtml", _saisons.ObtenirToutes());

    [HttpGet("Create")]
    public IActionResult Create()
        => View("~/Views/Admin/SaisonsAdmin/Create.cshtml", new Saison());

    [HttpPost("Create"), ValidateAntiForgeryToken]
    public IActionResult Create(Saison saison)
    {
        _saisons.Ajouter(saison);
        TempData["Success"] = "Saison ajoutée.";
        return Redirect("/Admin/SaisonsAdmin");
    }

    [HttpGet("Edit/{id}")]
    public IActionResult Edit(int id)
    {
        var s = _saisons.ObtenirParId(id);
        if (s == null) return NotFound();
        return View("~/Views/Admin/SaisonsAdmin/Edit.cshtml", s);
    }

    [HttpPost("Edit/{id}"), ValidateAntiForgeryToken]
    public IActionResult Edit(Saison saison)
    {
        _saisons.Modifier(saison);
        TempData["Success"] = "Saison modifiée.";
        return Redirect("/Admin/SaisonsAdmin");
    }

    [HttpPost("Delete/{id}"), ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        _saisons.Supprimer(id);
        TempData["Success"] = "Saison supprimée.";
        return Redirect("/Admin/SaisonsAdmin");
    }
}
