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

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für FinancesPage.xaml
    /// </summary>
    public partial class FinancesPage : Page
    {
        public ObservableCollection<Transaction> transactions;
        public FinancesPage()
        {
            InitializeComponent();
            this.DataContext = this;
            TransactionRespitory transactionRespitory = new TransactionRespitory();
            transactions = new ObservableCollection<Transaction>(transactionRespitory.GetTransactionByUser(UserSession.UserId));

            SnackbarFinance.MessageQueue = new SnackbarMessageQueue();

            BilanzText.Text = transactionRespitory.GetBalance(UserSession.UserId).ToString("C2");
            AusgabenText.Text = transactionRespitory.GetExpanses(UserSession.UserId).ToString("C2");
            EinnahmenText.Text = transactionRespitory.GetIncome(UserSession.UserId).ToString("C2");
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

        private void TransaktionenKalender_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            DateTime date = TransaktionenKalender.SelectedDate ?? DateTime.Now;
            SnackbarFinance.MessageQueue.Enqueue(date.ToString("yyyy.MM.dd"));
            List<Transaction> filteredTransactions;

            try
            {
                TransactionRespitory transactionRespitory = new TransactionRespitory();

                filteredTransactions = transactionRespitory.GetTransactionsByDate(UserSession.UserId, date);

                EinnahmenText.Text = transactionRespitory.GetIncome(UserSession.UserId, date).ToString("C2");
                AusgabenText.Text = transactionRespitory.GetExpanses(UserSession.UserId, date).ToString("C2");
                BilanzText.Text = transactionRespitory.GetBalance(UserSession.UserId,date).ToString("C2");
            }
            catch (Exception ex)
            {
                SnackbarFinance.MessageQueue.Enqueue("Fehler beim Abrufen der Transaktionen: " + ex.Message);
                return;
            }

            TransaktionenGrid.ItemsSource = filteredTransactions;
        }

        private void SuchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = sender as TextBox != null ? (sender as TextBox).Text.ToLower() : string.Empty;

            if (searchText != string.Empty)
            {
                try
                {
                    TransactionRespitory transactionRespitory = new TransactionRespitory();
                    List<Transaction> filteredTransactions = transactionRespitory.SearchTransactionsByName(UserSession.UserId, searchText);

                    TransaktionenGrid.ItemsSource = filteredTransactions;
                }
                catch (Exception ex)
                {
                    SnackbarFinance.MessageQueue.Enqueue("Fehler beim Suchen der Transaktionen: " + ex.Message);
                    return;
                }
            }
            else
            {
                TransaktionenGrid.ItemsSource = transactions;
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
            TransaktionenGrid.ItemsSource = transactions;

            BilanzText.Text = new TransactionRespitory().GetBalance(UserSession.UserId).ToString("C2");
            AusgabenText.Text = new TransactionRespitory().GetExpanses(UserSession.UserId).ToString("C2");
            EinnahmenText.Text = new TransactionRespitory().GetIncome(UserSession.UserId).ToString("C2");
        }
    }
}
