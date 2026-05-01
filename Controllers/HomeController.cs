using Microsoft.AspNetCore.Mvc;
using reservationhotel.Models;
using reservationhotel.Services;

namespace reservationhotel.Controllers;

public class HomeController : Controller
{
    private readonly HotelService _hotels;
    private readonly ChambreService _chambres;
    private readonly ReservationService _reservations;
    private readonly FactureService _factures;
    private readonly FacturePdfService _pdfService;
    private readonly UserService _users;
    private readonly SaisonService _saisons;
    private readonly ServiceHotelService _servicesHotel;
    private readonly ServiceClientService _servicesClient;
    private readonly CalculPrixService _calculPrix;
    private readonly RegleReductionService _reductions;
    private readonly AvisService _avis;

    public HomeController(HotelService hotels, ChambreService chambres,
        ReservationService reservations, FactureService factures,
        FacturePdfService pdfService, UserService users,
        SaisonService saisons, ServiceHotelService servicesHotel,
        ServiceClientService servicesClient, CalculPrixService calculPrix,
        RegleReductionService reductions, AvisService avis)
    {
        _hotels = hotels; _chambres = chambres;
        _reservations = reservations; _factures = factures;
        _pdfService = pdfService; _users = users;
        _saisons = saisons; _servicesHotel = servicesHotel;
        _servicesClient = servicesClient; _calculPrix = calculPrix;
        _reductions = reductions; _avis = avis;
    }

    public IActionResult Index(string? ville, int? etoiles)
    {
        var hotels = _hotels.ObtenirTous();
        if (!string.IsNullOrEmpty(ville))
            hotels = hotels.Where(h => h.Ville.Contains(ville, StringComparison.OrdinalIgnoreCase)).ToList();
        if (etoiles.HasValue)
            hotels = hotels.Where(h => h.Etoiles == etoiles.Value).ToList();
        ViewBag.Ville = ville;
        ViewBag.Etoiles = etoiles;
        return View(hotels);
    }

    public IActionResult Hotel(int id, DateTime? arrivee, DateTime? depart)
    {
        var hotel = _hotels.ObtenirParId(id);
        if (hotel == null) return NotFound();

        var dateArrivee = arrivee ?? DateTime.Today;
        var dateDepart  = depart  ?? DateTime.Today.AddDays(1);

        hotel.Chambres = _chambres.ObtenirDisponibles(dateArrivee, dateDepart, id);
        hotel.Services  = _servicesHotel.ObtenirParHotel(id);

        decimal coef     = _saisons.ObtenirCoefficientMoyen(dateArrivee, dateDepart);
        var saisonActive = _saisons.ObtenirToutes().FirstOrDefault(s => s.EstActive(dateArrivee));

        // Avis
        var avisList    = _avis.ObtenirParHotel(id);
        var noteMoyenne = _avis.NoteMoyenne(id);
        int? userId     = HttpContext.Session.GetInt32("UserId");

        // Charger les noms des utilisateurs pour les avis
        var usersDict = _users.ObtenirTous().ToDictionary(u => u.Id, u => u.NomComplet.Length > 0 ? u.NomComplet : u.Username);
        foreach (var a in avisList)
            a.User = _users.ObtenirParId(a.UserId);

        bool dejaEvalue = userId.HasValue && _avis.ADejaEvalue(id, userId.Value);
        // Vérifier si le client a déjà séjourné dans cet hôtel
        bool aSejourne = userId.HasValue && _reservations.ObtenirParUser(userId.Value)
            .Any(r => _chambres.ObtenirParId(r.ChambreId)?.HotelId == id
                   && r.DateDepart < DateTime.Today
                   && r.Statut == StatutReservation.Confirmee);

        ViewBag.Arrivee         = dateArrivee.ToString("yyyy-MM-dd");
        ViewBag.Depart          = dateDepart.ToString("yyyy-MM-dd");
        ViewBag.Coefficient     = coef;
        ViewBag.SaisonActive    = saisonActive;
        ViewBag.Services        = _servicesClient.ObtenirTous(seulementActifs: true); // services globaux
        ViewBag.ReglesReduction = _reductions.ObtenirToutes();
        ViewBag.Avis            = avisList;
        ViewBag.NoteMoyenne     = noteMoyenne;
        ViewBag.DejaEvalue      = dejaEvalue;
        ViewBag.PeutEvaluer     = userId.HasValue && aSejourne && !dejaEvalue;

        return View(hotel);
    }

    [HttpPost, ValidateAntiForgeryToken, Filters.RequireAuth]
    public IActionResult AjouterAvis(int hotelId, int note, string commentaire)
    {
        int userId = HttpContext.Session.GetInt32("UserId")!.Value;

        if (_avis.ADejaEvalue(hotelId, userId))
        {
            TempData["Error"] = "Vous avez déjà évalué cet hôtel.";
            return RedirectToAction(nameof(Hotel), new { id = hotelId });
        }

        if (note < 1 || note > 5)
        {
            TempData["Error"] = "La note doit être entre 1 et 5.";
            return RedirectToAction(nameof(Hotel), new { id = hotelId });
        }

        if (string.IsNullOrWhiteSpace(commentaire))
        {
            TempData["Error"] = "Le commentaire ne peut pas être vide.";
            return RedirectToAction(nameof(Hotel), new { id = hotelId });
        }

        _avis.Ajouter(new Avis
        {
            HotelId     = hotelId,
            UserId      = userId,
            Note        = note,
            Commentaire = commentaire.Trim(),
            DateAvis    = DateTime.Now
        });

        TempData["Success"] = "Votre avis a été publié. Merci !";
        return RedirectToAction(nameof(Hotel), new { id = hotelId });
    }

