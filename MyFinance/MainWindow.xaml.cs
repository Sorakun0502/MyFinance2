using MyFinance.Models;
using MyFinance.Pages;
using System;
using System.Windows;
using System.Windows.Input;

namespace MyFinance
{
	/// <summary>
	/// Interaktionslogik für MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		LoginScreen _loginScreen;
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
			Application.Current.MainWindow = this;
            _loginScreen = loginScreen;
			ContentFrame.Navigate(new MainWindowPage());
        }
		private void Avatar_MouseDown(object sender, MouseButtonEventArgs e)
		{

			if (ContentFrame.Content is ProfilePage)
			{
				if (ContentFrame.CanGoBack)
					ContentFrame.GoBack();
			}
			else
			{
                ContentFrame.Navigate(new ProfilePage());
            }
		}

		private void Window_Closed(object sender, EventArgs e)
		{
			_loginScreen.Close();
		}

        private void SparplanerButton_Click(object sender, RoutedEventArgs e)
        {
			ContentFrame.Visibility = Visibility.Visible;
            ContentFrame.Navigate(new SparPlaner());
        }

        private void MyFinanceSign_LeftMouseButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void FinancePageButton_Click(object sender, RoutedEventArgs e)
        {
			ContentFrame.Visibility = Visibility.Visible;
			ContentFrame.Navigate(new FinancesPage());
        }

        private void TestPage_Click(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
