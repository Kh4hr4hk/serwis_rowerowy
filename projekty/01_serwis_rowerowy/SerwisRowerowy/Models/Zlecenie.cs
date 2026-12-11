// Plik: Models/Zlecenie.cs
// Opis: Model danych dla pojedynczego zlecenia w serwisie
// Etap: 3
using System.Runtime.CompilerServices;
using System.ComponentModel;
namespace SerwisRowerowy.Models;

/// <summary>
/// pojedyncze zlecenie w serwisie rowerowym
/// </summary>
public class Zlecenie : INotifyPropertyChanged
{

    public int Numer { get; set; }
    public string Klient { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Rower { get; set; } = string.Empty;
    public string Opis { get; set; } = string.Empty;
    public DateTime Przyjeto { get; set; }
    private StatusZlecenia status = StatusZlecenia.Przyjete;
    public decimal Koszt { get; set; }

    /// <summary>
    /// obecny status zlecenia, interface wi eo jego zmianie
    /// </summary>
    public StatusZlecenia Status
    {
        get
        {
            return status;
        }
        set
        {
            status = value;
            //ŹRÓDŁO: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/strings/nameof
            //WYJAŚNIENIE: zwraca nazwe wlasciwosci jako zwyczajny tekst i wysylamy do okna info,
            //jakie pole się zmieniło. Natomiast PropertyChanged? sprawdza czy tabela nasluchuje zmian,
            //jesli nie to program omija linię, ianczej uruchamia PropertyChanged co informuje okno o koniecznosci odswiezenia
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
        }
    }
/// <summary>
/// tworzenie nowego, pustego zlecenia
/// </summary>
    public Zlecenie() { }

    //ŹRÓDŁO: https://doc.esri.com/en/arcgis-pro/latest/sdk/api-reference/topic10188.html
    //WYJAŚNIENIE: zdarzenie wymagane przez INotifyPropertyChanged, wiadomo o zmianie wlasciwosci
    public event PropertyChangedEventHandler? PropertyChanged;

}