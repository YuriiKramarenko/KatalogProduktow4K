using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace KatalogProduktow4K
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Produkt> produkty { get; set; } = new ObservableCollection<Produkt>();

        private ICollectionView widok;
        public MainWindow()
        {
            InitializeComponent();
            KategorieComboBox.ItemsSource = new string[] { "Elektronika", "Odzież", "Książki", "Meble" };
            KategorieComboBox.SelectedIndex = 0;
            produkty.Add(new Produkt { Nazwa = "Laptop", Cena = 3500, Ilosc = 5, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Koszula", Cena = 120, Ilosc = 10, Kategoria = "Odzież" });
            produkty.Add(new Produkt { Nazwa = "Słuchawki", Cena = 250, Ilosc = 0, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Monitor", Cena = 900, Ilosc = 3, Kategoria = "Elektronika" });
            produkty.Add(new Produkt { Nazwa = "Kurtka", Cena = 450, Ilosc = 2, Kategoria = "Odzież" });
            produkty.Add(new Produkt { Nazwa = "Lalka (powieść)", Cena = 39, Ilosc = 25, Kategoria = "Książki" });
            produkty.Add(new Produkt { Nazwa = "Atlas świata", Cena = 89, Ilosc = 0, Kategoria = "Książki" });
            produkty.Add(new Produkt { Nazwa = "Krzesło biurowe", Cena = 650, Ilosc = 4, Kategoria = "Meble" });
            DataContext = this;
            widok =  CollectionViewSource.GetDefaultView(produkty);
            widok.Filter = PasujeDoFiltra;

            FiltrKategoriiComboBox.ItemsSource = new string[] { "Wszystkie", "Elektronika", "Odzież", "Książki", "Meble" };
            FiltrKategoriiComboBox.SelectedIndex = 0;
        }

        private bool PasujeDoFiltra(object o)
        {
            if(o is not Produkt p) return false;
            string szukanaNazwa = SzukajTextBox.Text.Trim().ToLower();
            //if (string.IsNullOrEmpty(szukanaNazwa)) return true;
            //return p.Nazwa.ToLower().Contains(szukanaNazwa);
            bool nazwaPasuje = string.IsNullOrEmpty(szukanaNazwa) || p.Nazwa.ToLower().Contains(szukanaNazwa);
            bool kategoriaPasuje = FiltrKategoriiComboBox.SelectedItem as string == "Wszystkie" || p.Kategoria == FiltrKategoriiComboBox.SelectedItem as string;
            return nazwaPasuje && kategoriaPasuje;
        }

        private void SzukajTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            widok.Refresh();
        }

        private void FiltrKategoriiComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            widok?.Refresh();
        }


        private void Oblicz(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ceny";
                return;
            }
            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0)
            {
                WynikTextBlock.Text = "Niepoprawna wartość ilości";
                return;
            }
   
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";

            double wartoscZamowienia = cena * ilosc;

            if (PromocjaCheckBox.IsChecked == true)
            {
                wartoscZamowienia *= 0.9;
            }
      
            WynikTextBlock.Text = $"{NazwaTextBox.Text} ({kategoria}): {wartoscZamowienia:F2} zł";
        }

        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            string nazwa = NazwaTextBox.Text;
            double cena = double.Parse(CenaTextBox.Text);  
            int ilosc = int.Parse(IloscTextBox.Text);
            string kategoria = KategorieComboBox.SelectedItem as string ?? "brak kategorii";
            produkty.Add(new Produkt { Nazwa = nazwa, Cena = cena, Ilosc = ilosc, Kategoria = kategoria });
        }

        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is Produkt wybranyProdukt)
            {
                MessageBoxResult wynik = MessageBox.Show(
                    $"Czy na pewno chcesz usunąć produkt: {wybranyProdukt.Nazwa}?",
                    "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (wynik == MessageBoxResult.Yes)
                {
                    produkty.Remove(wybranyProdukt);
                }
            }
        }

        private void PokazZaznaczony(object sender, SelectionChangedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt p) return;
            NazwaTextBox.Text = p.Nazwa;
            CenaTextBox.Text = p.Cena.ToString("F2");
            IloscTextBox.Text = p.Ilosc.ToString();
        }

        private void Zapisz(object sender, RoutedEventArgs e)
        {
            if (ListaProduktow.SelectedItem is not Produkt p) return;
            if (!double.TryParse(CenaTextBox.Text, out double cena) || cena < 0) return;
            if (!int.TryParse(IloscTextBox.Text, out int ilosc) || ilosc < 0) return;

            p.Nazwa = NazwaTextBox.Text;
            p.Cena = cena;
            p.Ilosc = ilosc;
            WynikTextBlock.Text = $"Zapisano zmiany dla produktu: {p.Nazwa}";
        }

        private void Przelicz(object sender, RoutedEventArgs e)
        {
            if (!produkty.Any())
            {
                StatystykiTextBlock.Text = "Brak produktów.";
                return;
            }
            double wartosc = produkty.Sum(p => p.Cena * p.Ilosc);

            double srednia = produkty.Average(p => p.Cena);

            Produkt najdrozszy = produkty.OrderByDescending(p => p.Cena).First();

            int brakNaStanie = produkty.Count(p => p.Ilosc == 0);

            string kategorie = string.Join(", ", produkty.Select(p => p.Kategoria).Distinct());

            StatystykiTextBlock.Text =
                $"Liczba produktów: {produkty.Count}\n" +
                $"Wartość magazynu: {wartosc:F2} zł\n" +
                $"Średnia cena: {srednia:F2} zł\n" +
                $"Najdroższy: {najdrozszy.Nazwa}\n" +
                $"Brak na stanie: {brakNaStanie}\n" +
                $"Kategorie: {kategorie}";
        }

        private void SortowanieComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (widok == null) return;

            widok.SortDescriptions.Clear();
            switch (SortowanieComboBox.SelectedItem as string)
            {
                case "Alfabetycznie":
                    widok.SortDescriptions.Add(new SortDescription("Nazwa", ListSortDirection.Ascending));
                    break;
                case "Cena rosnąco":
                    widok.SortDescriptions.Add(new SortDescription("Cena", ListSortDirection.Ascending));
                    break;
                case "Cena malejąco":
                    widok.SortDescriptions.Add(new SortDescription("Cena", ListSortDirection.Descending));
                    break;
                default:
                    break;
            }
        }
    }
}
