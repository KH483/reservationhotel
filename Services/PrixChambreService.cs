using Microsoft.Data.SqlClient;
using reservationhotel.Data;
using reservationhotel.Models;

namespace reservationhotel.Services;

public class PrixChambreService
{
    private readonly DatabaseContext _db;
    public PrixChambreService(DatabaseContext db) => _db = db;

    public void Ajouter(PrixChambre p)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"INSERT INTO PrixChambres (TypeChambre, PrixBase, Description)
                            VALUES (@type, @prix, @desc); SELECT SCOPE_IDENTITY();";
        cmd.Parameters.AddWithValue("@type", (int)p.TypeChambre);
        cmd.Parameters.AddWithValue("@prix", p.PrixBase);
        cmd.Parameters.AddWithValue("@desc", (object?)p.Description ?? DBNull.Value);
        p.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Modifier(PrixChambre p)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "UPDATE PrixChambres SET PrixBase=@prix, Description=@desc WHERE Id=@id";
        cmd.Parameters.AddWithValue("@prix", p.PrixBase);
        cmd.Parameters.AddWithValue("@desc", (object?)p.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id", p.Id);
        cmd.ExecuteNonQuery();
    }

    public List<PrixChambre> ObtenirTous()
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM PrixChambres ORDER BY TypeChambre";
        return Lire(cmd);
    }

    public PrixChambre? ObtenirParId(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM PrixChambres WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return Lire(cmd).FirstOrDefault();
    }

    public decimal ObtenirPrixBase(TypeChambre type)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT PrixBase FROM PrixChambres WHERE TypeChambre = @type";
        cmd.Parameters.AddWithValue("@type", (int)type);
        var result = cmd.ExecuteScalar();
        return result != null ? Convert.ToDecimal(result) : 0;
    }

    private static List<PrixChambre> Lire(SqlCommand cmd)
    {
        var list = new List<PrixChambre>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new PrixChambre
            {
                Id = r.GetInt32(0),
                TypeChambre = (TypeChambre)r.GetInt32(1),
                PrixBase = r.GetDecimal(2),
                Description = r.IsDBNull(3) ? "" : r.GetString(3)
            });
        return list;
    }
}
