using reservationhotel.Models;
using reservationhotel.Services;

namespace reservationhotel.Data;

public class DataSeeder
{
    private readonly HotelService _hotels;
    private readonly ChambreService _chambres;
    private readonly UserService _users;
    private readonly SaisonService _saisons;
    private readonly ServiceHotelService _servicesHotel;
    private readonly PrixChambreService _prixChambres;
    private readonly ServiceClientService _servicesClient;
    private readonly RegleReductionService _reductions;

    public DataSeeder(HotelService hotels, ChambreService chambres, UserService users,
        SaisonService saisons, ServiceHotelService servicesHotel,
        PrixChambreService prixChambres, ServiceClientService servicesClient,
        RegleReductionService reductions)
    {
        _hotels = hotels; _chambres = chambres; _users = users;
        _saisons = saisons; _servicesHotel = servicesHotel;
        _prixChambres = prixChambres; _servicesClient = servicesClient;
        _reductions = reductions;
    }

    public void Seed()
    {
        SeedSaisons();
        SeedPrixChambres();
        SeedServicesClient();
        SeedReductions();
        SeedHotels();
        SeedAdmin();
    }

    private void SeedSaisons()
    {
        if (_saisons.ObtenirToutes().Count > 0) return;
        _saisons.Ajouter(new Saison { Nom = "Basse saison",   Type = TypeSaison.BasseS,   DebutMMdd = "10-01", FinMMdd = "03-31", Coefficient = 0.80m });
        _saisons.Ajouter(new Saison { Nom = "Moyenne saison", Type = TypeSaison.MoyenneS, DebutMMdd = "04-01", FinMMdd = "05-31", Coefficient = 1.00m });
        _saisons.Ajouter(new Saison { Nom = "Haute saison",   Type = TypeSaison.HauteS,   DebutMMdd = "06-01", FinMMdd = "09-30", Coefficient = 1.50m });
    }

    private void SeedPrixChambres()
    {
        if (_prixChambres.ObtenirTous().Count > 0) return;
        _prixChambres.Ajouter(new PrixChambre { TypeChambre = TypeChambre.Simple,  PrixBase = 80m,  Description = "Chambre simple standard" });
        _prixChambres.Ajouter(new PrixChambre { TypeChambre = TypeChambre.Double,  PrixBase = 130m, Description = "Chambre double confort" });
        _prixChambres.Ajouter(new PrixChambre { TypeChambre = TypeChambre.Suite,   PrixBase = 250m, Description = "Suite luxe" });
        _prixChambres.Ajouter(new PrixChambre { TypeChambre = TypeChambre.Deluxe,  PrixBase = 350m, Description = "Chambre Deluxe premium" });
    }

    private void SeedServicesClient()
    {
        if (_servicesClient.ObtenirTous().Count > 0) return;
        _servicesClient.Ajouter(new ServiceClient { Nom = "Petit-dejeuner",    Icone = "🍳",  PrixParNuit = 20m,  Description = "Buffet petit-dejeuner inclus",          Actif = true });
        _servicesClient.Ajouter(new ServiceClient { Nom = "Demi-pension",      Icone = "🍽️",  PrixParNuit = 45m,  Description = "Petit-dejeuner + diner",                Actif = true });
        _servicesClient.Ajouter(new ServiceClient { Nom = "Pension complete",  Icone = "🍴",  PrixParNuit = 70m,  Description = "3 repas par jour inclus",               Actif = true });
        _servicesClient.Ajouter(new ServiceClient { Nom = "Acces piscine",     Icone = "🏊",  PrixParNuit = 15m,  Description = "Acces piscine et bains de soleil",      Actif = true });
        _servicesClient.Ajouter(new ServiceClient { Nom = "Spa & Hammam",      Icone = "💆",  PrixParNuit = 30m,  Description = "Acces spa, hammam et sauna",            Actif = true });
        _servicesClient.Ajouter(new ServiceClient { Nom = "Transport aeroport",Icone = "🚌",  PrixParNuit = 25m,  Description = "Navette aeroport - hotel",              Actif = true });
        _servicesClient.Ajouter(new ServiceClient { Nom = "Parking securise",  Icone = "🅿️",  PrixParNuit = 10m,  Description = "Parking couvert et securise",           Actif = true });
        _servicesClient.Ajouter(new ServiceClient { Nom = "Salle de sport",    Icone = "🏋️",  PrixParNuit = 15m,  Description = "Acces salle de fitness",                Actif = true });
        _servicesClient.Ajouter(new ServiceClient { Nom = "Service en chambre",Icone = "🛎️",  PrixParNuit = 10m,  Description = "Room service disponible 24h/24",        Actif = true });
        _servicesClient.Ajouter(new ServiceClient { Nom = "Baby-sitting",      Icone = "👶",  PrixParNuit = 20m,  Description = "Service baby-sitting sur demande",      Actif = true });
        _servicesClient.Ajouter(new ServiceClient { Nom = "WiFi",              Icone = "📶",  PrixParNuit = 0m,   Description = "WiFi haut debit inclus gratuitement",   Actif = true });
        _servicesClient.Ajouter(new ServiceClient { Nom = "Tennis",            Icone = "🎾",  PrixParNuit = 20m,  Description = "Acces courts de tennis",                Actif = true });
    }

