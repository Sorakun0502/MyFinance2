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
using MyFinance.Models;

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für NeuesSparzielPage.xaml
    /// </summary>
    public partial class NeuesSparzielPage : Page
    {
        private readonly SparPlaner _sparPlaner;
        public NeuesSparzielPage()
        {
            InitializeComponent();
            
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
            if (tb != null && string.IsNullOrWhiteSpace(tb.Text) )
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
            // 1. Werte auslesen
            string name = NameTextBox.Text;
            string betragText = BetragTextBox.Text;

            // 2. Umwandeln von Text in Zahl
            if (!decimal.TryParse(betragText, out decimal Betrag))
            {
                MessageBox.Show("Bitte einen gültigen Betrag eingeben.");
                return;
            }

            // 3. Neues Sparziel erzeugen
            Sparziel neuesSparziel = new Sparziel
            {
                Bezeichnung = name,
                Betrag = Betrag,
                Aktuell = 0
            };

            // 4. In die ObservableCollection einfügen
            _sparPlaner.SparzieleListe.Add(neuesSparziel);

            // 5. Zurück zur SparPlaner-Seite
            if (NavigationService!= null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
        private void AbbrechenButton_Click( object sender, RoutedEventArgs e )
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }

}
