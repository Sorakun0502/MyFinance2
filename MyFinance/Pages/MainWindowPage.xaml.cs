using MyFinance.Models;
using MyFinance.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für MainWindowPage.xaml
    /// </summary>
    public partial class MainWindowPage : Page
    {
        TransactionRespitory _transactionRespitory { get; set; }
        public ObservableCollection<Transaction> RecentTransactions { get; set; }
        public ObservableCollection<Sparziel> TopFiveSparziel { get; set; }
        public MainWindowPage()
        {
            InitializeComponent();
           
            RecentTransactions = new ObservableCollection<Transaction>();
            TopFiveSparziel = new ObservableCollection<Sparziel>();

            _transactionRespitory = new TransactionRespitory();

            LoadTransactions();
            LoadTopFiveSparziel();
            BalanceTextBlock.Text = LoadBalance();

            this.DataContext = this;
        }
        private void LoadTopFiveSparziel()
        {
            try
            {
                SparzielRepository sparzielRepository = new SparzielRepository();
                List<Sparziel> sparziele = sparzielRepository.GetSparzielByUser(UserSession.UserId);
                TopFiveSparziel.Clear();
                int resetCount = Math.Min(5, sparziele.Count);
                for (int i = 0; i < resetCount; i++)
                {
                    TopFiveSparziel.Add(sparziele[i]);
                }
                Debug.WriteLine($"LoadTopFiveSparziel(): {sparziele.Count} Sparziele wurden geladen");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Es ist ein Fehler beim Holen der Sparziele aufgetreten\n{ex.Message}");
            }
        }
        private void LoadTransactions()
        {
            try
            {
                List<Transaction> transactions = _transactionRespitory.GetTransactionByUser(UserSession.UserId);

                RecentTransactions.Clear();

                int resetCount = Math.Min(5, transactions.Count);
                for (int i = 0; i < resetCount; i++)
                {
                    RecentTransactions.Add(transactions[i]);
                }
                Debug.WriteLine($"LoadTransactions(): {transactions.Count} Transaktionen wurden geladen");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Es ist ein Fehler beim Holen der Buchungen aufgetreten\n{ex.Message}");
            }
        }
        string LoadBalance()
        {
            try
            {
                string balance = _transactionRespitory.GetBalance(UserSession.UserId).ToString("C");
                return balance;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Es ist ein Fehler beim Holen des Kontostands aufgetreten\n{ex.Message}");
                return "Fehler";
            }
        }
        private void NewBookingSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string recieverSender = RecieverSenderTextbox.Text;
                double amount = Convert.ToDouble(AmountTextbox.Text);
                string note = NotesTextbox.Text;
                bool isIncome = (bool)IsIncomeRadioBtn.IsChecked;

                _transactionRespitory.AddTransaction(UserSession.UserId, recieverSender, (decimal)amount, note, isIncome);

                RecieverSenderTextbox.Text = "";
                AmountTextbox.Text = "";
                NotesTextbox.Text = "";

                MessageBox.Show("Die Buchung wurde erfolgreich erstellt.", "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Es ist ein Fehler beim Erstellen der Buchung aufgetreten\n{ex.Message}");
            }
        }

        private void TopSparziel_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                if (sender is Border border && border.DataContext is Sparziel ausgewaehltessparziel)
                {
                    NavigationService?.Navigate(new SparzielDetailsPage(ausgewaehltessparziel));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Öffnen der Details:\n{ex.Message}", "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
