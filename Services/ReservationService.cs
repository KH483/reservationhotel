using System.Text.Json;
using Microsoft.Data.SqlClient;
using reservationhotel.Data;
using reservationhotel.Models;

namespace reservationhotel.Services;

public class ReservationService
{
    private readonly DatabaseContext _db;
    private readonly ChambreService _chambres;
    private readonly FactureService _factures;
    private readonly CalculPrixService _calculPrix;

    public ReservationService(DatabaseContext db, ChambreService chambres,
        FactureService factures, CalculPrixService calculPrix)
    {
        _db = db; _chambres = chambres; _factures = factures; _calculPrix = calculPrix;
    }

    public Reservation Creer(int chambreId, DateTime arrivee, DateTime depart,
        string observations = "", int? userId = null, int clientId = 0,
        List<int>? serviceIds = null)
    {
        var chambre = _chambres.ObtenirParId(chambreId)
            ?? throw new Exception("Chambre introuvable.");
        int nuits = (depart - arrivee).Days;
        if (nuits <= 0) throw new Exception("La date de départ doit être après la date d'arrivée.");

        serviceIds ??= new List<int>();

        // Calcul détaillé du prix avec services de l'hôtel
        var detail = _calculPrix.Calculer(chambre.Type, arrivee, depart, serviceIds, chambre.HotelId);
        string detailJson = JsonSerializer.Serialize(detail);
        string servicesStr = string.Join(",", serviceIds);

        var reservation = new Reservation
        {
            ClientId = clientId, ChambreId = chambreId, UserId = userId,
            DateArrivee = arrivee, DateDepart = depart,
            Statut = StatutReservation.Confirmee,
            MontantTotal = Math.Round(detail.PrixFinal, 2),
            Observations = observations,
            ServicesIds = servicesStr,
            DetailPrixJson = detailJson
        };

        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Reservations
                (ClientId, ChambreId, DateArrivee, DateDepart, Statut, MontantTotal,
                 Observations, UserId, ServicesIds, DetailPrixJson)
            VALUES
                (@cliId, @chaId, @arrivee, @depart, @statut, @montant,
                 @obs, @uid, @sids, @djson);
            SELECT SCOPE_IDENTITY();";
        cmd.Parameters.AddWithValue("@cliId",  clientId);
        cmd.Parameters.AddWithValue("@chaId",  chambreId);
        cmd.Parameters.AddWithValue("@arrivee", arrivee.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@depart",  depart.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@statut",  (int)StatutReservation.Confirmee);
        cmd.Parameters.AddWithValue("@montant", reservation.MontantTotal);
        cmd.Parameters.AddWithValue("@obs",     (object?)observations ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@uid",     userId.HasValue ? userId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@sids",    servicesStr);
        cmd.Parameters.AddWithValue("@djson",   detailJson);
        reservation.Id = Convert.ToInt32(cmd.ExecuteScalar());

        _chambres.MettreAJourStatut(chambreId, StatutChambre.Occupee);
        _factures.Generer(reservation);
        return reservation;
    }

    public DetailPrix? ObtenirDetail(Reservation r)
    {
        if (string.IsNullOrEmpty(r.DetailPrixJson)) return null;
        try { return JsonSerializer.Deserialize<DetailPrix>(r.DetailPrixJson); }
        catch { return null; }
    }

    public void Annuler(int id)
    {
        var r = ObtenirParId(id) ?? throw new Exception("Réservation introuvable.");

        // Vérifier que l'annulation est faite au moins 2 jours avant l'arrivée
        int joursAvantArrivee = (r.DateArrivee.Date - DateTime.Today).Days;
        if (joursAvantArrivee < 2)
            throw new Exception($"Annulation impossible : l'arrivée est dans {joursAvantArrivee} jour(s). L'annulation doit être effectuée au moins 2 jours avant la date d'arrivée.");

        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "UPDATE Reservations SET Statut = @statut WHERE Id = @id";
        cmd.Parameters.AddWithValue("@statut", (int)StatutReservation.Annulee);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
        _chambres.MettreAJourStatut(r.ChambreId, StatutChambre.Disponible);
    }

    public List<Reservation> ObtenirToutes()
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Reservations ORDER BY DateArrivee DESC";
        return Lire(cmd);
    }

    public List<Reservation> ObtenirParUser(int userId)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Reservations WHERE UserId = @uid ORDER BY DateArrivee DESC";
        cmd.Parameters.AddWithValue("@uid", userId);
        return Lire(cmd);
    }

    public Reservation? ObtenirParId(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Reservations WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return Lire(cmd).FirstOrDefault();
    }

    private static List<Reservation> Lire(SqlCommand cmd)
    {
        var list = new List<Reservation>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Reservation
            {
                Id = r.GetInt32(0), ClientId = r.GetInt32(1), ChambreId = r.GetInt32(2),
                DateArrivee = DateTime.Parse(r.GetString(3)),
                DateDepart  = DateTime.Parse(r.GetString(4)),
                Statut      = (StatutReservation)r.GetInt32(5),
                MontantTotal = r.GetDecimal(6),
                Observations = r.IsDBNull(7) ? "" : r.GetString(7),
                UserId       = r.IsDBNull(8) ? null : r.GetInt32(8),
                ServicesIds  = r.IsDBNull(9) ? "" : r.GetString(9),
                DetailPrixJson = r.IsDBNull(10) ? "" : r.GetString(10)
            });
        return list;
    }
}
