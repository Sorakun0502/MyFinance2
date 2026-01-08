using System;
using System.Windows;
using System.Windows.Controls;

namespace MyFinance
{
	/// <summary>
	/// Interaktionslogik für LoginScreen.xaml
	/// </summary>
	public partial class LoginScreen : Window
	{
		public LoginScreen()
		{
			InitializeComponent();
		}

		private void Window_Closed(object sender, EventArgs e)
		{

		}

		private void LoginButton_Click(object sender, RoutedEventArgs e)
		{
			string user = UsernameTextBox.Text;
			string password = PasswordBox.Password;

			bool isValidLogin = DatabaseHelper.ValidateLogin(user, password);

			if (isValidLogin)
			{
				MainWindow mainWindow = new MainWindow(this);
				mainWindow.Show();
				this.Visibility = Visibility.Collapsed;
			}
		}

		private void RegisterNewUser_Click(object sender, RoutedEventArgs e)
		{
			Login.Visibility = Visibility.Collapsed;
			Register.Visibility = Visibility.Visible;
		}

		private void BackToLogin_Click(object sender, RoutedEventArgs e)
		{
			Register.Visibility = Visibility.Collapsed;
			Login.Visibility = Visibility.Visible;
		}

		private void RegisterButton_Click(object sender, RoutedEventArgs e)
		{
			bool isSucess = false;
			string username = UsernameTextBoxRegister.Text;	
			string password = PasswordBoxRegister.Password;
			string confimpassword = ConfirmPasswordBox.Password;
			if (password == confimpassword)
				isSucess = DatabaseHelper.CreateUser(username, password);
			else
				MessageBox.Show("Passwörter stimmen nicht überein!", "Warnung", MessageBoxButton.OK, MessageBoxImage.Warning);
			if(isSucess)
				MessageBox.Show("Benutzerkonto erfolgreich angelegt.","Erfolg",MessageBoxButton.OK, MessageBoxImage.Information);
		}
	}
}
