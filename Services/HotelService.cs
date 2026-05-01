using Microsoft.Data.SqlClient;
using reservationhotel.Data;
using reservationhotel.Models;

namespace reservationhotel.Services;

public class HotelService
{
    private readonly DatabaseContext _db;
    public HotelService(DatabaseContext db) => _db = db;

    public void Ajouter(Hotel h)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Hotels (Nom, Adresse, Ville, Description, Etoiles, ImageUrl)
            VALUES (@nom, @adr, @ville, @desc, @etoiles, @img);
            SELECT SCOPE_IDENTITY();";
        cmd.Parameters.AddWithValue("@nom", h.Nom);
        cmd.Parameters.AddWithValue("@adr", (object?)h.Adresse ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ville", (object?)h.Ville ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@desc", (object?)h.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@etoiles", h.Etoiles);
        cmd.Parameters.AddWithValue("@img", (object?)h.ImageUrl ?? DBNull.Value);
        h.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Modifier(Hotel h)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"UPDATE Hotels SET Nom=@nom, Adresse=@adr, Ville=@ville,
                            Description=@desc, Etoiles=@etoiles, ImageUrl=@img WHERE Id=@id";
        cmd.Parameters.AddWithValue("@nom", h.Nom);
        cmd.Parameters.AddWithValue("@adr", (object?)h.Adresse ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@ville", (object?)h.Ville ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@desc", (object?)h.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@etoiles", h.Etoiles);
        cmd.Parameters.AddWithValue("@img", (object?)h.ImageUrl ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id", h.Id);
        cmd.ExecuteNonQuery();
    }

    public void Supprimer(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        // Delete in reverse FK order: Factures → Reservations → Chambres, Avis, ServicesHotel → Hotel
        cmd.CommandText = @"
            DELETE f FROM Factures f
                INNER JOIN Reservations r ON f.ReservationId = r.Id
                INNER JOIN Chambres c ON r.ChambreId = c.Id
            WHERE c.HotelId = @id;

            DELETE r FROM Reservations r
                INNER JOIN Chambres c ON r.ChambreId = c.Id
            WHERE c.HotelId = @id;

            DELETE FROM Chambres WHERE HotelId = @id;
            DELETE FROM Avis WHERE HotelId = @id;
            DELETE FROM ServicesHotel WHERE HotelId = @id;
            DELETE FROM Hotels WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Top N hôtels par nombre de réservations</summary>
    public List<(Hotel Hotel, int NbReservations)> TopParReservations(int top = 5)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = $@"
            SELECT TOP (@top) h.Id, h.Nom, h.Adresse, h.Ville, h.Description, h.Etoiles, h.ImageUrl,
                   COUNT(r.Id) AS NbRes
            FROM Hotels h
            INNER JOIN Chambres c ON c.HotelId = h.Id
            INNER JOIN Reservations r ON r.ChambreId = c.Id
            GROUP BY h.Id, h.Nom, h.Adresse, h.Ville, h.Description, h.Etoiles, h.ImageUrl
            ORDER BY NbRes DESC";
        cmd.Parameters.AddWithValue("@top", top);
        var result = new List<(Hotel, int)>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var h = new Hotel { Id = r.GetInt32(0), Nom = r.GetString(1),
                Adresse = r.IsDBNull(2) ? "" : r.GetString(2),
                Ville   = r.IsDBNull(3) ? "" : r.GetString(3),
                Description = r.IsDBNull(4) ? "" : r.GetString(4),
                Etoiles = r.GetInt32(5),
                ImageUrl = r.IsDBNull(6) ? "" : r.GetString(6) };
            result.Add((h, r.GetInt32(7)));
        }
        return result;
    }

    /// <summary>Top N hôtels par note moyenne des avis</summary>
    public List<(Hotel Hotel, double NoteMoyenne, int NbAvis)> TopParAvis(int top = 5)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = $@"
            SELECT TOP (@top) h.Id, h.Nom, h.Adresse, h.Ville, h.Description, h.Etoiles, h.ImageUrl,
                   AVG(CAST(a.Note AS FLOAT)) AS Moyenne, COUNT(a.Id) AS NbAvis
            FROM Hotels h
            INNER JOIN Avis a ON a.HotelId = h.Id
            GROUP BY h.Id, h.Nom, h.Adresse, h.Ville, h.Description, h.Etoiles, h.ImageUrl
            HAVING COUNT(a.Id) >= 1
            ORDER BY Moyenne DESC, NbAvis DESC";
        cmd.Parameters.AddWithValue("@top", top);
        var result = new List<(Hotel, double, int)>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var h = new Hotel { Id = r.GetInt32(0), Nom = r.GetString(1),
                Adresse = r.IsDBNull(2) ? "" : r.GetString(2),
                Ville   = r.IsDBNull(3) ? "" : r.GetString(3),
                Description = r.IsDBNull(4) ? "" : r.GetString(4),
                Etoiles = r.GetInt32(5),
                ImageUrl = r.IsDBNull(6) ? "" : r.GetString(6) };
            result.Add((h, Math.Round(r.GetDouble(7), 1), r.GetInt32(8)));
        }
        return result;
    }

    public List<Hotel> ObtenirTous()
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Hotels ORDER BY Nom";
        return Lire(cmd);
    }

    public Hotel? ObtenirParId(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Hotels WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return Lire(cmd).FirstOrDefault();
    }

    private static List<Hotel> Lire(SqlCommand cmd)
    {
        var list = new List<Hotel>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Hotel
            {
                Id = r.GetInt32(0), Nom = r.GetString(1),
                Adresse = r.IsDBNull(2) ? "" : r.GetString(2),
                Ville = r.IsDBNull(3) ? "" : r.GetString(3),
                Description = r.IsDBNull(4) ? "" : r.GetString(4),
                Etoiles = r.GetInt32(5),
                ImageUrl = r.IsDBNull(6) ? "" : r.GetString(6)
            });
        return list;
    }
}
