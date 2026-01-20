using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MyFinance.Repositories;

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für FinancesPage.xaml
    /// </summary>
    public partial class FinancesPage : Page
    {
        public FinancesPage()
        {
            InitializeComponent();
        }

        private void ZurueckButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }

        }

        private void FixkostenButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void VorherigerMonatButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void NaechsterMonatButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void TransaktionenKalender_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void SuchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TransaktionenGrid_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {

        }

        private void TransaktionDetails_Click(object sender, RoutedEventArgs e)
        {

        }

        private void TransaktionBearbeiten_Click(object sender, RoutedEventArgs e)
        {

        }

        private void TransaktionLoeschen_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
