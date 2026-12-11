//Plik: Models/StatusZlecenia.cs
//Opis: typ wyliczeniowy do okreslenia mozliwych statusow przy realizacji zamowienia
//Etap: 4

namespace SerwisRowerowy.Models;

//ŹRÓDŁO: https://www.w3schools.com/cs/cs_enums.php
//WYJAŚNIENIE: enum pozwala definiować stałą liste statusow, dzięki temu unika się literówek pózniejszych
/// <summary>
/// okreslanie możliwych etapow realizacji zlecenia
/// </summary>
public enum StatusZlecenia
{
    Przyjete,
    WNaprawie,
    Gotowe,
    Odebrane
}