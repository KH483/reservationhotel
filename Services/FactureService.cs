using Microsoft.Data.SqlClient;
using reservationhotel.Data;
using reservationhotel.Models;

namespace reservationhotel.Services;

public class FactureService
{
    private readonly DatabaseContext _db;
    public FactureService(DatabaseContext db) => _db = db;

    public Facture Generer(Reservation reservation)
    {
        var facture = new Facture
        {
            ReservationId = reservation.Id,
            DateEmission = DateTime.Today,
            MontantHT = reservation.MontantTotal,
            TVA = 0.19m,
            EstPayee = false
        };

        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Factures (ReservationId, DateEmission, MontantHT, TVA, EstPayee)
            VALUES (@resId, @date, @ht, @tva, @payee);
            SELECT SCOPE_IDENTITY();";
        cmd.Parameters.AddWithValue("@resId", facture.ReservationId);
        cmd.Parameters.AddWithValue("@date", facture.DateEmission.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@ht", facture.MontantHT);
        cmd.Parameters.AddWithValue("@tva", facture.TVA);
        cmd.Parameters.AddWithValue("@payee", 0);
        facture.Id = Convert.ToInt32(cmd.ExecuteScalar());
        return facture;
    }

    public void MarquerPayee(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "UPDATE Factures SET EstPayee = 1 WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public List<Facture> ObtenirToutes()
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Factures ORDER BY DateEmission DESC";
        return Lire(cmd);
    }

    public Facture? ObtenirParId(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Factures WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return Lire(cmd).FirstOrDefault();
    }

    public (decimal TotalTTC, int NbPayees, decimal Encaisse) Resume()
    {
        var factures = ObtenirToutes();
        return (
            factures.Sum(f => f.MontantTTC),
            factures.Count(f => f.EstPayee),
            factures.Where(f => f.EstPayee).Sum(f => f.MontantTTC)
        );
    }

    private static List<Facture> Lire(SqlCommand cmd)
    {
        var list = new List<Facture>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Facture
            {
                Id = r.GetInt32(0), ReservationId = r.GetInt32(1),
                DateEmission = DateTime.Parse(r.GetString(2)),
                MontantHT = r.GetDecimal(3),
                TVA = r.GetDecimal(4),
                EstPayee = r.GetInt32(5) == 1
            });
        return list;
    }
}
