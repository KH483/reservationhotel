using Microsoft.AspNetCore.Mvc;
using reservationhotel.Filters;
using reservationhotel.Services;

namespace reservationhotel.Controllers.Admin;

[RequireAdmin]
[Route("Admin/[controller]")]
public class DashboardController : Controller
{
    private readonly ReservationService _reservations;
    private readonly ChambreService _chambres;
    private readonly FactureService _factures;
    private readonly UserService _users;
    private readonly HotelService _hotels;
    private readonly SaisonService _saisons;
    private readonly AvisService _avis;

    public DashboardController(ReservationService reservations, ChambreService chambres,
        FactureService factures, UserService users, HotelService hotels, SaisonService saisons,
        AvisService avis)
    {
        _reservations = reservations; _chambres = chambres;
        _factures = factures; _users = users; _hotels = hotels; _saisons = saisons;
        _avis = avis;
    }

    [HttpGet(""), HttpGet("Index")]
    public IActionResult Index()
    {
        var (totalTTC, nbPayees, encaisse) = _factures.Resume();
        ViewBag.TotalReservations    = _reservations.ObtenirToutes().Count;
        ViewBag.TotalChambres        = _chambres.ObtenirToutes().Count;
        ViewBag.ChambresDisponibles  = _chambres.ObtenirToutes().Count(c => c.Statut == Models.StatutChambre.Disponible);
        ViewBag.TotalUsers           = _users.ObtenirTous().Count;
        ViewBag.TotalHotels          = _hotels.ObtenirTous().Count;
        ViewBag.TotalTTC             = totalTTC;
        ViewBag.NbPayees             = nbPayees;
        ViewBag.Encaisse             = encaisse;
        ViewBag.DernieresReservations = _reservations.ObtenirToutes().Take(5).ToList();
        ViewBag.Saisons              = _saisons.ObtenirToutes();
        ViewBag.TopHotelsReservations = _hotels.TopParReservations(5);
        ViewBag.TopHotelsAvis         = _avis.TopHotelsAvecAvis(5);
        return View("~/Views/Admin/Dashboard/Index.cshtml");
    }
}
