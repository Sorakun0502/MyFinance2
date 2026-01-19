using MyFinance.Models;
using MyFinance.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für MainWindowPage.xaml
    /// </summary>
    public partial class MainWindowPage : Page
    {
        TransactionRespitory _transactionRespitory { get; set; }
        public ObservableCollection<Transaction> AllTransactions { get; set; }
        public ObservableCollection<Transaction> RecentTransactions { get; set; }
        public MainWindowPage()
        {
            InitializeComponent();
            AllTransactions = new ObservableCollection<Transaction>();
            RecentTransactions = new ObservableCollection<Transaction>();
            // Initialize repository
            _transactionRespitory = new TransactionRespitory();

            LoadTransactions();
            BalanceTextBlock.Text = LoadBalance();

            this.DataContext = this;
        }
        private void LoadTransactions()
        {
            try
            {
                List<Transaction> transactions = _transactionRespitory.GetTransactionByUser(UserSession.UserId);

                AllTransactions.Clear();
                RecentTransactions.Clear();

                foreach (Transaction transaction in transactions)
                {
                    AllTransactions.Add(transaction);
                }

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
    }
}
