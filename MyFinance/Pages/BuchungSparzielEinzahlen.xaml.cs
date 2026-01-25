using System;
using System.Windows;
using System.Windows.Controls;
using MyFinance.Models;
using MyFinance.Repositories;
using System.Collections.Generic;
using MaterialDesignThemes.Wpf;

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

            SnackbarBuchungSparziel.MessageQueue = new SnackbarMessageQueue();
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
                SnackbarBuchungSparziel.MessageQueue.Enqueue($"Fehler beim Laden der Sparziele:\n{ex.Message}");
            }
        }

        private void SpeichernButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validierung
                if (SparzielComboBox.SelectedItem == null)
                {
                    SnackbarBuchungSparziel.MessageQueue.Enqueue("Bitte wählen Sie ein Sparziel aus.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(BetragTextBox.Text))
                {
                    SnackbarBuchungSparziel.MessageQueue.Enqueue("Bitte geben Sie einen Betrag ein.");
                    return;
                }

                if (!decimal.TryParse(BetragTextBox.Text, out decimal betrag) || betrag <= 0)
                {
                    SnackbarBuchungSparziel.MessageQueue.Enqueue("Bitte geben Sie einen gültigen Betrag größer als 0 ein.");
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
                        SnackbarBuchungSparziel.MessageQueue.Enqueue(
                            $"Der Auszahlungsbetrag ({betrag:F2} €) ist größer als der aktuelle Stand ({ausgewähltesSparziel.Aktuell:F2} €).\n\n" +
                            "Bitte geben Sie einen kleineren Betrag ein.");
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
                    SnackbarBuchungSparziel.MessageQueue.Enqueue("Buchung erfolgreich erstellt!");

                    // Zurück zur vorherigen Seite
                    if (NavigationService != null && NavigationService.CanGoBack)
                    {
                        NavigationService.GoBack();
                    }
                }
                else
                {
                    SnackbarBuchungSparziel.MessageQueue.Enqueue("Fehler beim Erstellen der Buchung.");
                }
            }
            catch (Exception ex)
            {
                SnackbarBuchungSparziel.MessageQueue.Enqueue($"Fehler beim Erstellen der Buchung:\n{ex.Message}");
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