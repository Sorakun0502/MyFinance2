using MyFinance.Models;
using System;
using System.Windows;
using System.Windows.Input;
using MyFinance.Repositories;

using System.Collections.ObjectModel;

namespace MyFinance
{
	/// <summary>
	/// Interaktionslogik für MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public ObservableCollection<TransactionListItem> RecentTransactions { get; set; }
		LoginScreen _loginScreen;
		public MainWindow(LoginScreen loginScreen)
		{
			InitializeComponent();

            _loginScreen = loginScreen;

            RecentTransactions = new ObservableCollection<TransactionListItem>();
        }

		public void LoadRecentTransactions()
		{
			TransactionRespitory transactionRespitory = new TransactionRespitory();
			var transactions = transactionRespitory.GetTransactionByUser(UserSession.UserId);
			RecentTransactions.Clear();
			foreach (var transaction in transactions)
			{
				RecentTransactions.Add(transaction);
			}
			RecentTransactionsList.ItemsSource = RecentTransactions;
        }	

        private void Avatar_MouseDown(object sender, MouseButtonEventArgs e)
		{
			throw new NotImplementedException();
		}

		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			
		}

		private void Window_Closed(object sender, EventArgs e)
		{
			_loginScreen.Close();
		}

		private void NewBookingSave_Click(object sender, RoutedEventArgs e)
		{
			string recieverSender = RecieverSenderTextbox.Text;
			double amount = Convert.ToDouble(AmountTextbox.Text);
			string note = NotesTextbox.Text;
			bool isIncome = (bool)IsIncomeRadioBtn.IsChecked;
			
            TransactionRespitory transactionRespitory = new TransactionRespitory();
			transactionRespitory.AddTransaction(UserSession.UserId,recieverSender, (decimal)amount, note, isIncome);
        }
	}
}
