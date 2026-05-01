using Microsoft.Data.SqlClient;
using reservationhotel.Data;
using reservationhotel.Models;

namespace reservationhotel.Services;

public class ServiceHotelService
{
    private readonly DatabaseContext _db;
    public ServiceHotelService(DatabaseContext db) => _db = db;

    public void Ajouter(ServiceHotel s)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"INSERT INTO ServicesHotel (HotelId, Nom, Icone, PrixParNuit, Description)
                            VALUES (@hid, @nom, @icone, @prix, @desc);
                            SELECT SCOPE_IDENTITY();";
        cmd.Parameters.AddWithValue("@hid", s.HotelId);
        cmd.Parameters.AddWithValue("@nom", s.Nom);
        cmd.Parameters.Add("@icone", System.Data.SqlDbType.NVarChar, 20).Value = (object?)s.Icone ?? DBNull.Value;
        cmd.Parameters.AddWithValue("@prix", s.PrixParNuit);
        cmd.Parameters.Add("@desc", System.Data.SqlDbType.NVarChar, 300).Value = (object?)s.Description ?? DBNull.Value;
        s.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Modifier(ServiceHotel s)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"UPDATE ServicesHotel SET Nom=@nom, Icone=@icone,
                            PrixParNuit=@prix, Description=@desc WHERE Id=@id";
        cmd.Parameters.AddWithValue("@nom", s.Nom);
        cmd.Parameters.Add("@icone", System.Data.SqlDbType.NVarChar, 20).Value = (object?)s.Icone ?? DBNull.Value;
        cmd.Parameters.AddWithValue("@prix", s.PrixParNuit);
        cmd.Parameters.Add("@desc", System.Data.SqlDbType.NVarChar, 300).Value = (object?)s.Description ?? DBNull.Value;
        cmd.Parameters.AddWithValue("@id", s.Id);
        cmd.ExecuteNonQuery();
    }

    public void Supprimer(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "DELETE FROM ServicesHotel WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public List<ServiceHotel> ObtenirParHotel(int hotelId)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM ServicesHotel WHERE HotelId = @hid ORDER BY Nom";
        cmd.Parameters.AddWithValue("@hid", hotelId);
        return Lire(cmd);
    }

    public ServiceHotel? ObtenirParId(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM ServicesHotel WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return Lire(cmd).FirstOrDefault();
    }

    /// <summary>Coût total des services par nuit pour un hôtel</summary>
    public decimal CoutServicesParNuit(int hotelId)
        => ObtenirParHotel(hotelId).Sum(s => s.PrixParNuit);

    /// <summary>Charger les services d'un hôtel par leurs IDs (depuis ServicesIds de la réservation)</summary>
    public List<ServiceHotel> ObtenirParIds(int hotelId, string servicesIds)
    {
        if (string.IsNullOrEmpty(servicesIds)) return new List<ServiceHotel>();
        var ids = servicesIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => int.TryParse(s.Trim(), out int id) ? id : 0)
            .Where(id => id > 0)
            .ToList();
        if (!ids.Any()) return new List<ServiceHotel>();
        var tousServices = ObtenirParHotel(hotelId);
        return tousServices.Where(s => ids.Contains(s.Id)).ToList();
    }

    private static List<ServiceHotel> Lire(SqlCommand cmd)
    {
        var list = new List<ServiceHotel>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new ServiceHotel
            {
                Id = r.GetInt32(0), HotelId = r.GetInt32(1),
                Nom = r.GetString(2), Icone = r.GetString(3),
                PrixParNuit = r.GetDecimal(4),
                Description = r.IsDBNull(5) ? "" : r.GetString(5)
            });
        return list;
    }
}
