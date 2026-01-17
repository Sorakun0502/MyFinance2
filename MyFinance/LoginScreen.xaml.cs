using MyFinance.Models;
using System;
using System.Windows;
using System.Windows.Controls;
using MyFinance.Repositories;

namespace MyFinance
{
	/// <summary>
	/// Interaktionslogik für LoginScreen.xaml
	/// </summary>
	public partial class LoginScreen : Window
	{
		UserRepsository repo = new UserRepsository();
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
			try
			{
				if (repo.ValidateLogin(user, password))
				{
					User validUser = repo.GetUserByName(user);
					repo.Log_LoginDateTimeByUserId(validUser.UserID, DatabaseHelper.GetConnection());
					UserSession.Login(validUser);

					MainWindow mainWindow = new MainWindow(this);
					this.Visibility = Visibility.Collapsed;
					mainWindow.Show();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Fehler bei der Anmeldung: " + ex.Message, "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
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
			UserRepsository userRepsository = new UserRepsository();
            bool isSucess = false;
			
			string username = UsernameTextBoxRegister.Text;	
			string password = PasswordBoxRegister.Password;
			string confimpassword = ConfirmPasswordBox.Password;
			
			if (password == confimpassword)
				isSucess = userRepsository.CreateUser(username, password);
            else
				MessageBox.Show("Passwörter stimmen nicht überein!", "Warnung", MessageBoxButton.OK, MessageBoxImage.Warning);
			if(isSucess)
				MessageBox.Show("Benutzerkonto erfolgreich angelegt.","Erfolg",MessageBoxButton.OK, MessageBoxImage.Information);
		}

        private void PasswordBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
			if (e.Key == System.Windows.Input.Key.Enter)
			{
				LoginButton_Click(this, new RoutedEventArgs());
            }
        }
    }
}
