using Microsoft.Data.SqlClient;
using reservationhotel.Data;
using reservationhotel.Models;
using System.Security.Cryptography;
using System.Text;

namespace reservationhotel.Services;

public class UserService
{
    private readonly DatabaseContext _db;
    public UserService(DatabaseContext db) => _db = db;

    public User? Register(string username, string email, string password,
        string prenom, string nom, string telephone)
    {
        if (ObtenirParEmail(email) != null) return null;

        var user = new User
        {
            Username = username, Email = email,
            PasswordHash = HashPassword(password),
            Role = "User", Prenom = prenom, Nom = nom, Telephone = telephone
        };

        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Users (Username, Email, PasswordHash, Role, Prenom, Nom, Telephone)
            VALUES (@u, @e, @p, @r, @pr, @n, @t);
            SELECT SCOPE_IDENTITY();";
        cmd.Parameters.AddWithValue("@u", user.Username);
        cmd.Parameters.AddWithValue("@e", user.Email);
        cmd.Parameters.AddWithValue("@p", user.PasswordHash);
        cmd.Parameters.AddWithValue("@r", user.Role);
        cmd.Parameters.AddWithValue("@pr", user.Prenom);
        cmd.Parameters.AddWithValue("@n", user.Nom);
        cmd.Parameters.AddWithValue("@t", user.Telephone);
        user.Id = Convert.ToInt32(cmd.ExecuteScalar());
        return user;
    }

    public User? Login(string email, string password)
    {
        var user = ObtenirParEmail(email);
        if (user == null) return null;
        return VerifyPassword(password, user.PasswordHash) ? user : null;
    }

    public List<User> ObtenirTous()
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Users ORDER BY Nom";
        return Lire(cmd);
    }

    public User? ObtenirParId(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Users WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        return Lire(cmd).FirstOrDefault();
    }

    public User? ObtenirParEmail(string email)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "SELECT * FROM Users WHERE Email = @e";
        cmd.Parameters.AddWithValue("@e", email);
        return Lire(cmd).FirstOrDefault();
    }

    public void ModifierRole(int id, string role)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "UPDATE Users SET Role = @r WHERE Id = @id";
        cmd.Parameters.AddWithValue("@r", role);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public void Supprimer(int id)
    {
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Users WHERE Id = @id";
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public void CreerAdmin(string username, string email, string password)
    {
        if (ObtenirParEmail(email) != null) return;
        using var cmd = _db.Connection.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Users (Username, Email, PasswordHash, Role, Prenom, Nom, Telephone)
            VALUES (@u, @e, @p, 'Admin', 'Admin', 'System', '')";
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@e", email);
        cmd.Parameters.AddWithValue("@p", HashPassword(password));
        cmd.ExecuteNonQuery();
    }

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password + "hotel_salt_2024"));
        return Convert.ToHexString(bytes);
    }

    public static bool VerifyPassword(string password, string hash)
        => HashPassword(password) == hash;

    private static List<User> Lire(SqlCommand cmd)
    {
        var list = new List<User>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new User
            {
                Id = r.GetInt32(0), Username = r.GetString(1), Email = r.GetString(2),
                PasswordHash = r.GetString(3), Role = r.GetString(4),
                Prenom = r.IsDBNull(5) ? "" : r.GetString(5),
                Nom = r.IsDBNull(6) ? "" : r.GetString(6),
                Telephone = r.IsDBNull(7) ? "" : r.GetString(7)
            });
        return list;
    }
}
