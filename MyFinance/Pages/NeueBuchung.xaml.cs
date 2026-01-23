using MaterialDesignThemes.Wpf;
using MyFinance.Models;
using MyFinance.Repositories;
using MyFinance.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für NeueBuchung.xaml
    /// </summary>
    public partial class NeueBuchung : Page
    {
        private readonly TransactionService transactionService = TransactionService.Instance;
        public NeueBuchung()
        {
            InitializeComponent();

            SnackbarNeueBuchung.MessageQueue = new SnackbarMessageQueue();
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
                    SnackbarNeueBuchung.MessageQueue.Enqueue("Bitte Empfänger/Absender angeben");
                    return;
                }

                if (!decimal.TryParse(AmountTextbox.Text,
                    System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.CurrentCulture,
                    out decimal amount) || amount <= 0)
                {
                    SnackbarNeueBuchung.MessageQueue.Enqueue("Bitte einen gültigen Betrag eingeben");
                    return;
                }

                bool success = transactionService.AddTransaction(UserSession.UserId, recieverSender, amount, note, isIncome);

                if (success)
                {
                    RecieverSenderTextbox.Clear();
                    AmountTextbox.Clear();
                    NotesTextbox.Clear();

                    SnackbarNeueBuchung.MessageQueue.Enqueue("Buchung erfolgreich erstellt");

                    if (NavigationService.CanGoBack)
                        NavigationService.GoBack();
                }
                else
                    SnackbarNeueBuchung.MessageQueue.Enqueue("Fehler beim Erstellen der Buchung");
            }
            catch (Exception ex)
            {
                SnackbarNeueBuchung.MessageQueue.Enqueue($"Es ist ein Fehler beim Erstellen der Buchung aufgetreten\n{ex.Message}");
            }
        }

        private void Abbrechen_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}
