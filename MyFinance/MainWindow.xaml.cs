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
			_loginScreen = loginScreen;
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
	}
}
