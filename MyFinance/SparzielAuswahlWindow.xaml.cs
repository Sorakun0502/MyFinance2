using MyFinance.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace MyFinance
{
    /// <summary>
    /// Interaktionslogik für SparzielAuswahlWindow.xaml
    /// </summary>
    public partial class SparzielAuswahlWindow : Window
    {
        public Sparziel AusgewähltesSparziel { get; private set; }

        public SparzielAuswahlWindow(ObservableCollection<Sparziel> sparziele)
        {
            InitializeComponent();
            SparzieleListBox.ItemsSource = sparziele;

            if (sparziele.Count > 0)
            {
                SparzieleListBox.SelectedIndex = 0;
            }
        }

        private void AuswählenButton_Click(object sender, RoutedEventArgs e)
        {
            if (SparzieleListBox.SelectedItem != null)
            {
                AusgewähltesSparziel = (Sparziel)SparzieleListBox.SelectedItem;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Bitte wählen Sie ein Sparziel aus.", "Hinweis", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AbbrechenButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void SparzieleListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SparzieleListBox.SelectedItem != null)
            {
                AusgewähltesSparziel = (Sparziel)SparzieleListBox.SelectedItem;
                DialogResult = true;
                Close();
            }
        }
    }
}