using Microsoft.AspNetCore.Mvc;
using reservationhotel.Filters;
using reservationhotel.Services;

namespace reservationhotel.Controllers.Admin;

[RequireAdmin]
[Route("Admin/[controller]")]
public class AvisAdminController : Controller
{
    private readonly AvisService _avis;
    private readonly HotelService _hotels;
    private readonly UserService _users;

    public AvisAdminController(AvisService avis, HotelService hotels, UserService users)
    {
        _avis = avis; _hotels = hotels; _users = users;
    }

    [HttpGet(""), HttpGet("Index")]
    public IActionResult Index()
    {
        var hotels = _hotels.ObtenirTous();
        var allAvis = hotels.SelectMany(h =>
        {
            var avisList = _avis.ObtenirParHotel(h.Id);
            foreach (var a in avisList)
            {
                a.Hotel = h;
                a.User  = _users.ObtenirParId(a.UserId);
            }
            return avisList;
        }).OrderByDescending(a => a.DateAvis).ToList();

        return View("~/Views/Admin/AvisAdmin/Index.cshtml", allAvis);
    }

    [HttpPost("Supprimer/{id}"), ValidateAntiForgeryToken]
    public IActionResult Supprimer(int id)
    {
        _avis.Supprimer(id);
        TempData["Success"] = "Avis supprimé.";
        return Redirect("/Admin/AvisAdmin");
    }
}
