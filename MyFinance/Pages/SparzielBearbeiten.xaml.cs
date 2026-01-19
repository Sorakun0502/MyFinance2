using MyFinance.Models;
using MyFinance.Repositories;
using System;
using System.Windows;
using System.Windows.Controls;

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für SparzielBearbeitenPage.xaml
    /// </summary>
    public partial class SparzielBearbeitenPage : Page
    {
        private readonly SparzielRepository _repository;
        private readonly Sparziel _zuBearbeitendesSparziel;

        public SparzielBearbeitenPage(Sparziel sparziel)
        {
            InitializeComponent();
            _repository = new SparzielRepository();
            _zuBearbeitendesSparziel = sparziel;

            // Felder mit aktuellen Werten füllen
            BezeichnungTextBox.Text = sparziel.Bezeichnung;
            ZielbetragTextBox.Text = sparziel.Betrag.ToString("F2");
            AktuellerStandText.Text = $"Aktueller Stand: {sparziel.Aktuell:F2} €";

            this.KeyDown += SparzielBearbeitenPage_KeyDown;
        }

        private void SparzielBearbeitenPage_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                SpeichernButton_Click(this, new RoutedEventArgs());
            }
        }

        private void SpeichernButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validierung
                string neueBezeichnung = BezeichnungTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(neueBezeichnung))
                {
                    MessageBox.Show("Bitte geben Sie eine Bezeichnung ein.",
                        "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(ZielbetragTextBox.Text, out decimal neuerZielbetrag) || neuerZielbetrag <= 0)
                {
                    MessageBox.Show("Bitte geben Sie einen gültigen Zielbetrag größer als 0 ein.",
                        "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Warnung wenn neuer Zielbetrag kleiner als aktueller Stand
                if (neuerZielbetrag < _zuBearbeitendesSparziel.Aktuell)
                {
                    var result = MessageBox.Show(
                        $"Der neue Zielbetrag ({neuerZielbetrag:F2} €) ist kleiner als der aktuelle Stand ({_zuBearbeitendesSparziel.Aktuell:F2} €).\n\n" +
                        "Möchten Sie trotzdem fortfahren?",
                        "Warnung",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (result != MessageBoxResult.Yes)
                        return;
                }

                // Sparziel aktualisieren
                bool erfolg = _repository.UpdateSparziel(
                    _zuBearbeitendesSparziel.SZ_ID,
                    neueBezeichnung,
                    neuerZielbetrag);

                if (erfolg)
                {
                    MessageBox.Show("Sparziel erfolgreich aktualisiert!",
                        "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Zurück zur vorherigen Seite
                    if (NavigationService != null && NavigationService.CanGoBack)
                    {
                        NavigationService.GoBack();
                    }
                }
                else
                {
                    MessageBox.Show("Fehler beim Aktualisieren des Sparziels.",
                        "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Aktualisieren des Sparziels:\n{ex.Message}",
                    "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AbbrechenButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}