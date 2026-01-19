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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MyFinance.Models;
using MyFinance.Repositories;

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für NeuesSparzielPage.xaml
    /// </summary>
    public partial class NeuesSparzielPage : Page
    {
        private readonly SparzielRepository _repository;

        public NeuesSparzielPage()
        {
            InitializeComponent();
            _repository = new SparzielRepository();

            this.KeyDown += NeuesSparzielPage_KeyDown;
        }

        private void NeuesSparzielPage_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                HinzufuegenButton_Click(this, new RoutedEventArgs());
            }
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb != null && (tb.Text == "Bezeichnung eingeben" || tb.Text == "Betrag eingeben"))
            {
                tb.Text = "";
                tb.Foreground = Brushes.White;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb != null && string.IsNullOrWhiteSpace(tb.Text))
            {
                if (tb.Name == "NameTextBox")
                {
                    tb.Text = "Bezeichnung eingeben";
                }
                else if (tb.Name == "BetragTextBox")
                {
                    tb.Text = "Betrag eingeben";
                }
                tb.Foreground = Brushes.Gray;
            }
        }

        private void HinzufuegenButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 1. Werte auslesen
                string name = NameTextBox.Text;
                string betragText = BetragTextBox.Text;

                // 2. Validierung
                if (name == "Bezeichnung eingeben" || string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Bitte eine gültige Bezeichnung eingeben.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (betragText == "Betrag eingeben" || string.IsNullOrWhiteSpace(betragText))
                {
                    MessageBox.Show("Bitte einen gültigen Betrag eingeben.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 3. Umwandeln von Text in Zahl
                if (!decimal.TryParse(betragText, out decimal betrag))
                {
                    MessageBox.Show("Bitte einen gültigen Betrag eingeben.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (betrag <= 0)
                {
                    MessageBox.Show("Der Betrag muss größer als 0 sein.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 4. Sparziel in der Datenbank erstellen
                long neueId = _repository.AddSparziel(UserSession.UserId, name, betrag);

                if (neueId > 0)
                {
                    MessageBox.Show("Sparziel erfolgreich erstellt!", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);

                    // 5. Zurück zur SparPlaner-Seite
                    if (NavigationService != null && NavigationService.CanGoBack)
                    {
                        NavigationService.GoBack();
                    }
                }
                else
                {
                    MessageBox.Show("Fehler beim Erstellen des Sparziels.", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Erstellen des Sparziels:\n{ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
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