    private void SeedReductions()
    {
        if (_reductions.ObtenirToutes().Count > 0) return;
        _reductions.Ajouter(new RegleReduction { NuitsMin = 7,  PourcentageReduction = 5m,  Description = "Sejour 7+ nuits : -5%" });
        _reductions.Ajouter(new RegleReduction { NuitsMin = 14, PourcentageReduction = 10m, Description = "Sejour 14+ nuits : -10%" });
        _reductions.Ajouter(new RegleReduction { NuitsMin = 30, PourcentageReduction = 15m, Description = "Sejour 30+ nuits : -15%" });
    }

    private void SeedHotels()
    {
        if (_hotels.ObtenirTous().Count > 0) return;

        var h1 = new Hotel { Nom = "Hotel Le Mediterranee", Adresse = "12 Rue de la Mer", Ville = "Tunis",
            Description = "Hotel de luxe face a la mer.", Etoiles = 5,
            ImageUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=600" };
        var h2 = new Hotel { Nom = "Hotel Atlas", Adresse = "45 Avenue Habib Bourguiba", Ville = "Sousse",
            Description = "Hotel moderne au coeur de la ville.", Etoiles = 4,
            ImageUrl = "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa?w=600" };
        _hotels.Ajouter(h1);
        _hotels.Ajouter(h2);

        // Chambres h1
        _chambres.Ajouter(new Chambre { Numero = "101", Type = TypeChambre.Simple,  PrixParNuit = 80m,  NombreLits = 1, Description = "Vue sur jardin",       HotelId = h1.Id });
        _chambres.Ajouter(new Chambre { Numero = "102", Type = TypeChambre.Double,  PrixParNuit = 130m, NombreLits = 2, Description = "Vue sur mer",           HotelId = h1.Id });
        _chambres.Ajouter(new Chambre { Numero = "201", Type = TypeChambre.Suite,   PrixParNuit = 250m, NombreLits = 2, Description = "Suite avec jacuzzi",    HotelId = h1.Id });
        _chambres.Ajouter(new Chambre { Numero = "202", Type = TypeChambre.Deluxe,  PrixParNuit = 350m, NombreLits = 3, Description = "Deluxe panoramique",    HotelId = h1.Id });

        // Chambres h2
        _chambres.Ajouter(new Chambre { Numero = "101", Type = TypeChambre.Simple,  PrixParNuit = 60m,  NombreLits = 1, Description = "Chambre standard",     HotelId = h2.Id });
        _chambres.Ajouter(new Chambre { Numero = "102", Type = TypeChambre.Double,  PrixParNuit = 95m,  NombreLits = 2, Description = "Vue sur piscine",       HotelId = h2.Id });
        _chambres.Ajouter(new Chambre { Numero = "201", Type = TypeChambre.Suite,   PrixParNuit = 180m, NombreLits = 2, Description = "Suite prestige",        HotelId = h2.Id });
    }

    private void SeedAdmin()
    {
        _users.CreerAdmin("admin", "admin@hotel.com", "Admin123!");
    }
}
