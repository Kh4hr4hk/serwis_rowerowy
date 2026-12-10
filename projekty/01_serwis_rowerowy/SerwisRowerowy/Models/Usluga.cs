// Plik: Models/Usluga.cs
// Opis: pojedyncza usluga z serwisu rowerowego
// Etap: 5

namespace SerwisRowerowy.Models;
/// <summary>
/// Pojedyncza usluga z cennika
/// </summary>
public class Usluga
{
    public string Nazwa { get; set; } = string.Empty;
    public decimal Cena { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public override string ToString()
    {
        return $"{Nazwa} - ({Cena} zł)";
    }
}