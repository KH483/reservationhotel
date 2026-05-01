using Microsoft.Data.SqlClient;
using reservationhotel.Data;
using reservationhotel.Models;

namespace reservationhotel.Services;

public class SaisonService
{
    private readonly DatabaseContext _db;
    public SaisonService(DatabaseContext db) => _db = db;

    public void Ajouter(Saison s)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"INSERT INTO Saisons (Nom, Type, DebutMMdd, FinMMdd, Coefficient)
                            VALUES (@nom, @type, @debut, @fin, @coef);
                            SELECT SCOPE_IDENTITY();";
        cmd.Parameters.AddWithValue("@nom", s.Nom);
        cmd.Parameters.AddWithValue("@type", (int)s.Type);
        cmd.Parameters.AddWithValue("@debut", s.DebutMMdd);
        cmd.Parameters.AddWithValue("@fin", s.FinMMdd);
        cmd.Parameters.AddWithValue("@coef", s.Coefficient);
        s.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Modifier(Saison s)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"UPDATE Saisons SET Nom=@nom, Type=@type, DebutMMdd=@debut,
                            FinMMdd=@fin, Coefficient=@coef WHERE Id=@id";
        cmd.Parameters.AddWithValue("@nom", s.Nom);
        cmd.Parameters.AddWithValue("@type", (int)s.Type);
        cmd.Parameters.AddWithValue("@debut", s.DebutMMdd);
        cmd.Parameters.AddWithValue("@fin", s.FinMMdd);
        cmd.Parameters.AddWithValue("@coef", s.Coefficient);
        cmd.Parameters.AddWithValue("@id", s.Id);
        cmd.ExecuteNonQuery();
    }

    public void Supprimer(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Saisons WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public List<Saison> ObtenirToutes()
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Saisons ORDER BY DebutMMdd";
        return Lire(cmd);
    }

    public Saison? ObtenirParId(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Saisons WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return Lire(cmd).FirstOrDefault();
    }

    /// <summary>Retourne le coefficient applicable à une date donnée (1.0 si aucune saison)</summary>
    public decimal ObtenirCoefficient(DateTime date)
    {
        var saisons = ObtenirToutes();
        var active = saisons.FirstOrDefault(s => s.EstActive(date));
        return active?.Coefficient ?? 1.0m;
    }

    /// <summary>Coefficient moyen sur une période (moyenne des coefficients jour par jour)</summary>
    public decimal ObtenirCoefficientMoyen(DateTime arrivee, DateTime depart)
    {
        int nuits = (depart - arrivee).Days;
        if (nuits <= 0) return 1.0m;

        decimal total = 0;
        for (int i = 0; i < nuits; i++)
            total += ObtenirCoefficient(arrivee.AddDays(i));

        return total / nuits;
    }

    private static List<Saison> Lire(SqlCommand cmd)
    {
        var list = new List<Saison>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Saison
            {
                Id = r.GetInt32(0), Nom = r.GetString(1),
                Type = (TypeSaison)r.GetInt32(2),
                DebutMMdd = r.GetString(3),
                FinMMdd = r.GetString(4),
                Coefficient = r.GetDecimal(5)
            });
        return list;
    }
}
