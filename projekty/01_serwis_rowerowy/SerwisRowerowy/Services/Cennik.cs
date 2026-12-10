// Plik: Services/Cennik.cs
// Opis: obliczanie wyceny i cennik usług serwisu rowerowego
// Etap: 5

using SerwisRowerowy.Models;

namespace SerwisRowerowy.Services;
/// <summary>
/// przechowywanie usług serwisu i obliczanie ich kosztu
/// </summary>
public class Cennik
{
    public List<Usluga> Uslugi { get; set; } = new List<Usluga>();

    /// <summary>
    /// tworzy w konstruktorze 5 usług w liście
    /// </summary>
    public Cennik() {
        //ŹRÓDŁO: https://learn.microsoft.com/pl-pl/dotnet/csharp/programming-guide/classes-and-structs/object-and-collection-initializers
        //WYJAŚNIENIE: tworzenie nowych obiektów klasy Usługa i przypisywanie im wartości (nazwa i cena)
        Uslugi.Add(new Usluga { Nazwa = "Przegląd podstawowy", Cena = 120});
        Uslugi.Add(new Usluga { Nazwa = "Regulacja przerzutek", Cena = 40 });
        Uslugi.Add(new Usluga { Nazwa = "Wymiana dętki", Cena = 25 });
        Uslugi.Add(new Usluga { Nazwa = "Centrowanie koła", Cena = 50 });
        Uslugi.Add(new Usluga { Nazwa = "Wymiana łancucha", Cena = 35 });
    }

    /// <summary>
    /// wycena wybranych usług i zwrócenie ich łacznego ksoztu
    /// </summary>
    public decimal Wycen(IEnumerable<Usluga> wybrane)
    {
        if (wybrane == null) return 0;
        decimal suma = 0;
        foreach(Usluga u in wybrane)
        {
            suma += u.Cena;
        }
        return suma;
    }
}