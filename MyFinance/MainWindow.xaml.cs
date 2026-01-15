using MyFinance.Models;
using MyFinance.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;
using System.Windows;
using System.Windows.Input;

namespace MyFinance
{
	/// <summary>
	/// Interaktionslogik für MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		TransactionRespitory _transactionRespitory {  get; set; }
        public ObservableCollection<Transaction> AllTransactions { get; set; }
		public ObservableCollection<Transaction> RecentTransactions { get; set; }
		LoginScreen _loginScreen;
		SparPlaner _sparPlaner;
		public MainWindow(LoginScreen loginScreen)
		{
			InitializeComponent();
            // Check if user is logged in
            if (UserSession.UserId == -1)
			{
				MessageBox.Show("Sie müssen eingeloggt sein um auf das Fenster zuzugreifen.", "Error", MessageBoxButton.OK, MessageBoxImage.Hand);
				this.Close();
				return;
			}

            _loginScreen = loginScreen;
            // Initialize collections
            AllTransactions = new ObservableCollection<Transaction>();
			RecentTransactions = new ObservableCollection<Transaction>();
            // Initialize repository
            _transactionRespitory = new TransactionRespitory();

            LoadTransactions();
			BalanceTextBlock.Text = LoadBalance();

            this.DataContext = this;

			
        }
		MainWindow(SparPlaner sparPlaner)
		{
			_sparPlaner = sparPlaner;
        }
        /// <summary>
        /// Loads all transactions of the currently logged-in user from the repository.
        /// Populates <see cref="AllTransactions"/> and <see cref="RecentTransactions"/>,
        /// limiting the latter to a maximum of five entries.
        /// Errors during loading are caught and shown to the user.
        /// </summary>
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
			catch(Exception ex)
			{
				MessageBox.Show($"Es ist ein Fehler beim Holen des Kontostands aufgetreten\n{ex.Message}");
				return "Fehler";
            }
		}
        private void Avatar_MouseDown(object sender, MouseButtonEventArgs e)
		{
			throw new NotImplementedException();
		}

		private void Window_Closed(object sender, EventArgs e)
		{
			_loginScreen.Close();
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
			catch(Exception ex)
			{
				MessageBox.Show($"Es ist ein Fehler beim Erstellen der Buchung aufgetreten\n{ex.Message}");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SparplanerButton_Click(object sender, RoutedEventArgs e)
        {
			ContentFrame.Visibility = Visibility.Visible;
            ContentFrame.Navigate(new SparPlaner());
        }

        private void MyFinanceSign_LeftMouseButtonDown(object sender, MouseButtonEventArgs e)
        {

        }
    }
}
