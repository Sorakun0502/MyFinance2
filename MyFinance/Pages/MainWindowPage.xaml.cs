using MaterialDesignThemes.Wpf;
using MyFinance.Models;
using MyFinance.Repositories;
using MyFinance.Services;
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
        private readonly TransactionService transactionService;
        public ObservableCollection<Transaction> RecentTransactions { get; set; }
        public ObservableCollection<Sparziel> TopFiveSparziel { get; set; }

        
        public MainWindowPage()
        {
            InitializeComponent();
            
            SnackbarMainWindowPage.MessageQueue = new SnackbarMessageQueue();

            transactionService = TransactionService.Instance;

            RecentTransactions = new ObservableCollection<Transaction>();
            TopFiveSparziel = new ObservableCollection<Sparziel>();
            TestCurrency();
            LoadData();
            LoadTopFiveSparziel();

            this.DataContext = this;
        }
        private void TestCurrency()
        {
            decimal testBetrag = 1234.56m;

            // Was zeigt C2 bei dir?
            MessageBox.Show(
                $"Deine Währung: {testBetrag:C2}\n" +
                $"Kultur: {System.Globalization.CultureInfo.CurrentCulture.Name}\n" +
                $"Symbol: {System.Globalization.CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol}",
                "Currency Test"
            );
        }
        private void LoadData()
        {
            try
            {
                transactionService.LoadTransactions(UserSession.UserId);
                
                LoadTransactions();

                LoadTopFiveSparziel();

                BalanceTextBlock.Text = transactionService.Balance.ToString("C");
            }
            catch (Exception ex)
            {
                SnackbarMainWindowPage.MessageQueue.Enqueue($"Es ist ein Fehler beim Laden der Daten aufgetreten\n{ex.Message}");
            }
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
                ObservableCollection<Transaction> transactions = transactionService.GetRecentTransactions(5);

                RecentTransactions.Clear();

                foreach(Transaction transaction in transactions)
                {
                    RecentTransactions.Add(transaction);
                }
            }
            catch (Exception ex)
            {
                SnackbarMainWindowPage.MessageQueue.Enqueue($"Es ist ein Fehler beim Holen der Buchungen aufgetreten\n{ex.Message}");
            }
        }
        private void NewBookingSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string recieverSender = RecieverSenderTextbox.Text;
                string note = NotesTextbox.Text;
                bool isIncome = (bool)IsIncomeRadioBtn.IsChecked;

                if (string.IsNullOrWhiteSpace(recieverSender))
                {
                    SnackbarMainWindowPage.MessageQueue.Enqueue("Bitte Empfänger/Absender angeben");
                    return;
                }

                if (!decimal.TryParse(AmountTextbox.Text,
                    System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.CurrentCulture,
                    out decimal amount) || amount <= 0)
                {
                    SnackbarMainWindowPage.MessageQueue.Enqueue("Bitte einen gültigen Betrag eingeben");
                    return;
                }

                bool success = transactionService.AddTransaction(UserSession.UserId, recieverSender, amount, note, isIncome);

                if (success)
                {
                    RecieverSenderTextbox.Clear();
                    AmountTextbox.Clear();
                    NotesTextbox.Clear();

                    LoadTransactions();
                    BalanceTextBlock.Text = transactionService.Balance.ToString("C");

                    SnackbarMainWindowPage.MessageQueue.Enqueue("Buchung erfolgreich erstellt");
                }
                else 
                    SnackbarMainWindowPage.MessageQueue.Enqueue("Fehler beim Erstellen der Buchung");
            }
            catch (Exception ex)
            {
                SnackbarMainWindowPage.MessageQueue.Enqueue($"Es ist ein Fehler beim Erstellen der Buchung aufgetreten\n{ex.Message}");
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
                SnackbarMainWindowPage.MessageQueue.Enqueue($"Fehler beim Öffnen der Details:\n{ex.Message}");
            }
        }
    }
}
