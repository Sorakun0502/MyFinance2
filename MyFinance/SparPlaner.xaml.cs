using MyFinance.Models;
using MyFinance.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

        private SparPlaner _sparPlaner;

        public SparPlaner()
        {
            InitializeComponent();

            

            // Collections initialisieren
            SparzieleListe = new ObservableCollection<Sparziel>();
            BuchungsListe = new ObservableCollection<BuchungSparziel>();

            // Besipieldaten

            SparzieleListe.Add(new Sparziel { SZ_ID = 1, Bezeichnung = "Urlaub", Betrag = 1500, Aktuell = 750 });
            SparzieleListe.Add(new Sparziel { SZ_ID = 2, Bezeichnung = "Neues Fahrrad", Betrag = 800, Aktuell = 100 });
            SparzieleListe.Add(new Sparziel { SZ_ID = 3, Bezeichnung = "Laptop", Betrag = 1200, Aktuell = 300 });

            // Beispiel Buchungen

            BuchungsListe.Add(new BuchungSparziel { Datum = DateTime.Today, Sparziel = "Urlaub", Betrag = 100, Typ = "Einzahlung" });
            BuchungsListe.Add(new BuchungSparziel { Datum = DateTime.Today.AddDays(-2), Sparziel = "Laptop", Betrag = 300, Typ = "Einzahlung" });

            // Collections an die UI binden
            SparzieleItems.ItemsSource = SparzieleListe;
            BuchungenGrid.ItemsSource = BuchungsListe;

            _sparPlaner = this;
        }

        private void NeuesSparzielButton_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ContentFrame.NavigationService.Navigate(new NeuesSparzielPage());
        }

        private void OverlayFrame_Navigated(object sender, NavigationEventArgs e)
        {
            // OverlayFrame unsichtbar machen. 
            
        }

        private void Zurueck_Click(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).ContentFrame.NavigationService.GoBack();
        }
    }
}