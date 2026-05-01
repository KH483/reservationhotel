using Microsoft.AspNetCore.Mvc;
using reservationhotel.Filters;
using reservationhotel.Models;
using reservationhotel.Services;

namespace reservationhotel.Controllers.Admin;

[RequireAdmin]
[Route("Admin/[controller]")]
public class ChambresAdminController : Controller
{
    private readonly ChambreService _chambres;
    private readonly HotelService _hotels;

    public ChambresAdminController(ChambreService chambres, HotelService hotels)
    {
        _chambres = chambres; _hotels = hotels;
    }

    [HttpGet(""), HttpGet("Index")]
    public IActionResult Index()
    {
        var chambres = _chambres.ObtenirToutes();
        var hotels = _hotels.ObtenirTous();
        foreach (var c in chambres)
            c.Hotel = hotels.FirstOrDefault(h => h.Id == c.HotelId);
        return View("~/Views/Admin/ChambresAdmin/Index.cshtml", chambres);
    }

    [HttpGet("Create")]
    public IActionResult Create()
    {
        ViewBag.Hotels = _hotels.ObtenirTous();
        return View("~/Views/Admin/ChambresAdmin/Create.cshtml", new Chambre());
    }

    [HttpPost("Create"), ValidateAntiForgeryToken]
    public IActionResult Create(Chambre chambre)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Hotels = _hotels.ObtenirTous();
            return View("~/Views/Admin/ChambresAdmin/Create.cshtml", chambre);
        }
        _chambres.Ajouter(chambre);
        TempData["Success"] = "Chambre ajoutée.";
        return Redirect("/Admin/ChambresAdmin");
    }

    [HttpGet("Edit/{id}")]
    public IActionResult Edit(int id)
    {
        var chambre = _chambres.ObtenirParId(id);
        if (chambre == null) return NotFound();
        ViewBag.Hotels = _hotels.ObtenirTous();
        return View("~/Views/Admin/ChambresAdmin/Edit.cshtml", chambre);
    }

    [HttpPost("Edit/{id}"), ValidateAntiForgeryToken]
    public IActionResult Edit(Chambre chambre)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Hotels = _hotels.ObtenirTous();
            return View("~/Views/Admin/ChambresAdmin/Edit.cshtml", chambre);
        }
        _chambres.Modifier(chambre);
        TempData["Success"] = "Chambre modifiée.";
        return Redirect("/Admin/ChambresAdmin");
    }

    [HttpGet("Delete/{id}")]
    public IActionResult Delete(int id)
    {
        var chambre = _chambres.ObtenirParId(id);
        if (chambre == null) return NotFound();
        chambre.Hotel = _hotels.ObtenirParId(chambre.HotelId);
        return View("~/Views/Admin/ChambresAdmin/Delete.cshtml", chambre);
    }

    [HttpPost("Delete/{id}"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        _chambres.Supprimer(id);
        TempData["Success"] = "Chambre supprimée.";
        return Redirect("/Admin/ChambresAdmin");
    }
}
