using Microsoft.AspNetCore.Mvc;
using reservationhotel.Filters;
using reservationhotel.Services;

namespace reservationhotel.Controllers.Admin;

[RequireAdmin]
[Route("Admin/[controller]")]
public class FacturesAdminController : Controller
{
    private readonly FactureService _factures;
    private readonly ReservationService _reservations;
    private readonly ChambreService _chambres;
    private readonly UserService _users;
    private readonly HotelService _hotels;
    private readonly FacturePdfService _pdfService;
    private readonly ServiceClientService _servicesClient;

    public FacturesAdminController(FactureService factures, ReservationService reservations,
        ChambreService chambres, UserService users, HotelService hotels, FacturePdfService pdfService,
        ServiceClientService servicesClient)
    {
        _factures = factures; _reservations = reservations; _chambres = chambres;
        _users = users; _hotels = hotels; _pdfService = pdfService;
        _servicesClient = servicesClient;
    }

    [HttpGet(""), HttpGet("Index")]
    public IActionResult Index()
    {
        var list         = _factures.ObtenirToutes();
        var reservations = _reservations.ObtenirToutes();
        var chambres     = _chambres.ObtenirToutes();
        var hotels       = _hotels.ObtenirTous();
        var users        = _users.ObtenirTous()
            .ToDictionary(u => u.Id, u => u.NomComplet.Length > 0 ? u.NomComplet : u.Username);

        foreach (var f in list)
        {
            f.Reservation = reservations.FirstOrDefault(r => r.Id == f.ReservationId);
            if (f.Reservation != null)
            {
                f.Reservation.Chambre = chambres.FirstOrDefault(c => c.Id == f.Reservation.ChambreId);
                if (f.Reservation.Chambre != null)
                    f.Reservation.Chambre.Hotel = hotels.FirstOrDefault(h => h.Id == f.Reservation.Chambre.HotelId);
            }
        }

        var (totalTTC, nbPayees, encaisse) = _factures.Resume();
        ViewBag.TotalTTC = totalTTC;
        ViewBag.NbPayees = nbPayees;
        ViewBag.Encaisse = encaisse;
        ViewBag.Users    = users;
        return View("~/Views/Admin/FacturesAdmin/Index.cshtml", list);
    }

    [HttpPost("Payer"), ValidateAntiForgeryToken]
    public IActionResult Payer(int id)
    {
        _factures.MarquerPayee(id);
        TempData["Success"] = "Facture marquée comme payée.";
        return Redirect("/Admin/FacturesAdmin");
    }

    [HttpGet("Pdf/{id}")]
    public IActionResult Pdf(int id)
    {
        var facture = _factures.ObtenirParId(id);
        if (facture == null) return NotFound();

        var reservation = _reservations.ObtenirParId(facture.ReservationId);
        if (reservation == null) return NotFound();

        var chambre = _chambres.ObtenirParId(reservation.ChambreId);
        if (chambre == null) return NotFound();

        var hotel    = _hotels.ObtenirParId(chambre.HotelId);
        var user     = reservation.UserId.HasValue ? _users.ObtenirParId(reservation.UserId.Value) : null;

        // Recharger les services depuis ServicesClient (globaux)
        var serviceIds = reservation.ServicesIds
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => int.TryParse(s.Trim(), out int i) ? i : 0)
            .Where(i => i > 0).ToList();
        var services = _servicesClient.ObtenirParIds(serviceIds)
            .Select(s => new Models.ServiceHotel { Nom = s.Nom, Icone = s.Icone, PrixParNuit = s.PrixParNuit })
            .ToList();

        var pdf = _pdfService.Generer(facture, reservation, chambre, hotel, user, services);
        return File(pdf, "application/pdf", $"Facture_{facture.Id}.pdf");
    }
}
