// Plik: MainWindow.xaml.cs
// Opis: Obsługa formularza i przyjmowanie roweru do serwisu
// Etap: 6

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
using SerwisRowerowy.Services;
using System.Linq;
using SerwisRowerowy.Models;
using System.Collections.ObjectModel;

namespace SerwisRowerowy;


/// <summary>
/// Widok aplikacji serwisu rowerowego, które służy do przyjmowania zleceń
/// </summary>
public partial class MainWindow : Window
{
    private Cennik cennik = new Cennik();
    private ZleceniaRepository repo = new ZleceniaRepository("Data Source=serwis.db");
    private ObservableCollection<Zlecenie> zlecenia = new ObservableCollection<Zlecenie>();
    private int numerZlecenia = 1;
    /// <summary>
    /// inicjalizacja  komponentów głownego okna aplikacji
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        repo.Inicjalizuj();
        List<Zlecenie> bazowe = repo.PobierzWszystkie();
        foreach (Zlecenie z in bazowe)
        {
            zlecenia.Add(z);
            if (z.Numer >= numerZlecenia) numerZlecenia = z.Numer + 1;
        }
        dgZlecenia.ItemsSource = zlecenia;
        cmbStatus.ItemsSource = Enum.GetValues(typeof(StatusZlecenia));
        lstUslugi.ItemsSource = cennik.Uslugi;
        cmbFiltr.Items.Add("Wszystkie");
        foreach(StatusZlecenia sz in Enum.GetValues(typeof(StatusZlecenia)))
        {
            cmbFiltr.Items.Add(sz);
        }
        cmbFiltr.SelectedIndex = 0;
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
        if (Walidator.CzyPoprawnyTelefon(telefon) == false && Walidator.CzyPoprawnyKlient(klient) == false)
        {
            MessageBox.Show("Podaj prawidłowe dane klienta i telefonu", "Ostrzeżenie", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        } else if (Walidator.CzyPoprawnyTelefon(telefon) == false)
        {
            MessageBox.Show("Podaj prawidłowy telefonu", "Ostrzeżenie", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        } else if (Walidator.CzyPoprawnyKlient(klient) == false)
        {
            MessageBox.Show("Podaj prawidłowe dane klienta", "Ostrzeżenie", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var wybrane = lstUslugi.SelectedItems.Cast<Usluga>();
        decimal koszt = cennik.Wycen(wybrane);

        Zlecenie zlecenie = new Zlecenie
        {
            Numer = numerZlecenia,
            Klient = klient,
            Telefon = telefon,
            Rower = rower,
            Opis = opis,
            Przyjeto = DateTime.Now,
            Koszt = koszt
        };
        repo.Dodaj(zlecenie);
        zlecenia.Add(zlecenie);
        txtKlient.Clear();
        txtTelefon.Clear();
        txtRower.Clear();
        txtOpis.Clear();
        FiltrOdswiezanie();
        lstUslugi.UnselectAll();
        MessageBox.Show($"Przyjęto zlecenie nr {zlecenie.Numer}", "Przyjęto", MessageBoxButton.OK);
        numerZlecenia++;

        AktualizacjaPodsumowania();
    }

    /// <summary>
    /// odpowiada za usuwanie zaznaczonego zlecenia
    /// </summary>
    private void BtnUsun_Click(object sender, RoutedEventArgs e) { 
        if (dgZlecenia.SelectedItem is Zlecenie wybrane)
        {
            //https://wpf-tutorial.com/dialogs/the-messagebox/
            MessageBoxResult wybor = MessageBox.Show("Usunąć zaznaczone zlecenie?", "Usuwanie", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
            if (wybor == MessageBoxResult.Yes)
            {
                repo.Usun(wybrane.Numer);
                zlecenia.Remove(wybrane);
                AktualizacjaPodsumowania();
            }        
        } else
        {
            MessageBox.Show("Nie wybrano zlecenia do usunięcia", "Usuwanie", MessageBoxButton.OK);
        }
        FiltrOdswiezanie();

    }

    /// <summary>
    /// po zmianie statusu wskazanego roweru odswieza ilosc nieodebranych zlecen
    /// </summary>
    private void CmbStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if(dgZlecenia.SelectedItem is Zlecenie wybrane)
        {
            repo.Aktualizuj(wybrane);
        }
        AktualizacjaPodsumowania();
        FiltrOdswiezanie();
    }

    /// <summary>
    /// liczenie ile zleceń nie zostalo odebranych i aktualizuje podsumowanie
    /// </summary>
    private void AktualizacjaPodsumowania()
    {
        int nieodebrane = 0;
        foreach (Zlecenie z in zlecenia)
        {
            if (z.Status != StatusZlecenia.Odebrane)
            {
                nieodebrane++;
            }
        } 
        lblPodsumowanie.Text = "Nieodebrane zlecenia: " + nieodebrane;
    }

    /// <summary>
    /// przelicza i wyswietla koszt wybranych uslug w serrwisie na bieżąco
    /// </summary>
    private void lstUslugi_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        //ŹRÓDŁO: https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.cast
        //WYJAŚNIENIE: zamienia wybane z ogólnego typu object na obiekty klasy Usluga
        var wybrane = lstUslugi.SelectedItems.Cast<Usluga>();
        decimal koszt = cennik.Wycen(wybrane);
        lblKoszt.Text = $"Koszt: {koszt} zł";

    }
    /// <summary>
    /// odswiezanie widoku tabeli po zmienieniu wybranego statusu
    /// </summary>
    private void cmbFiltr_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        FiltrOdswiezanie();
    }

    /// <summary>
    /// odswiezanie widoku w tabeli wg statusu filtra
    /// </summary>
    private void FiltrOdswiezanie()
    {
        if (cmbFiltr.SelectedItem is StatusZlecenia wybranyStatus)
        {
            List<Zlecenie> tmp = new List<Zlecenie>();

            foreach (Zlecenie z in zlecenia)
            {
                if (z.Status == wybranyStatus){
                    tmp.Add(z);
                }
            }
            dgZlecenia.ItemsSource = tmp;
        }else{
            dgZlecenia.ItemsSource = zlecenia;
        }
    }
}