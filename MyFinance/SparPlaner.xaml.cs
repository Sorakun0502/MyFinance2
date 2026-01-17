using MyFinance.Models;
using MyFinance.Pages;
using MyFinance.Repositories;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MyFinance
{
    /// <summary>
    /// Interaktionslogik für SparPlaner.xaml
    /// </summary>
    public partial class SparPlaner : Page
    {
        // ObservableCollection: automatische Aktualisierung der UI bei Änderung
        public ObservableCollection<Sparziel> SparzieleListe { get; set; }
        public ObservableCollection<BuchungSparziel> BuchungsListe { get; set; }

        private readonly SparzielRepository _sparzielRepository;
        private readonly BuchungSparzielRepository _buchungRepository;

        public SparPlaner()
        {
            InitializeComponent();

            // Repositories initialisieren
            _sparzielRepository = new SparzielRepository();
            _buchungRepository = new BuchungSparzielRepository();

            // Collections initialisieren
            SparzieleListe = new ObservableCollection<Sparziel>();
            BuchungsListe = new ObservableCollection<BuchungSparziel>();

            // Daten laden
            LadeSparziele();
            LadeBuchungen();

            // Collections an die UI binden
            SparzieleItems.ItemsSource = SparzieleListe;
            BuchungenGrid.ItemsSource = BuchungsListe;

            // Loaded Event registrieren
            this.Loaded += Page_Loaded;
        }

        /// <summary>
        /// Lädt alle Sparziele des aktuellen Benutzers aus der Datenbank
        /// </summary>
        private void LadeSparziele()
        {
            try
            {
                SparzieleListe.Clear();

                var sparziele = _sparzielRepository.GetSparzielByUser(UserSession.UserId);

                foreach (var sparziel in sparziele)
                {
                    SparzieleListe.Add(sparziel);
                }

                // Leer-Zustand behandeln
                if (SparzieleListe.Count == 0)
                {
                    MessageBox.Show(
                        "Sie haben noch keine Sparziele erstellt.\n\n" +
                        "Klicken Sie auf 'Neues Sparziel', um Ihr erstes Sparziel anzulegen!",
                        "Keine Sparziele vorhanden",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Laden der Sparziele:\n{ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Lädt alle Buchungen des aktuellen Benutzers aus der Datenbank
        /// </summary>
        private void LadeBuchungen()
        {
            try
            {
                BuchungsListe.Clear();

                // Buchungen aus der Datenbank laden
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

        private void NeuesSparzielButton_Click(object sender, RoutedEventArgs e)
        {
            // Navigiere zur NeuesSparzielPage
            ((MainWindow)Application.Current.MainWindow).ContentFrame.NavigationService.Navigate(new NeuesSparzielPage());
        }

        private void Zurueck_Click(object sender, RoutedEventArgs e)
        {
            // Zurück zur vorherigen Seite
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void EinzahlenButton_Click(object sender, RoutedEventArgs e)
        {
            // Navigiere zur Buchungsseite
            ((MainWindow)Application.Current.MainWindow).ContentFrame.NavigationService.Navigate(new BuchungSparzielEinzahlen());
        }

        private void AuszahlenButton_Click(object sender, RoutedEventArgs e)
        {
            // Navigiere zur Buchungsseite (gleiche Seite, unterschiedlicher Typ wird dort gewählt)
            ((MainWindow)Application.Current.MainWindow).ContentFrame.NavigationService.Navigate(new BuchungSparzielEinzahlen());
        }

        private void SparzielBearbeitenButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (SparzieleListe.Count == 0)
                {
                    MessageBox.Show("Es sind keine Sparziele vorhanden.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Zeige Auswahldialog
                var auswahlWindow = new SparzielAuswahlWindow(SparzieleListe);
                if (auswahlWindow.ShowDialog() == true && auswahlWindow.AusgewähltesSparziel != null)
                {
                    var zuBearbeitendesSparziel = auswahlWindow.AusgewähltesSparziel;

                    // Navigiere zur Bearbeiten-Seite
                    ((MainWindow)Application.Current.MainWindow).ContentFrame.NavigationService.Navigate(
                        new SparzielBearbeitenPage(zuBearbeitendesSparziel));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Öffnen der Bearbeitungs-Seite:\n{ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SparzielLoeschenButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Prüfe ob ein Sparziel ausgewählt ist
                if (SparzieleItems.Items.Count == 0)
                {
                    MessageBox.Show("Es sind keine Sparziele vorhanden.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Hole das ausgewählte Sparziel (wir nehmen das erste für jetzt)
                // TODO: Später können wir eine Auswahl-Funktion hinzufügen
                if (SparzieleListe.Count == 0)
                {
                    MessageBox.Show("Bitte wählen Sie ein Sparziel aus.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Zeige Auswahldialog
                var auswahlWindow = new SparzielAuswahlWindow(SparzieleListe);
                if (auswahlWindow.ShowDialog() == true && auswahlWindow.AusgewähltesSparziel != null)
                {
                    var zuLoeschendesSparziel = auswahlWindow.AusgewähltesSparziel;

                    // Bestätigungsdialog
                    var result = MessageBox.Show(
                        $"Möchten Sie das Sparziel '{zuLoeschendesSparziel.Bezeichnung}' wirklich löschen?\n\n" +
                        $"Alle zugehörigen Buchungen werden ebenfalls gelöscht!",
                        "Sparziel löschen",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Sparziel aus Datenbank löschen
                        bool erfolg = _sparzielRepository.DeleteSparziel(zuLoeschendesSparziel.SZ_ID);

                        if (erfolg)
                        {
                            MessageBox.Show("Sparziel erfolgreich gelöscht.", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);

                            // Daten neu laden
                            LadeSparziele();
                            LadeBuchungen();
                        }
                        else
                        {
                            MessageBox.Show("Fehler beim Löschen des Sparziels.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Löschen des Sparziels:\n{ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Wird aufgerufen wenn die Seite wieder sichtbar wird (z.B. nach GoBack)
        /// </summary>
        // Event Handler für Loaded Event - wird aufgerufen wenn die Seite geladen wird
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Daten neu laden wenn wir zur Seite zurückkehren
            LadeSparziele();
            LadeBuchungen();
        }

        private void BuchungenGrid_MouseRightButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Context Menu wird automatisch angezeigt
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

                // Bestätigungsdialog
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

                        // Daten neu laden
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