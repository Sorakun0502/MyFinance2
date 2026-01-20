using MyFinance.Models;
using MyFinance.Repositories;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für SparzielDetailsPage.xaml
    /// </summary>
    public partial class SparzielDetailsPage : Page
    {
        private readonly Sparziel _sparziel;
        private readonly SparzielRepository _sparzielRepository;
        private readonly BuchungSparzielRepository _buchungRepository;

        public SparzielDetailsPage(Sparziel sparziel)
        {
            InitializeComponent();

            _sparziel = sparziel;
            _sparzielRepository = new SparzielRepository();
            _buchungRepository = new BuchungSparzielRepository();

            LadeSparzielDetails();

            this.Loaded += SparzielDetailsPage_Loaded;

            LadeSparzielDetails();
        }

        private void SparzielDetailsPage_Loaded(object sender, RoutedEventArgs e)
        {
            List<Sparziel> aktualisierteSparziele = _sparzielRepository.GetSparzielByUser(UserSession.UserId);

            Sparziel aktuellesSparziel = null;

            for (int i = 0; i < aktualisierteSparziele.Count; i++)
            {
                if (aktualisierteSparziele[i].SZ_ID == _sparziel.SZ_ID)
                {
                    aktuellesSparziel = aktualisierteSparziele[i];
                    break;
                }
            }

            if (aktuellesSparziel == null)
            {
                MessageBox.Show("Das Sparziel wurde gelöscht.", "Hinweis", MessageBoxButton.OK, MessageBoxImage.Information);

                if (NavigationService != null && NavigationService.CanGoBack)
                {
                    NavigationService.GoBack();
                }
                return;
            }

            _sparziel.Bezeichnung = aktuellesSparziel.Bezeichnung;
            _sparziel.Betrag = aktuellesSparziel.Betrag;
            _sparziel.Aktuell = aktuellesSparziel.Aktuell;
            _sparziel.User_ID = aktuellesSparziel.User_ID;

            LadeSparzielDetails();



        }

        /// <summary>
        /// Lädt alle Details des Sparziels und zeigt sie an
        /// </summary>
        private void LadeSparzielDetails()
        {
            try
            {
                // Basis-Informationen
                BezeichnungText.Text = _sparziel.Bezeichnung;
                FortschrittText.Text = _sparziel.FortschrittText;
                FortschrittBar.Value = _sparziel.Prozent;
                AktuellerStandText.Text = $"{_sparziel.Aktuell:F2} €";

                // Erstellungsdatum laden
                DateTime? erstellungsdatum = _sparzielRepository.GetErstellungsdatum(_sparziel.SZ_ID);
                if (erstellungsdatum.HasValue)
                {
                    ErstellungsdatumText.Text = erstellungsdatum.Value.ToString("dd.MM.yyyy");
                }
                else
                {
                    ErstellungsdatumText.Text = "Unbekannt";
                }

                // Letzte Einzahlung laden
                DateTime? letzteEinzahlung = _sparzielRepository.GetLetzteEinzahlung(_sparziel.SZ_ID);
                if (letzteEinzahlung.HasValue)
                {
                    LetzteEinzahlungText.Text = letzteEinzahlung.Value.ToString("dd.MM.yyyy");
                }
                else
                {
                    LetzteEinzahlungText.Text = "Keine Einzahlung";
                }

                // Transaktionen laden
                List<BuchungSparziel> transaktionen = _buchungRepository.GetBuchungenBySparziel(_sparziel.SZ_ID);
                TransaktionenGrid.ItemsSource = transaktionen;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Laden der Sparziel-Details:\n{ex.Message}",
                    "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ZurueckButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void BearbeitenButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new SparzielBearbeitenPage(_sparziel));
        }

        private void EinzahlenButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new BuchungSparzielEinzahlen());
        }

        private void LoeschenButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = MessageBox.Show(
                    $"Möchten Sie das Sparziel '{_sparziel.Bezeichnung}' wirklich löschen?\n\n" +
                    $"Alle zugehörigen Buchungen werden ebenfalls gelöscht!",
                    "Sparziel löschen",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    bool erfolg = _sparzielRepository.DeleteSparziel(_sparziel.SZ_ID);

                    if (erfolg)
                    {
                        MessageBox.Show("Sparziel erfolgreich gelöscht.",
                            "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Zurück zur SparPlaner-Seite
                        if (NavigationService != null && NavigationService.CanGoBack)
                        {
                            NavigationService.GoBack();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Fehler beim Löschen des Sparziels.",
                            "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Löschen des Sparziels:\n{ex.Message}",
                    "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}