using MaterialDesignThemes.Wpf;
using MyFinance.Models;
using MyFinance.Repositories;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace MyFinance
{
    /// <summary>
    /// Interaktionslogik für LoginScreen.xaml
    /// </summary>
    public partial class LoginScreen : Window
    {
        private UserRepository repo = new UserRepository();

        public LoginScreen()
        {
            InitializeComponent();
            aSnackbar.MessageQueue = new SnackbarMessageQueue();
        }

        private void ShowLoading(bool show)
        {
            LoadingOverlay.Visibility = show ? Visibility.Visible : Visibility.Collapsed;

            if (Login.Visibility == Visibility.Visible)
            {
                UsernameTextBox.IsEnabled = !show;
                PasswordBox.IsEnabled = !show;
            }
            else if (Register.Visibility == Visibility.Visible)
            {
                UsernameTextBoxRegister.IsEnabled = !show;
                PasswordBoxRegister.IsEnabled = !show;
                ConfirmPasswordBox.IsEnabled = !show;
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string user = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(password))
            {
                aSnackbar.MessageQueue.Enqueue("Bitte Benutzername und Passwort eingeben.");
            }

            ShowLoading(true);

            try
            {
                bool isValid = await Task.Run(() => repo.ValidateLogin(user, password));

                if (isValid)
                {
                    User validUser = await Task.Run(() => repo.GetUserByName(user));

                    if(validUser != null)
                    {
                        await Task.Run(() => repo.Log_LoginDateTimeByUserId(validUser.UserID,
                        DatabaseHelper.GetConnection()));
                        
                        UserSession.Login(validUser);

                        MainWindow mainWindow = new MainWindow(this);
                        this.Visibility = Visibility.Collapsed;
                        mainWindow.Show();
                    }
                    else
                    {
                        throw new InvalidOperationException("Fehler beim Laden des Benutzers.");
                    }

                    
                }
                else
                {
                    throw new InvalidOperationException("Passwort oder Nutzername Falsch.");
                }
            }
            catch (Exception ex)
            {
                aSnackbar.MessageQueue.Enqueue($"Fehler bei der Anmeldung:{ex.Message}",false);
            }
            finally
            {
                ShowLoading(false);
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

        private async void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBoxRegister.Text;
            string password = PasswordBoxRegister.Password;
            string confimpassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                aSnackbar.MessageQueue.Enqueue("Bitte alle Felder ausfüllen.");

            if (password != confimpassword)
                aSnackbar.MessageQueue.Enqueue("Passwörter stimmen nicht überein!");

            ShowLoading(true);

            try
            {
                bool isSuccess = await Task.Run(() => repo.CreateUser(username, password));

                if (isSuccess)
                {
                    aSnackbar.MessageQueue.Enqueue("Benutzerkonto erfolgreich angelegt.");

                    // Zurück zum Login
                    BackToLogin_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                aSnackbar.MessageQueue.Enqueue($"Fehler bei der Registrierung:\n{ex.Message}");
            }
            finally
            {
                // Loading Animation ausblenden
                ShowLoading(false);
            }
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