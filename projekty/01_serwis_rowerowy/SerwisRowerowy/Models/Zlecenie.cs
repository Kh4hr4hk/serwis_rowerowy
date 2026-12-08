// Plik: Models/Zlecenie.cs
// Opis: Model danych dla pojedynczego zlecenia w serwisie
// Etap: 3

namespace SerwisRowerowy.Models;

/// <summary>
/// pojedyncze zlecenie w serwisie rowerowym
/// </summary>
public class Zlecenie
{

    public int Numer { get; set; }
    public string Klient { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Rower { get; set; } = string.Empty;
    public string Opis { get; set; } = string.Empty;
    public DateTime Przyjeto { get; set; }

/// <summary>
/// tworzenie nowego, pustego zlecenia
/// </summary>
    public Zlecenie() { }
}