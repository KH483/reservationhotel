using Microsoft.Data.SqlClient;
using reservationhotel.Data;
using reservationhotel.Models;

namespace reservationhotel.Services;

public class ChambreService
{
    private readonly DatabaseContext _db;
    public ChambreService(DatabaseContext db) => _db = db;

    public void Ajouter(Chambre c)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Chambres (Numero, Type, PrixParNuit, NombreLits, Statut, Description, HotelId)
            VALUES (@numero, @type, @prix, @lits, @statut, @desc, @hotelId);
            SELECT SCOPE_IDENTITY();";
        cmd.Parameters.AddWithValue("@numero", c.Numero);
        cmd.Parameters.AddWithValue("@type", (int)c.Type);
        cmd.Parameters.AddWithValue("@prix", c.PrixParNuit);
        cmd.Parameters.AddWithValue("@lits", c.NombreLits);
        cmd.Parameters.AddWithValue("@statut", (int)c.Statut);
        cmd.Parameters.AddWithValue("@desc", (object?)c.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@hotelId", c.HotelId);
        c.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Modifier(Chambre c)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"UPDATE Chambres SET Numero=@numero, Type=@type, PrixParNuit=@prix,
                            NombreLits=@lits, Statut=@statut, Description=@desc, HotelId=@hotelId WHERE Id=@id";
        cmd.Parameters.AddWithValue("@numero", c.Numero);
        cmd.Parameters.AddWithValue("@type", (int)c.Type);
        cmd.Parameters.AddWithValue("@prix", c.PrixParNuit);
        cmd.Parameters.AddWithValue("@lits", c.NombreLits);
        cmd.Parameters.AddWithValue("@statut", (int)c.Statut);
        cmd.Parameters.AddWithValue("@desc", (object?)c.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@hotelId", c.HotelId);
        cmd.Parameters.AddWithValue("@id", c.Id);
        cmd.ExecuteNonQuery();
    }

    public void Supprimer(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Chambres WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public List<Chambre> ObtenirToutes()
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Chambres ORDER BY HotelId, Numero";
        return Lire(cmd);
    }

    public List<Chambre> ObtenirParHotel(int hotelId)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Chambres WHERE HotelId = @hid ORDER BY Numero";
        cmd.Parameters.AddWithValue("@hid", hotelId);
        return Lire(cmd);
    }

    public Chambre? ObtenirParId(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Chambres WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return Lire(cmd).FirstOrDefault();
    }

    public List<Chambre> ObtenirDisponibles(DateTime arrivee, DateTime depart, int? hotelId = null)
    {
        using var cmd = _db.Connection.CreateCommand();
        string hotelFilter = hotelId.HasValue ? "AND HotelId = @hid" : "";
        cmd.CommandText = $@"
            SELECT * FROM Chambres WHERE Statut = 0 {hotelFilter}
            AND Id NOT IN (
                SELECT ChambreId FROM Reservations
                WHERE Statut NOT IN (2)
                AND DateArrivee < @depart AND DateDepart > @arrivee
            ) ORDER BY Numero";
        cmd.Parameters.AddWithValue("@arrivee", arrivee.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@depart", depart.ToString("yyyy-MM-dd"));
        if (hotelId.HasValue) cmd.Parameters.AddWithValue("@hid", hotelId.Value);
        return Lire(cmd);
    }

    public void MettreAJourStatut(int id, StatutChambre statut)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "UPDATE Chambres SET Statut = @statut WHERE Id = @id";
        cmd.Parameters.AddWithValue("@statut", (int)statut);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static List<Chambre> Lire(SqlCommand cmd)
    {
        var list = new List<Chambre>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Chambre
            {
                Id = r.GetInt32(0), Numero = r.GetString(1),
                Type = (TypeChambre)r.GetInt32(2),
                PrixParNuit = r.GetDecimal(3),
                NombreLits = r.GetInt32(4),
                Statut = (StatutChambre)r.GetInt32(5),
                Description = r.IsDBNull(6) ? "" : r.GetString(6),
                HotelId = r.GetInt32(7)
            });
        return list;
    }
}
