using Microsoft.AspNetCore.Mvc;
using reservationhotel.Filters;
using reservationhotel.Models;
using reservationhotel.Services;

namespace reservationhotel.Controllers.Admin;

[RequireAdmin]
[Route("Admin/[controller]")]
public class ServicesAdminController : Controller
{
    private readonly ServiceHotelService _services;
    private readonly HotelService _hotels;

    public ServicesAdminController(ServiceHotelService services, HotelService hotels)
    {
        _services = services; _hotels = hotels;
    }

    [HttpGet("Hotel/{hotelId}")]
    public IActionResult Index(int hotelId)
    {
        var hotel = _hotels.ObtenirParId(hotelId);
        if (hotel == null) return NotFound();
        ViewBag.Hotel = hotel;
        return View("~/Views/Admin/ServicesAdmin/Index.cshtml", _services.ObtenirParHotel(hotelId));
    }

    [HttpGet("Create/{hotelId}")]
    public IActionResult Create(int hotelId)
    {
        ViewBag.Hotel = _hotels.ObtenirParId(hotelId);
        return View("~/Views/Admin/ServicesAdmin/Create.cshtml", new ServiceHotel { HotelId = hotelId });
    }

    [HttpPost("Create"), ValidateAntiForgeryToken]
    public IActionResult Create(ServiceHotel service)
    {
        _services.Ajouter(service);
        TempData["Success"] = "Service ajouté.";
        return Redirect($"/Admin/ServicesAdmin/Hotel/{service.HotelId}");
    }

    [HttpGet("Edit/{id}")]
    public IActionResult Edit(int id)
    {
        var s = _services.ObtenirParId(id);
        if (s == null) return NotFound();
        ViewBag.Hotel = _hotels.ObtenirParId(s.HotelId);
        return View("~/Views/Admin/ServicesAdmin/Edit.cshtml", s);
    }

    [HttpPost("Edit/{id}"), ValidateAntiForgeryToken]
    public IActionResult Edit(ServiceHotel service)
    {
        _services.Modifier(service);
        TempData["Success"] = "Service modifié.";
        return Redirect($"/Admin/ServicesAdmin/Hotel/{service.HotelId}");
    }

    [HttpPost("Delete/{id}"), ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var s = _services.ObtenirParId(id);
        if (s == null) return NotFound();
        int hotelId = s.HotelId;
        _services.Supprimer(id);
        TempData["Success"] = "Service supprimé.";
        return Redirect($"/Admin/ServicesAdmin/Hotel/{hotelId}");
    }
}
