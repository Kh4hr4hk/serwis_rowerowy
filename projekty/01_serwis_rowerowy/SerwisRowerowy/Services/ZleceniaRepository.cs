// Plik: Services/ZleceniaRepository.cs
// Opis: zapis, odczytywanie, aktualizowanie, usuwanie zlecen w SQLite
// Etap: 6

using Microsoft.Data.Sqlite;
using SerwisRowerowy.Models;
using System;
using System.Collections.Generic;

namespace SerwisRowerowy.Services;

/// <summary>
/// zarządzanie operacjami na bazie dla zleceń w serwisie
/// </summary>
public class ZleceniaRepository
{
    string connectString;

    /// <summary>
    /// tworzy instancję repo z podanym ciągiem polaczenia do bazy
    /// </summary>
    public ZleceniaRepository(string connectionString)
    {
        connectString = connectionString;
    }

    /// <summary>
    /// robi tabelę Zlecenia w bazie o ile taka nie istnieje
    /// </summary>
    public void Inicjalizuj()
    {
        //ŹRÓDŁO: https://www.youtube.com/watch?v=66K5Nmmc9g8
        //WYJAŚNIENIE: otwarcie połączenia z bazą danych SQLite
        using var connect = new SqliteConnection(connectString);
        connect.Open();

        var comm = connect.CreateCommand();
        //tworzy tabelę ZLecenia w bazie danych z podanymi nizej kolumnami
        comm.CommandText = @"CREATE TABLE IF NOT EXISTS Zlecenia (
                    Numer INTEGER PRIMARY KEY AUTOINCREMENT,
                    Klient TEXT NOT NULL,
                    Telefon TEXT NOT NULL,
                    Rower TEXT NOT NULL,
                    Opis TEXT NOT NULL,
                    DataPrzyjecia TEXT NOT NULL,
                    Status INTEGER NOT NULL,
                    Koszt REAL NOT NULL
            );";
        //ŹRÓDŁO: https://learn.microsoft.com/en-us/dotnet/api/microsoft.data.sqlite.sqlitecommand.executenonquery?view=msdata-sqlite-10.0.0
        //WYJAŚNIENIE: wykonanie kwerendy 
        comm.ExecuteNonQuery();
    }
    /// <summary>
    /// Pobiera z bazy danych i zwraca listę wszystkich zleceń za[pisanych
    /// </summary>
    public List<Zlecenie> PobierzWszystkie()
    {
        List<Zlecenie> lista = new List<Zlecenie>();
        using var connect = new SqliteConnection(connectString);
        connect.Open();
        var comm = connect.CreateCommand();
        //pobieranie rekordów z tabeli, żeby wczytać je do aplikacji
        comm.CommandText = @"SELECT Numer, Klient, Telefon, Rower, Opis,DataPrzyjecia, Status, Koszt FROM Zlecenia;";
        //ŹRÓDŁO: https://stackoverflow.com/questions/5794529/how-to-use-executereader-method-to-retrieve-the-value-of-just-one-cell
        //WYJAŚNIENIE: odczytuje rekordy
        using var exRed = comm.ExecuteReader();
        while (exRed.Read())
        {
            Zlecenie zlecenie = new Zlecenie
            {
                Numer = exRed.GetInt32(0),
                Klient = exRed.GetString(1),
                Telefon = exRed.GetString(2),
                Rower = exRed.GetString(3),
                Opis = exRed.GetString(4),
                Przyjeto = DateTime.Parse(exRed.GetString(5)),
                Status = (StatusZlecenia)exRed.GetInt32(6),
                Koszt = exRed.GetDecimal(7)
            };
            lista.Add(zlecenie);
        }
        return lista;
    }
    /// <summary>
    /// zapis nowego zlecenia w bazie i przypisanie nowego ID
    /// </summary>
    public void Dodaj(Zlecenie z)
    {
        using var connect = new SqliteConnection(connectString);
        connect.Open();

        var comm = connect.CreateCommand();
        //wstawia nowe zlecenie dp tabeli i zwraca automatycznie przypisnay numer
        comm.CommandText = @"INSERT INTO Zlecenia (Klient, Telefon, Rower, Opis, DataPrzyjecia, Status, Koszt)
        VALUES ($klient, $telefon, $rower, $opis, $data, $status, $koszt);
        SELECT last_insert_rowid();";
        //ŹRÓDŁO: https://learn.microsoft.com/pl-pl/dotnet/standard/data/sqlite/parameters
        //WYJAŚNIENIE: parametry sa bezpiecnza opcja  dla przekazania danych do kwerendy ze wzgledu na mozliwe bledy przy bezposrednim wpisywaniu ręcznym
        comm.Parameters.AddWithValue("$klient", z.Klient);
        comm.Parameters.AddWithValue("$telefon", z.Telefon);
        comm.Parameters.AddWithValue("$rower", z.Rower);
        comm.Parameters.AddWithValue("$opis", z.Opis);
        comm.Parameters.AddWithValue("$data", z.Przyjeto.ToString("O"));
        comm.Parameters.AddWithValue("$status", (int)z.Status);
        comm.Parameters.AddWithValue("$koszt", z.Koszt);

        long noweId = (long)comm.ExecuteScalar()!;
        z.Numer = (int)noweId;
    }
    /// <summary>
    /// aktuailzacja w bazie informacji i statusu dla stworzonego wczesniej zlecenia
    /// </summary>
    public void Aktualizuj(Zlecenie z)
    {
        using var connect = new SqliteConnection(connectString);
        connect.Open();

        var comm = connect.CreateCommand();
        //nadpisywanie danych i statusu o podanym numerze
        comm.CommandText = @"UPDATE Zlecenia SET Klient=$klient, Telefon=$telefon, Rower = $rower, Opis = $opis, Status = $status, Koszt = $koszt
        WHERE Numer = $numer;";
        comm.Parameters.AddWithValue("$klient", z.Klient);
        comm.Parameters.AddWithValue("$telefon", z.Telefon);
        comm.Parameters.AddWithValue("$rower", z.Rower);
        comm.Parameters.AddWithValue("$opis", z.Opis);
        comm.Parameters.AddWithValue("$status", (int)z.Status);
        comm.Parameters.AddWithValue("$koszt", z.Koszt);
        comm.Parameters.AddWithValue("$numer", z.Numer);
        comm.ExecuteNonQuery();
    }
    /// <summary>
    /// usuwanie z bazy zleceń o podanym numerze
    /// </summary>
    public void Usun(int numer)
    {
        using var connect = new SqliteConnection(connectString);
        connect.Open();
        //usuwanie z bazy wiersza, którego numer się zhadza z podanym nr zlecenia
        var comm = connect.CreateCommand();
        comm.CommandText = @"DELETE FROM Zlecenia WHERE Numer=$numer;";
        comm.Parameters.AddWithValue("$numer", numer);
        comm.ExecuteNonQuery();
    }
}