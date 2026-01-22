using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;
using MyFinance.Models;
using MyFinance.Repositories;
using MyFinance.Services;

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für FinancesPage.xaml
    /// </summary>
    public partial class FinancesPage : Page
    {
        private readonly TransactionService _transactionService;
        public FinancesPage()
        {
            InitializeComponent();

            _transactionService = TransactionService.Instance;

            this.DataContext = _transactionService;

            SnackbarFinance.MessageQueue = new SnackbarMessageQueue();

            LoadTransactions();
        }
        private void LoadTransactions()
        {
            try
            {
                _transactionService.LoadTransactions(UserSession.UserId);
            }
            catch (Exception ex)
            {
                SnackbarFinance.MessageQueue.Enqueue("Fehler beim Laden der Transaktionen: " + ex.Message);
            }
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
            SnackbarFinance.MessageQueue.Enqueue("Diese Funktion kommt in einem zukünftigen Update (:");
        }

        private void TransaktionenKalender_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
           Calendar calendar = sender as Calendar;
            if (calendar.SelectedDate != null)
            {
                try
                {
                    _transactionService.FilterByDate(UserSession.UserId,calendar.SelectedDate.Value);
                }
                catch (Exception ex)
                {
                    SnackbarFinance.MessageQueue.Enqueue($"Fehler beim Filtern: {ex.Message}");
                }
            }
        }

        private void SuchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = (sender as TextBox)?.Text ?? string.Empty;

            try
            {
                _transactionService.SearchByName(UserSession.UserId, searchText);
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    SnackbarFinance.MessageQueue.Enqueue($"Keine Ergebnisse gefunden");
                }
            }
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

        private void ShowAllTransactions_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _transactionService.ResetFilters(UserSession.UserId);

                if (TransaktionenKalender != null)
                {
                    TransaktionenKalender.SelectedDates.Clear();
                }

                if (SuchTextBox != null)
                {
                    SuchTextBox.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                SnackbarFinance.MessageQueue.Enqueue($"Fehler: {ex.Message}");
            }
        }

        private void NeueBuchung_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new NeueBuchung());
        }
    }
}
