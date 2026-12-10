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
    /// 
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
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
        }
    }
/// <summary>
/// tworzenie nowego, pustego zlecenia
/// </summary>
    public Zlecenie() { }

    //ŹRÓDŁO: https://doc.esri.com/en/arcgis-pro/latest/sdk/api-reference/topic10188.html
    //WYJAŚNIENIE: 
    public event PropertyChangedEventHandler? PropertyChanged;

    public void Zmiana (string nazwaWlasciwosci)
    {
        //ŹRÓDŁO: https://learn.microsoft.com/pl-pl/dotnet/api/system.componentmodel.inotifypropertychanged.propertychanged?view=net-10.0
        //WYJAŚNIENIE: 
        if (PropertyChanged != null)
        {
            //ŹRÓDŁO: https://www.reddit.com/r/learnprogramming/comments/jcuock/propertychangedinvoked_syntax_explanation/
            //WYJAŚNIENIE: 
            PropertyChanged(this, new PropertyChangedEventArgs(nazwaWlasciwosci));
        }
    }
}