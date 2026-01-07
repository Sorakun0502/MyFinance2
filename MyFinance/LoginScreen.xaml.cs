using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace MyFinance
{
	/// <summary>
	/// Interaktionslogik für LoginScreen.xaml
	/// </summary>
	public partial class LoginScreen : Window
	{
		MainWindow window;
		bool MaindowVisible;
		public LoginScreen(MainWindow mainWindow)
		{
			InitializeComponent();
			window = mainWindow;
		}

		private void Window_Closed(object sender, EventArgs e)
		{
			if(!MaindowVisible)
				window.Close();
		}

		private void LoginButton_Click(object sender, RoutedEventArgs e)
		{
			MaindowVisible = true;
			window.Show();
			this.Close();
		}
	}
}
