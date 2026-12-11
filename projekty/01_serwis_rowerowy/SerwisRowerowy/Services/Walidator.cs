//Plik: Services/Walidator.cs
//Opis: Walidacja danych klienta, telefonu 
//Etap: 3

namespace SerwisRowerowy.Services;

/// <summary>
/// Odpowiada za walidacje danych klienta i telefonu z formularza
/// </summary>
public class Walidator
{
    /// <summary>
    /// sprawdza czy telefon jest poprawny (zawiera 9 cyfr, może zawierać spacje)
    /// </summary>
    public static bool CzyPoprawnyTelefon(string tel)
    {
        if (string.IsNullOrWhiteSpace(tel))
        {
            return false;
        } else {
            //ŹRÓDŁO: https://learn.microsoft.com/pl-pl/dotnet/api/system.string.replace?view=net-11.0
            //WYJAŚNIENIE: pozwala usunąć wszystkie spacje dla łatwego sprawdzenia poprawności telefonu
            tel = tel.Trim().Replace(" ","");
            if (tel.Length == 9)
            {
                foreach (char d in tel)
                {
                    //ŹRÓDŁO: https://learn.microsoft.com/pl-pl/dotnet/api/system.char.isdigit?view=net-10.0
                    //WYJAŚNIENIE: sprawdza czy podany char NIE JEST cyfrą
                    if (!char.IsDigit(d))
                    {
                        return false;
                    }
                }
                return true;
            } else
            {
                return false;
            }
        } }

    /// <summary>
    /// sprawdza czy klient jest poprawny (min. 3 znaki bez spacji na brzegach)
    /// </summary>
    public static bool CzyPoprawnyKlient(string klient)
    {
        if (string.IsNullOrWhiteSpace(klient))
        {
            return false;
        } else {
            if (klient.Trim().Length >= 3)
            {
                return true;
            } else
            {
                return false;
            }
        }
    }
}