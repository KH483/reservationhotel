using Microsoft.AspNetCore.Mvc;
using reservationhotel.Filters;
using reservationhotel.Models;
using reservationhotel.Services;

namespace reservationhotel.Controllers.Admin;

[RequireAdmin]
[Route("Admin/[controller]")]
public class HotelsAdminController : Controller
{
    private readonly HotelService _hotels;
    private readonly ChambreService _chambres;
    private readonly IWebHostEnvironment _env;

    public HotelsAdminController(HotelService hotels, ChambreService chambres, IWebHostEnvironment env)
    {
        _hotels = hotels; _chambres = chambres; _env = env;
    }

    [HttpGet(""), HttpGet("Index")]
    public IActionResult Index() => View("~/Views/Admin/HotelsAdmin/Index.cshtml", _hotels.ObtenirTous());

    [HttpGet("Create")]
    public IActionResult Create() => View("~/Views/Admin/HotelsAdmin/Create.cshtml", new HotelAvecChambreViewModel());

    [HttpPost("Create"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HotelAvecChambreViewModel vm, IFormFile? imageFile)
    {
        if (!ModelState.IsValid) return View("~/Views/Admin/HotelsAdmin/Create.cshtml", vm);

        vm.Hotel.ImageUrl = await SauvegarderImage(imageFile, vm.Hotel.ImageUrl);
        _hotels.Ajouter(vm.Hotel);

        _chambres.Ajouter(new Chambre
        {
            HotelId     = vm.Hotel.Id,
            Numero      = vm.ChambreNumero,
            Type        = vm.ChambreType,
            PrixParNuit = vm.ChambrePrix,
            NombreLits  = vm.ChambreLits,
            Description = vm.ChambreDescription,
            Statut      = StatutChambre.Disponible
        });

        TempData["Success"] = "Hôtel et chambre ajoutés.";
        return Redirect("/Admin/HotelsAdmin");
    }

    [HttpGet("Edit/{id}")]
    public IActionResult Edit(int id)
    {
        var hotel = _hotels.ObtenirParId(id);
        if (hotel == null) return NotFound();
        return View("~/Views/Admin/HotelsAdmin/Edit.cshtml", hotel);
    }

    [HttpPost("Edit/{id}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Hotel hotel, IFormFile? imageFile)
    {
        if (!ModelState.IsValid) return View("~/Views/Admin/HotelsAdmin/Edit.cshtml", hotel);

        // Garder l'ancienne image si aucune nouvelle n'est uploadée
        if (imageFile != null && imageFile.Length > 0)
            hotel.ImageUrl = await SauvegarderImage(imageFile, null);
        // sinon on garde hotel.ImageUrl tel quel (champ hidden dans le form)

        _hotels.Modifier(hotel);
        TempData["Success"] = "Hôtel modifié.";
        return Redirect("/Admin/HotelsAdmin");
    }

    [HttpGet("Delete/{id}")]
    public IActionResult Delete(int id)
    {
        var hotel = _hotels.ObtenirParId(id);
        if (hotel == null) return NotFound();
        return View("~/Views/Admin/HotelsAdmin/Delete.cshtml", hotel);
    }

    [HttpPost("Delete/{id}"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var hotel = _hotels.ObtenirParId(id);
        if (hotel != null && !string.IsNullOrEmpty(hotel.ImageUrl))
            SupprimerImage(hotel.ImageUrl);

        _hotels.Supprimer(id);
        TempData["Success"] = "Hôtel supprimé.";
        return Redirect("/Admin/HotelsAdmin");
    }

    // --- Helpers ---

    private async Task<string> SauvegarderImage(IFormFile? file, string? urlActuelle)
    {
        if (file == null || file.Length == 0)
            return urlActuelle ?? string.Empty;

        var extensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!extensions.Contains(ext))
            return urlActuelle ?? string.Empty;

        var dossier = Path.Combine(_env.WebRootPath, "uploads", "hotels");
        Directory.CreateDirectory(dossier);

        var nomFichier = $"{Guid.NewGuid()}{ext}";
        var chemin = Path.Combine(dossier, nomFichier);

        using var stream = new FileStream(chemin, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/hotels/{nomFichier}";
    }

    private void SupprimerImage(string imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl) || imageUrl.StartsWith("http")) return;
        var chemin = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
        if (System.IO.File.Exists(chemin))
            System.IO.File.Delete(chemin);
    }
}
