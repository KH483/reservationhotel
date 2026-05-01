using Microsoft.Data.SqlClient;
using reservationhotel.Data;
using reservationhotel.Models;

namespace reservationhotel.Services;

public class ServiceClientService
{
    private readonly DatabaseContext _db;
    public ServiceClientService(DatabaseContext db) => _db = db;

    public void Ajouter(ServiceClient s)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"INSERT INTO ServicesClient (Nom, Icone, PrixParNuit, Description, Actif)
                            VALUES (@nom, @icone, @prix, @desc, @actif); SELECT SCOPE_IDENTITY();";
        cmd.Parameters.AddWithValue("@nom", s.Nom);
        cmd.Parameters.Add("@icone", System.Data.SqlDbType.NVarChar, 20).Value = (object?)s.Icone ?? DBNull.Value;
        cmd.Parameters.AddWithValue("@prix", s.PrixParNuit);
        cmd.Parameters.Add("@desc", System.Data.SqlDbType.NVarChar, 300).Value = (object?)s.Description ?? DBNull.Value;
        cmd.Parameters.AddWithValue("@actif", s.Actif ? 1 : 0);
        s.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Modifier(ServiceClient s)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"UPDATE ServicesClient SET Nom=@nom, Icone=@icone,
                            PrixParNuit=@prix, Description=@desc, Actif=@actif WHERE Id=@id";
        cmd.Parameters.AddWithValue("@nom", s.Nom);
        cmd.Parameters.Add("@icone", System.Data.SqlDbType.NVarChar, 20).Value = (object?)s.Icone ?? DBNull.Value;
        cmd.Parameters.AddWithValue("@prix", s.PrixParNuit);
        cmd.Parameters.Add("@desc", System.Data.SqlDbType.NVarChar, 300).Value = (object?)s.Description ?? DBNull.Value;
        cmd.Parameters.AddWithValue("@actif", s.Actif ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", s.Id);
        cmd.ExecuteNonQuery();
    }

    public void Supprimer(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "DELETE FROM ServicesClient WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public List<ServiceClient> ObtenirTous(bool seulementActifs = false)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = seulementActifs
            ? "SELECT * FROM ServicesClient WHERE Actif = 1 ORDER BY Nom"
            : "SELECT * FROM ServicesClient ORDER BY Nom";
        return Lire(cmd);
    }

    public ServiceClient? ObtenirParId(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM ServicesClient WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return Lire(cmd).FirstOrDefault();
    }

    public List<ServiceClient> ObtenirParIds(IEnumerable<int> ids)
    {
        var list = new List<ServiceClient>();
        foreach (var id in ids)
        {
            var s = ObtenirParId(id);
            if (s != null) list.Add(s);
        }
        return list;
    }

    private static List<ServiceClient> Lire(SqlCommand cmd)
    {
        var list = new List<ServiceClient>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new ServiceClient
            {
                Id = r.GetInt32(0), Nom = r.GetString(1), Icone = r.GetString(2),
                PrixParNuit = r.GetDecimal(3),
                Description = r.IsDBNull(4) ? "" : r.GetString(4),
                Actif = r.GetInt32(5) == 1
            });
        return list;
    }
}
