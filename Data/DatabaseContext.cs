using Microsoft.Data.SqlClient;

namespace reservationhotel.Data;

public class DatabaseContext : IDisposable
{
    private readonly SqlConnection _connection;
    private readonly string _connStr;

    public DatabaseContext(IConfiguration config)
    {
        _connStr = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        // Étape 1 : créer la base si elle n'existe pas (connexion sur master)
        CreerBaseSiAbsente(_connStr);

        // Étape 2 : connexion normale sur HotelBookDb
        _connection = new SqlConnection(_connStr);
        _connection.Open();
    }

    public SqlConnection Connection => _connection;

    private static void CreerBaseSiAbsente(string connStr)
    {
        var builder = new SqlConnectionStringBuilder(connStr);
        string dbName = builder.InitialCatalog;
        builder.InitialCatalog = "master";

        using var masterConn = new SqlConnection(builder.ConnectionString);
        masterConn.Open();

        using var cmd = masterConn.CreateCommand();
        cmd.CommandText = $@"
            IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{dbName}')
            BEGIN
                CREATE DATABASE [{dbName}]
            END";
        cmd.ExecuteNonQuery();
    }

    public void Initialiser()
    {
        // Migration : ajouter les colonnes manquantes si la table existe déjà
        MigrerSiNecessaire();

        var tables = new[]
        {
            // Tables sans dépendances d'abord
            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='PrixChambres' AND xtype='U')
              CREATE TABLE PrixChambres (
                  Id          INT IDENTITY(1,1) PRIMARY KEY,
                  TypeChambre INT           NOT NULL UNIQUE,
                  PrixBase    DECIMAL(10,2) NOT NULL,
                  Description NVARCHAR(200)
              )",

            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ServicesClient' AND xtype='U')
              CREATE TABLE ServicesClient (
                  Id          INT IDENTITY(1,1) PRIMARY KEY,
                  Nom         NVARCHAR(100) NOT NULL,
                  Icone       NVARCHAR(20)  NOT NULL DEFAULT '?',
                  PrixParNuit DECIMAL(10,2) NOT NULL DEFAULT 0,
                  Description NVARCHAR(300),
                  Actif       INT           NOT NULL DEFAULT 1
              )",

            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ReglesReduction' AND xtype='U')
              CREATE TABLE ReglesReduction (
                  Id                   INT IDENTITY(1,1) PRIMARY KEY,
                  NuitsMin             INT           NOT NULL,
                  PourcentageReduction DECIMAL(5,2)  NOT NULL,
                  Description          NVARCHAR(200),
                  Actif                INT           NOT NULL DEFAULT 1
              )",

            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Saisons' AND xtype='U')
              CREATE TABLE Saisons (
                  Id          INT IDENTITY(1,1) PRIMARY KEY,
                  Nom         NVARCHAR(100) NOT NULL,
                  Type        INT           NOT NULL DEFAULT 0,
                  DebutMMdd   NVARCHAR(5)   NOT NULL DEFAULT '01-01',
                  FinMMdd     NVARCHAR(5)   NOT NULL DEFAULT '12-31',
                  Coefficient DECIMAL(5,2)  NOT NULL DEFAULT 1.00
              )",

            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Clients' AND xtype='U')
              CREATE TABLE Clients (
                  Id              INT IDENTITY(1,1) PRIMARY KEY,
                  Nom             NVARCHAR(100) NOT NULL,
                  Prenom          NVARCHAR(100) NOT NULL,
                  Email           NVARCHAR(200) NOT NULL UNIQUE,
                  Telephone       NVARCHAR(30),
                  NumeroPasseport NVARCHAR(50),
                  DateNaissance   NVARCHAR(20)
              )",

            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
              CREATE TABLE Users (
                  Id           INT IDENTITY(1,1) PRIMARY KEY,
                  Username     NVARCHAR(100) NOT NULL UNIQUE,
                  Email        NVARCHAR(200) NOT NULL UNIQUE,
                  PasswordHash NVARCHAR(200) NOT NULL,
                  Role         NVARCHAR(20)  NOT NULL DEFAULT 'User',
                  Prenom       NVARCHAR(100),
                  Nom          NVARCHAR(100),
                  Telephone    NVARCHAR(30)
              )",

            // Hotels avant ses dépendants (Chambres, ServicesHotel)
            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Hotels' AND xtype='U')
              CREATE TABLE Hotels (
                  Id          INT IDENTITY(1,1) PRIMARY KEY,
                  Nom         NVARCHAR(200) NOT NULL,
                  Adresse     NVARCHAR(300),
                  Ville       NVARCHAR(100),
                  Description NVARCHAR(MAX),
                  Etoiles     INT NOT NULL DEFAULT 3,
                  ImageUrl    NVARCHAR(500)
              )",

            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Chambres' AND xtype='U')
              CREATE TABLE Chambres (
                  Id          INT IDENTITY(1,1) PRIMARY KEY,
                  Numero      NVARCHAR(20)  NOT NULL,
                  Type        INT           NOT NULL,
                  PrixParNuit DECIMAL(10,2) NOT NULL,
                  NombreLits  INT           NOT NULL,
                  Statut      INT           NOT NULL DEFAULT 0,
                  Description NVARCHAR(300),
                  HotelId     INT           NOT NULL DEFAULT 1,
                  FOREIGN KEY (HotelId) REFERENCES Hotels(Id)
              )",

            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ServicesHotel' AND xtype='U')
              CREATE TABLE ServicesHotel (
                  Id          INT IDENTITY(1,1) PRIMARY KEY,
                  HotelId     INT           NOT NULL,
                  Nom         NVARCHAR(100) NOT NULL,
                  Icone       NVARCHAR(20)  NOT NULL DEFAULT '?',
                  PrixParNuit DECIMAL(10,2) NOT NULL DEFAULT 0,
                  Description NVARCHAR(300),
                  FOREIGN KEY (HotelId) REFERENCES Hotels(Id)
              )",

            // Reservations dépend de Chambres et Users
            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Reservations' AND xtype='U')
              CREATE TABLE Reservations (
                  Id             INT IDENTITY(1,1) PRIMARY KEY,
                  ClientId       INT           NOT NULL DEFAULT 0,
                  ChambreId      INT           NOT NULL,
                  DateArrivee    NVARCHAR(20)  NOT NULL,
                  DateDepart     NVARCHAR(20)  NOT NULL,
                  Statut         INT           NOT NULL DEFAULT 0,
                  MontantTotal   DECIMAL(10,2) NOT NULL,
                  Observations   NVARCHAR(500),
                  UserId         INT,
                  ServicesIds    NVARCHAR(200) NOT NULL DEFAULT '',
                  DetailPrixJson NVARCHAR(MAX) NOT NULL DEFAULT '',
                  FOREIGN KEY (ChambreId) REFERENCES Chambres(Id),
                  FOREIGN KEY (UserId)    REFERENCES Users(Id)
              )",

            // Factures dépend de Reservations
            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Factures' AND xtype='U')
              CREATE TABLE Factures (
                  Id            INT IDENTITY(1,1) PRIMARY KEY,
                  ReservationId INT           NOT NULL,
                  DateEmission  NVARCHAR(20)  NOT NULL,
                  MontantHT     DECIMAL(10,2) NOT NULL,
                  TVA           DECIMAL(5,4)  NOT NULL DEFAULT 0.19,
                  EstPayee      INT           NOT NULL DEFAULT 0,
                  FOREIGN KEY (ReservationId) REFERENCES Reservations(Id)
              )",

            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Avis' AND xtype='U')
              CREATE TABLE Avis (
                  Id          INT IDENTITY(1,1) PRIMARY KEY,
                  HotelId     INT           NOT NULL,
                  UserId      INT           NOT NULL,
                  Note        INT           NOT NULL CHECK (Note BETWEEN 1 AND 5),
                  Commentaire NVARCHAR(1000) NOT NULL,
                  DateAvis    NVARCHAR(30)  NOT NULL,
                  FOREIGN KEY (HotelId) REFERENCES Hotels(Id),
                  FOREIGN KEY (UserId)  REFERENCES Users(Id)
              )"
        };

