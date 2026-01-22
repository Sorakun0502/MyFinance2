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
        public ObservableCollection<Transaction> transactions { get; set; }
        public FinancesPage()
        {
            InitializeComponent();
            this.DataContext = this;
            TransactionRespitory transactionRespitory = new TransactionRespitory();
            transactions = new ObservableCollection<Transaction>(transactionRespitory.GetTransactionByUser(UserSession.UserId));
            transactions.CollectionChanged += Transactions_CollectionChanged;

            SnackbarFinance.MessageQueue = new SnackbarMessageQueue();
            
            Transactions_CollectionChanged(transactions,new System.Collections.Specialized.NotifyCollectionChangedEventArgs(System.Collections.Specialized.NotifyCollectionChangedAction.Reset));
        }

        private void Transactions_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            BilanzText.Text = Balance().ToString("C2");
            AusgabenText.Text = Expanse().ToString("C2");
            EinnahmenText.Text = Income().ToString("C2");
        }

        private decimal Balance()
        {
            decimal balance = 0;
            foreach (Transaction transaction in transactions)
            {
                balance += transaction.Amount;
            }
            return balance;
        }
        private decimal Expanse()
        {
            decimal expanse = 0;
            foreach (Transaction transaction in transactions)
            {
                if(transaction.Amount < 0)
                {
                    expanse += transaction.Amount;
                }
            }
            return expanse;
        }
        private decimal Income()
        {
            decimal income = 0;
            foreach (Transaction transaction in transactions)
            {
                if (transaction.Amount > 0)
                {
                    income += transaction.Amount;
                }
            }
            return income;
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
            DateTime date = sender as Calendar != null && (sender as Calendar).SelectedDate.HasValue ? (sender as Calendar).SelectedDate.Value : DateTime.MinValue;
            try
            {
                TransactionRespitory transactionRespitory = new TransactionRespitory();
                List<Transaction> filteredTransactions;
                filteredTransactions = transactionRespitory.GetTransactionsByDate(UserSession.UserId, date);
                
                transactions.Clear();
                
                foreach (var transaction in filteredTransactions)
                {
                    transactions.Add(transaction);
                }
            }
            catch (Exception ex)
            {
                SnackbarFinance.MessageQueue.Enqueue("Fehler beim Abrufen der Transaktionen: " + ex.Message);
                return;
            }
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

                    if (filteredTransactions.Count > 0)
                    {
                        transactions.Clear();
                        foreach (var transaction in filteredTransactions)
                        {
                            transactions.Add(transaction);
                        }
                    }
                }
                catch
                {
                    return;
                }
            }
            else
            {
                TransactionRespitory transactionRespitory = new TransactionRespitory();
                List<Transaction> allTransactions = transactionRespitory.GetTransactionByUser(UserSession.UserId);

                transactions.Clear();

                foreach (var transaction in allTransactions)
                {
                    transactions.Add(transaction);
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
            TransactionRespitory transactionRespitory = new TransactionRespitory();
            List<Transaction> allTransactions = transactionRespitory.GetTransactionByUser(UserSession.UserId);

            transactions.Clear();

            foreach (var transaction in allTransactions)
            {
                transactions.Add(transaction);
            }
        }

        private void NeueBuchung_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new NeueBuchung());
        }
    }
}
