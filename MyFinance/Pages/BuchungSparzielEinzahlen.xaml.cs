using System;
using System.Windows;
using System.Windows.Controls;
using MyFinance.Models;
using MyFinance.Repositories;
using System.Collections.Generic;

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für BuchungSparzielEinzahlen.xaml
    /// </summary>
    public partial class BuchungSparzielEinzahlen : Page
    {
        private readonly BuchungSparzielRepository _buchungRepository;
        private readonly SparzielRepository _sparzielRepository;

        public BuchungSparzielEinzahlen()
        {
            InitializeComponent();
            _buchungRepository = new BuchungSparzielRepository();
            _sparzielRepository = new SparzielRepository();

            // Sparziele laden
            LadeSparziele();

            this.KeyDown += Page_KeyDown;
        }

        private void Page_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                SpeichernButton_Click(this, new RoutedEventArgs());
            }
        }

        /// <summary>
        /// Lädt alle Sparziele des Benutzers in die ComboBox
        /// </summary>
        private void LadeSparziele()
        {
            try
            {
                var sparziele = _sparzielRepository.GetSparzielByUser(UserSession.UserId);
                SparzielComboBox.ItemsSource = sparziele;

                if (sparziele.Count > 0)
                {
                    SparzielComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Laden der Sparziele:\n{ex.Message}",
                    "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SpeichernButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validierung
                if (SparzielComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Bitte wählen Sie ein Sparziel aus.",
                        "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(BetragTextBox.Text))
                {
                    MessageBox.Show("Bitte geben Sie einen Betrag ein.",
                        "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(BetragTextBox.Text, out decimal betrag) || betrag <= 0)
                {
                    MessageBox.Show("Bitte geben Sie einen gültigen Betrag größer als 0 ein.",
                        "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Sparziel holen
                Sparziel ausgewähltesSparziel = (Sparziel)SparzielComboBox.SelectedItem;

                // Betrag anpassen je nach Typ
                bool istEinzahlung = EinzahlungRadio.IsChecked == true;

                // Bei Auszahlung prüfen ob genug Geld vorhanden ist
                if (!istEinzahlung)
                {
                    if (betrag > ausgewähltesSparziel.Aktuell)
                    {
                        MessageBox.Show(
                            $"Der Auszahlungsbetrag ({betrag:F2} €) ist größer als der aktuelle Stand ({ausgewähltesSparziel.Aktuell:F2} €).\n\n" +
                            "Bitte geben Sie einen kleineren Betrag ein.",
                            "Nicht genug Guthaben",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                        return;
                    }

                    // Zusätzliche Warnung bei großer Auszahlung
                    if (betrag >= ausgewähltesSparziel.Aktuell * 0.8m) // Mehr als 80% des Guthabens
                    {
                        var result = MessageBox.Show(
                            $"Sie möchten {betrag:F2} € von Ihrem Sparziel '{ausgewähltesSparziel.Bezeichnung}' auszahlen.\n" +
                            $"Dies entspricht {(betrag / ausgewähltesSparziel.Aktuell * 100):F0}% Ihres aktuellen Guthabens.\n\n" +
                            "Möchten Sie fortfahren?",
                            "Große Auszahlung",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Question);

                        if (result != MessageBoxResult.Yes)
                            return;
                    }
                }

                decimal finalerBetrag = istEinzahlung ? betrag : -betrag;

                // Notiz holen
                string notiz = NotizTextBox.Text;

                // Buchung erstellen
                long buchungId = _buchungRepository.AddBuchung(
                    ausgewähltesSparziel.SZ_ID,
                    finalerBetrag,
                    notiz);

                if (buchungId > 0)
                {
                    MessageBox.Show("Buchung erfolgreich erstellt!",
                        "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Zurück zur vorherigen Seite
                    if (NavigationService != null && NavigationService.CanGoBack)
                    {
                        NavigationService.GoBack();
                    }
                }
                else
                {
                    MessageBox.Show("Fehler beim Erstellen der Buchung.",
                        "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Erstellen der Buchung:\n{ex.Message}",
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