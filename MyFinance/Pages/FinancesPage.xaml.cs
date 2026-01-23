using MaterialDesignThemes.Wpf;
using MyFinance.Models;
using MyFinance.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für FinancesPage.xaml
    /// </summary>
    public partial class FinancesPage : Page
    {
        private readonly TransactionService _transactionService;
        private DispatcherTimer _searchTimer;
        private string _pendingSearchText = string.Empty;
        public FinancesPage()
        {
            InitializeComponent();

            _transactionService = TransactionService.Instance;

            this.DataContext = _transactionService;

            SnackbarFinance.MessageQueue = new SnackbarMessageQueue(TimeSpan.FromSeconds(3));

            _searchTimer = new DispatcherTimer();
            _searchTimer.Interval = TimeSpan.FromMilliseconds(500);
            _searchTimer.Tick += SearchTimer_Tick;

            LoadTransactions();
        }

        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();
            try
            {
                if (string.IsNullOrWhiteSpace(_pendingSearchText))
                {
                    _transactionService.ResetFilters(UserSession.UserId);
                    return;
                }

                _transactionService.SearchByName(UserSession.UserId, _pendingSearchText);
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(_pendingSearchText))
                {
                    SnackbarFinance.MessageQueue.Enqueue($"Keine Ergebnisse für '{_pendingSearchText}' gefunden");
                }
            }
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
           System.Windows.Controls.Calendar calendar = sender as System.Windows.Controls.Calendar;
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
            _pendingSearchText = (sender as TextBox)?.Text ?? string.Empty;

            _searchTimer.Stop();
            _searchTimer.Start();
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
