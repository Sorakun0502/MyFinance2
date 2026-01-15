using MyFinance.Models;
using MyFinance.Repositories;
using MyFinance.Pages;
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
            _loginScreen = loginScreen;
			ContentFrame.Navigate(new MainWindowPage());
        }
        private void Avatar_MouseDown(object sender, MouseButtonEventArgs e)
		{
			throw new NotImplementedException();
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
    }
}
