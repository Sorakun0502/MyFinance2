using MyFinance.Models;
using MyFinance.Pages;
using MyFinance.Repositories;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MyFinance
{
    /// <summary>
    /// Interaktionslogik für SparPlaner.xaml
    /// </summary>
    public partial class SparPlaner : Page
    {
        public ObservableCollection<Sparziel> SparzieleListe { get; set; }
        public ObservableCollection<BuchungSparziel> BuchungsListe { get; set; }

        private readonly SparzielRepository _sparzielRepository;
        private readonly BuchungSparzielRepository _buchungRepository;

        public SparPlaner()
        {
            InitializeComponent();

            _sparzielRepository = new SparzielRepository();
            _buchungRepository = new BuchungSparzielRepository();

            SparzieleListe = new ObservableCollection<Sparziel>();
            BuchungsListe = new ObservableCollection<BuchungSparziel>();

            LadeSparziele();
            LadeBuchungen();

            SparzieleItems.ItemsSource = SparzieleListe;
            BuchungenGrid.ItemsSource = BuchungsListe;

            this.Loaded += Page_Loaded;
        }

        private void LadeSparziele()
        {
            try
            {
                SparzieleListe.Clear();
                var sparziele = _sparzielRepository.GetSparzielByUser(UserSession.UserId);
                foreach (var sz in sparziele)
                {
                    SparzieleListe.Add(sz);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Laden der Sparziele:\n{ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LadeBuchungen()
        {
            try
            {
                BuchungsListe.Clear();
                var buchungen = _buchungRepository.GetBuchungenByUser(UserSession.UserId);
                foreach (var buchung in buchungen)
                {
                    BuchungsListe.Add(buchung);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Laden der Buchungen:\n{ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Sparziel_Click(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (sender is Border border && border.DataContext is Sparziel ausgewaehltessparziel)
                {
                    NavigationService?.Navigate(new SparzielDetailsPage(ausgewaehltessparziel));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Öffnen der Details:\n{ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NeuesSparzielButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ContentFrame.NavigationService.Navigate(new NeuesSparzielPage());
        }

        private void Zurueck_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void EinzahlenButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ContentFrame.NavigationService.Navigate(new BuchungSparzielEinzahlen());
        }

        private void AuszahlenButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ContentFrame.NavigationService.Navigate(new BuchungSparzielEinzahlen());
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LadeSparziele();
            LadeBuchungen();
        }

        private void BuchungenGrid_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
        }

        private void BuchungLoeschen_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (BuchungenGrid.SelectedItem == null)
                {
                    MessageBox.Show("Bitte wählen Sie eine Buchung aus.", "Hinweis", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                BuchungSparziel zuLoeschendeBuchung = (BuchungSparziel)BuchungenGrid.SelectedItem;

                var result = MessageBox.Show(
                    $"Möchten Sie die Buchung vom {zuLoeschendeBuchung.Datum:dd.MM.yyyy} ({zuLoeschendeBuchung.Betrag:F2} €) wirklich löschen?",
                    "Buchung löschen",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    bool erfolg = _buchungRepository.DeleteBuchung(zuLoeschendeBuchung.B_ID);

                    if (erfolg)
                    {
                        MessageBox.Show("Buchung erfolgreich gelöscht.", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                        LadeSparziele();
                        LadeBuchungen();
                    }
                    else
                    {
                        MessageBox.Show("Fehler beim Löschen der Buchung.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Löschen der Buchung:\n{ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}