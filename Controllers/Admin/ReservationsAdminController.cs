using Microsoft.AspNetCore.Mvc;
using reservationhotel.Filters;
using reservationhotel.Services;

namespace reservationhotel.Controllers.Admin;

[RequireAdmin]
[Route("Admin/[controller]")]
public class ReservationsAdminController : Controller
{
    private readonly ReservationService _reservations;
    private readonly ChambreService _chambres;
    private readonly UserService _users;
    private readonly HotelService _hotels;

    public ReservationsAdminController(ReservationService reservations, ChambreService chambres,
        UserService users, HotelService hotels)
    {
        _reservations = reservations; _chambres = chambres; _users = users; _hotels = hotels;
    }

    [HttpGet(""), HttpGet("Index")]
    public IActionResult Index()
    {
        var list = _reservations.ObtenirToutes();
        var chambres = _chambres.ObtenirToutes();
        var hotels = _hotels.ObtenirTous();
        foreach (var r in list)
        {
            r.Chambre = chambres.FirstOrDefault(c => c.Id == r.ChambreId);
            if (r.Chambre != null)
                r.Chambre.Hotel = hotels.FirstOrDefault(h => h.Id == r.Chambre.HotelId);
        }
        ViewBag.Users = _users.ObtenirTous().ToDictionary(u => u.Id,
            u => u.NomComplet.Length > 0 ? u.NomComplet : u.Username);
        return View("~/Views/Admin/ReservationsAdmin/Index.cshtml", list);
    }

    [HttpGet("Details/{id}")]
    public IActionResult Details(int id)
    {
        var r = _reservations.ObtenirParId(id);
        if (r == null) return NotFound();
        r.Chambre = _chambres.ObtenirParId(r.ChambreId);
        if (r.Chambre != null) r.Chambre.Hotel = _hotels.ObtenirParId(r.Chambre.HotelId);
        ViewBag.User = r.UserId.HasValue ? _users.ObtenirParId(r.UserId.Value) : null;
        return View("~/Views/Admin/ReservationsAdmin/Details.cshtml", r);
    }

    [HttpPost("Annuler"), ValidateAntiForgeryToken]
    public IActionResult Annuler(int id)
    {
        _reservations.Annuler(id);
        TempData["Success"] = "Réservation annulée.";
        return Redirect("/Admin/ReservationsAdmin");
    }
}
