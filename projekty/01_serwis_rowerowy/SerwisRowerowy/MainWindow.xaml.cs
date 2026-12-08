// Plik: MainWindow.xaml.cs
// Opis: Obsługa formularza i przyjmowanie roweru do serwisu
// Etap: 2

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SerwisRowerowy;


/// <summary>
/// Widok aplikacji serwisu rowerowego, które służy do przyjmowania zleceń
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    /// inicjalizacja  komponentów głownego okna aplikacji
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// po kliknięciu przycisku odbywa się walidacja danych z formularza, a potem dodawanie nowego zlecenia do listy lub ostrzeżenie o błędnych dnaych
    /// </summary>
    private void BtnPrzyjmij_Click(object sender, RoutedEventArgs e)
    {
        string klient = txtKlient.Text.Trim();
        string telefon = txtTelefon.Text.Trim();
        string rower = txtRower.Text.Trim();
        string opis = txtOpis.Text.Trim();

        if (string.IsNullOrWhiteSpace(klient) && (string.IsNullOrWhiteSpace(rower)))
        {
            // ŹRÓDŁO: https://wpf-tutorial.com/dialogs/the-messagebox/
            // WYJAŚNIENIE: MessageBox dostaje 4 parametr, który sprawia, że pojawia się dedykowana ikona
            MessageBox.Show("Podaj dane klienta i roweru", "Ostrzeżenie", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }else if (string.IsNullOrWhiteSpace(rower))
        {
            MessageBox.Show("Podaj dane roweru", "Ostrzeżenie", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        } else if (string.IsNullOrWhiteSpace(klient))
        {
            MessageBox.Show("Podaj dane klienta", "Ostrzeżenie", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        string wpis = $"{klient}: telefon {telefon} | Rower: {rower}, opis usterki: {opis}";
        lstZlecenia.Items.Add(wpis);

        txtKlient.Clear();
        txtTelefon.Clear();
        txtRower.Clear();
        txtOpis.Clear();

        MessageBox.Show($"Przyjęto zlecenie nr {lstZlecenia.Items.Count}", "Przyjęto", MessageBoxButton.OK);
    }
}