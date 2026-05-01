using Microsoft.Data.SqlClient;
using reservationhotel.Data;
using reservationhotel.Models;

namespace reservationhotel.Services;

public class RegleReductionService
{
    private readonly DatabaseContext _db;
    public RegleReductionService(DatabaseContext db) => _db = db;

    public void Ajouter(RegleReduction r)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"INSERT INTO ReglesReduction (NuitsMin, PourcentageReduction, Description, Actif)
                            VALUES (@nuits, @pct, @desc, @actif); SELECT SCOPE_IDENTITY();";
        cmd.Parameters.AddWithValue("@nuits", r.NuitsMin);
        cmd.Parameters.AddWithValue("@pct", r.PourcentageReduction);
        cmd.Parameters.AddWithValue("@desc", (object?)r.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@actif", r.Actif ? 1 : 0);
        r.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Modifier(RegleReduction r)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"UPDATE ReglesReduction SET NuitsMin=@nuits, PourcentageReduction=@pct,
                            Description=@desc, Actif=@actif WHERE Id=@id";
        cmd.Parameters.AddWithValue("@nuits", r.NuitsMin);
        cmd.Parameters.AddWithValue("@pct", r.PourcentageReduction);
        cmd.Parameters.AddWithValue("@desc", (object?)r.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@actif", r.Actif ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", r.Id);
        cmd.ExecuteNonQuery();
    }

    public void Supprimer(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "DELETE FROM ReglesReduction WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public List<RegleReduction> ObtenirToutes()
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM ReglesReduction ORDER BY NuitsMin";
        return Lire(cmd);
    }

    public RegleReduction? ObtenirParId(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM ReglesReduction WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return Lire(cmd).FirstOrDefault();
    }

    /// <summary>Retourne la meilleure réduction applicable pour un nombre de nuits donné</summary>
    public RegleReduction? ObtenirMeilleureReduction(int nuits)
    {
        return ObtenirToutes()
            .Where(r => r.Actif && nuits >= r.NuitsMin)
            .OrderByDescending(r => r.PourcentageReduction)
            .FirstOrDefault();
    }

    private static List<RegleReduction> Lire(SqlCommand cmd)
    {
        var list = new List<RegleReduction>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new RegleReduction
            {
                Id = r.GetInt32(0), NuitsMin = r.GetInt32(1),
                PourcentageReduction = r.GetDecimal(2),
                Description = r.IsDBNull(3) ? "" : r.GetString(3),
                Actif = r.GetInt32(4) == 1
            });
        return list;
    }
}