    [Filters.RequireAuth]
    public IActionResult Reserver(int chambreId, string arrivee, string depart)
    {
        // Rediriger vers la page hotel avec les paramètres
        var chambre = _chambres.ObtenirParId(chambreId);
        if (chambre == null) return NotFound();
        return RedirectToAction(nameof(Hotel), new { id = chambre.HotelId, arrivee, depart });
    }

    [HttpPost, ValidateAntiForgeryToken, Filters.RequireAuth]
    public IActionResult Reserver(int chambreId, DateTime dateArrivee, DateTime dateDepart,
        string observations, List<int>? servicesChoisis)
    {
        int userId = HttpContext.Session.GetInt32("UserId")!.Value;
        try
        {
            var r = _reservations.Creer(chambreId, dateArrivee, dateDepart,
                observations ?? "", userId, serviceIds: servicesChoisis ?? new List<int>());
            TempData["Success"] = $"Reservation confirmee ! Total : {r.MontantTotal:F2} DT";
            return RedirectToAction(nameof(MesReservations));
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            var chambre = _chambres.ObtenirParId(chambreId);
            return RedirectToAction(nameof(Hotel), new {
                id = chambre?.HotelId ?? 0,
                arrivee = dateArrivee.ToString("yyyy-MM-dd"),
                depart  = dateDepart.ToString("yyyy-MM-dd")
            });
        }
    }

    [Filters.RequireAuth]
    public IActionResult MesReservations()
    {
        int userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var reservations = _reservations.ObtenirParUser(userId);
        foreach (var r in reservations)
            r.Chambre = _chambres.ObtenirParId(r.ChambreId);
        return View(reservations);
    }

    [HttpPost, ValidateAntiForgeryToken, Filters.RequireAuth]
    public IActionResult AnnulerReservation(int id)
    {
        int userId = HttpContext.Session.GetInt32("UserId")!.Value;
        var r = _reservations.ObtenirParId(id);
        if (r == null || r.UserId != userId) return Forbid();
        try
        {
            _reservations.Annuler(id);
            TempData["Success"] = "Réservation annulée avec succès.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(MesReservations));
    }

    [Filters.RequireAuth]
    public IActionResult MesFactures()
    {
        int userId = HttpContext.Session.GetInt32("UserId")!.Value;

        // Toutes les réservations de cet utilisateur
        var reservations = _reservations.ObtenirParUser(userId);

        // Charger chambre + hôtel pour chaque réservation
        foreach (var r in reservations)
        {
            r.Chambre = _chambres.ObtenirParId(r.ChambreId);
            if (r.Chambre != null)
                r.Chambre.Hotel = _hotels.ObtenirParId(r.Chambre.HotelId);
        }

        // Récupérer les factures liées à ces réservations
        var toutesFactures = _factures.ObtenirToutes();
        var factures = toutesFactures
            .Where(f => reservations.Any(r => r.Id == f.ReservationId))
            .ToList();

        // Lier chaque facture à sa réservation (déjà enrichie)
        foreach (var f in factures)
            f.Reservation = reservations.FirstOrDefault(r => r.Id == f.ReservationId);

        return View(factures);
    }

    // Télécharger sa propre facture en PDF
    [Filters.RequireAuth]
    public IActionResult TelechargerFacturePdf(int id)
    {
        int userId = HttpContext.Session.GetInt32("UserId")!.Value;

        var facture = _factures.ObtenirParId(id);
        if (facture == null) return NotFound();

        var reservation = _reservations.ObtenirParId(facture.ReservationId);
        if (reservation == null || reservation.UserId != userId) return Forbid();

        var chambre = _chambres.ObtenirParId(reservation.ChambreId);
        if (chambre == null) return NotFound();

        var hotel = _hotels.ObtenirParId(chambre.HotelId);
        var user  = _users.ObtenirParId(userId);

        // Recharger les services depuis ServicesClient (globaux)
        var serviceIds = reservation.ServicesIds
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => int.TryParse(s.Trim(), out int i) ? i : 0)
            .Where(i => i > 0).ToList();
        var services = _servicesClient.ObtenirParIds(serviceIds)
            .Select(s => new ServiceHotel { Nom = s.Nom, Icone = s.Icone, PrixParNuit = s.PrixParNuit })
            .ToList();

        var pdf = _pdfService.Generer(facture, reservation, chambre, hotel, user, services);
        return File(pdf, "application/pdf", $"Facture_{facture.Id}.pdf");
    }

    public IActionResult Error() => View(new Models.ErrorViewModel
    {
        RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
    });
}