        foreach (var sql in tables)
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }

    public void Dispose()
    {
        _connection.Close();
        _connection.Dispose();
    }

    private void MigrerSiNecessaire()
    {
        // Vérifier que la table Reservations existe avant de migrer
        using var checkTable = _connection.CreateCommand();
        checkTable.CommandText = "SELECT COUNT(*) FROM sysobjects WHERE name='Reservations' AND xtype='U'";
        if (Convert.ToInt32(checkTable.ExecuteScalar()) == 0) return;

        ExecuterSiColonneAbsente("Reservations", "ServicesIds",
            "ALTER TABLE Reservations ADD ServicesIds NVARCHAR(200) NOT NULL DEFAULT ''");
        ExecuterSiColonneAbsente("Reservations", "DetailPrixJson",
            "ALTER TABLE Reservations ADD DetailPrixJson NVARCHAR(MAX) NOT NULL DEFAULT ''");

        // Agrandir les colonnes Icone pour supporter les emojis multi-codepoints
        ExecuterSQL(@"
            IF EXISTS (SELECT * FROM sysobjects WHERE name='ServicesHotel' AND xtype='U')
            AND EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS
                        WHERE TABLE_NAME='ServicesHotel' AND COLUMN_NAME='Icone' AND CHARACTER_MAXIMUM_LENGTH < 20)
            ALTER TABLE ServicesHotel ALTER COLUMN Icone NVARCHAR(20) NOT NULL");

        ExecuterSQL(@"
            IF EXISTS (SELECT * FROM sysobjects WHERE name='ServicesClient' AND xtype='U')
            AND EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS
                        WHERE TABLE_NAME='ServicesClient' AND COLUMN_NAME='Icone' AND CHARACTER_MAXIMUM_LENGTH < 20)
            ALTER TABLE ServicesClient ALTER COLUMN Icone NVARCHAR(20) NOT NULL");
    }

    private void ExecuterSQL(string sql)
    {
        try
        {
            using var cmd = _connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
        catch { /* ignore si la migration échoue */ }
    }

    private void ExecuterSiColonneAbsente(string table, string colonne, string sql)
    {
        using var check = _connection.CreateCommand();
        check.CommandText = @"SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
                              WHERE TABLE_NAME = @table AND COLUMN_NAME = @col";
        check.Parameters.AddWithValue("@table", table);
        check.Parameters.AddWithValue("@col", colonne);
        int count = Convert.ToInt32(check.ExecuteScalar());
        if (count == 0)
        {
            using var alter = _connection.CreateCommand();
            alter.CommandText = sql;
            alter.ExecuteNonQuery();
        }
    }
}
