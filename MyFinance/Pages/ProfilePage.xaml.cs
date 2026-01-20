using MyFinance.Models;
using MyFinance.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MyFinance.Pages
{
    /// <summary>
    /// Interaktionslogik für ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        UserRepsository repo = new UserRepsository();

        // ObservableCollection für automatische UI-Updates
        public ObservableCollection<LoginHistoryItem> LoginHistory { get; set; }

        public ProfilePage()
        {
            InitializeComponent();

            // DataContext setzen
            this.DataContext = this;

            // Collection initialisieren
            LoginHistory = new ObservableCollection<LoginHistoryItem>();

            // Daten laden
            LoadLoginHistory();
            RegistrationDateText.Text = UserSession.RegisteredSince.ToString("d");
            RegistrationTimeText.Text = UserSession.RegisteredSince.ToString("t");
            LastLoginText.Text = UserSession.LoginTime.ToString("g");
            UsernameTextbox.Text = UserSession.UserName;
        }

        private void LoadLoginHistory()
        {
            try
            {
                List<DateTime> loginDates = repo.GetAllLoginsByUserId(UserSession.UserId, DatabaseHelper.GetConnection());

                LoginHistory.Clear();

                foreach (DateTime loginDate in loginDates)
                {
                    LoginHistory.Add(new LoginHistoryItem
                    {
                        DateTime = loginDate.ToString("g"),
                        Device = "Windows PC", 
                        Location = "Leipzig, Deutschland"
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Laden des Anmeldeverlaufs:\n{ex.Message}",
                    "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProfileImage_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void ChangeProfileImage_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SavePersonalData_Click(object sender, RoutedEventArgs e)
        {

        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            UserRepsository userRepsository = new UserRepsository();
            if (string.IsNullOrEmpty(CurrentPasswordBox.Password) ||
               string.IsNullOrEmpty(NewPasswordBox.Password) ||
               string.IsNullOrEmpty(ConfirmPasswordBox.Password))
            {
                MessageBox.Show("Bitte füllen Sie alle Passwortfelder aus.", "Fehler",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (NewPasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Die neuen Passwörter stimmen nicht überein.", "Fehler",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
            {
                try
                {
                    userRepsository.ChangePassword(UserSession.UserId, CurrentPasswordBox.Password, NewPasswordBox.Password);
                    MessageBox.Show("Passwort erfolgreich geändert.", "Erfolg",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    CurrentPasswordBox.Clear();
                    NewPasswordBox.Clear();
                    ConfirmPasswordBox.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fehler beim Ändern des Passworts:\n{ex.Message}", "Fehler",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RefreshLoginHistory_Click(object sender, RoutedEventArgs e)
        {
            LoadLoginHistory();
            MessageBox.Show("Anmeldeverlauf wurde aktualisiert.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DeleteAccount_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
