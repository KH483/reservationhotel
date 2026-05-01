using Microsoft.Data.SqlClient;
using reservationhotel.Data;
using reservationhotel.Models;

namespace reservationhotel.Services;

public class AvisService
{
    private readonly DatabaseContext _db;
    public AvisService(DatabaseContext db) => _db = db;

    public void Ajouter(Avis avis)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"INSERT INTO Avis (HotelId, UserId, Note, Commentaire, DateAvis)
                            VALUES (@hid, @uid, @note, @com, @date);
                            SELECT SCOPE_IDENTITY();";
        cmd.Parameters.AddWithValue("@hid",  avis.HotelId);
        cmd.Parameters.AddWithValue("@uid",  avis.UserId);
        cmd.Parameters.AddWithValue("@note", avis.Note);
        cmd.Parameters.Add("@com", System.Data.SqlDbType.NVarChar, 1000).Value = avis.Commentaire;
        cmd.Parameters.AddWithValue("@date", avis.DateAvis.ToString("yyyy-MM-dd HH:mm:ss"));
        avis.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Supprimer(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Avis WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public List<Avis> ObtenirParHotel(int hotelId)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Avis WHERE HotelId = @hid ORDER BY DateAvis DESC";
        cmd.Parameters.AddWithValue("@hid", hotelId);
        return Lire(cmd);
    }

    public bool ADejaEvalue(int hotelId, int userId)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Avis WHERE HotelId = @hid AND UserId = @uid";
        cmd.Parameters.AddWithValue("@hid", hotelId);
        cmd.Parameters.AddWithValue("@uid", userId);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    /// <summary>
    /// Retourne les N meilleurs hôtels par note moyenne,
    /// avec tous leurs avis (commentaire + auteur + note + date).
    /// </summary>
    public List<(Models.Hotel Hotel, double NoteMoyenne, int NbAvis, List<Avis> Avis)> TopHotelsAvecAvis(int top = 5)
    {
        // 1. Récupérer les top hôtels par note moyenne
        using var cmdH = _db.Connection.CreateCommand();
        cmdH.CommandText = $@"
            SELECT TOP (@top)
                h.Id, h.Nom, h.Adresse, h.Ville, h.Description, h.Etoiles, h.ImageUrl,
                AVG(CAST(a.Note AS FLOAT)) AS Moyenne,
                COUNT(a.Id) AS NbAvis
            FROM Hotels h
            INNER JOIN Avis a ON a.HotelId = h.Id
            GROUP BY h.Id, h.Nom, h.Adresse, h.Ville, h.Description, h.Etoiles, h.ImageUrl
            ORDER BY Moyenne DESC, NbAvis DESC";
        cmdH.Parameters.AddWithValue("@top", top);

        var hotels = new List<(Models.Hotel, double, int)>();
        using (var r = cmdH.ExecuteReader())
            while (r.Read())
                hotels.Add((
                    new Models.Hotel {
                        Id = r.GetInt32(0), Nom = r.GetString(1),
                        Adresse = r.IsDBNull(2) ? "" : r.GetString(2),
                        Ville   = r.IsDBNull(3) ? "" : r.GetString(3),
                        Description = r.IsDBNull(4) ? "" : r.GetString(4),
                        Etoiles = r.GetInt32(5),
                        ImageUrl = r.IsDBNull(6) ? "" : r.GetString(6)
                    },
                    Math.Round(r.GetDouble(7), 1),
                    r.GetInt32(8)
                ));

        // 2. Pour chaque hôtel, charger ses avis avec le nom du client
        var result = new List<(Models.Hotel, double, int, List<Avis>)>();
        foreach (var (hotel, moyenne, nbAvis) in hotels)
        {
            using var cmdA = _db.Connection.CreateCommand();
            cmdA.CommandText = @"
                SELECT a.Id, a.HotelId, a.UserId, a.Note, a.Commentaire, a.DateAvis,
                       u.Prenom, u.Nom
                FROM Avis a
                LEFT JOIN Users u ON u.Id = a.UserId
                WHERE a.HotelId = @hid
                ORDER BY a.DateAvis DESC";
            cmdA.Parameters.AddWithValue("@hid", hotel.Id);

            var avis = new List<Avis>();
            using var ra = cmdA.ExecuteReader();
            while (ra.Read())
            {
                var av = new Avis {
                    Id          = ra.GetInt32(0),
                    HotelId     = ra.GetInt32(1),
                    UserId      = ra.GetInt32(2),
                    Note        = ra.GetInt32(3),
                    Commentaire = ra.GetString(4),
                    DateAvis    = DateTime.Parse(ra.GetString(5))
                };
                // Attacher le nom du client via navigation User
                av.User = new Models.User {
                    Prenom = ra.IsDBNull(6) ? "" : ra.GetString(6),
                    Nom    = ra.IsDBNull(7) ? "" : ra.GetString(7)
                };
                avis.Add(av);
            }
            result.Add((hotel, moyenne, nbAvis, avis));
        }
        return result;
    }

    public double NoteMoyenne(int hotelId)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT AVG(CAST(Note AS FLOAT)) FROM Avis WHERE HotelId = @hid";
        cmd.Parameters.AddWithValue("@hid", hotelId);
        var result = cmd.ExecuteScalar();
        return result == DBNull.Value ? 0 : Convert.ToDouble(result);
    }

    private static List<Avis> Lire(SqlCommand cmd)
    {
        var list = new List<Avis>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Avis
            {
                Id          = r.GetInt32(0),
                HotelId     = r.GetInt32(1),
                UserId      = r.GetInt32(2),
                Note        = r.GetInt32(3),
                Commentaire = r.GetString(4),
                DateAvis    = DateTime.Parse(r.GetString(5))
            });
        return list;
    }
}
