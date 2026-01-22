using Microsoft.Win32;
using MyFinance.Models;
using MyFinance.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace MyFinance.Pages
{
    public partial class ProfilePage : Page
    {
        private readonly UserRepository _userRepo;
        private readonly ProfilePicturesRepository _profilePicturesRepo;

        public ObservableCollection<LoginHistoryItem> LoginHistory { get; set; }

        public ProfilePage()
        {
            InitializeComponent();

            _userRepo = new UserRepository();
            _profilePicturesRepo = new ProfilePicturesRepository();

            this.DataContext = this;

            LoginHistory = new ObservableCollection<LoginHistoryItem>();

            LoadLoginHistory();
            LoadProfileData();
        }

        private async void LoadProfileData()
        {
            try
            {
                string profilePictureUrl = await _profilePicturesRepo.GetProfilePictureUrl(UserSession.UserId);

                if (!string.IsNullOrEmpty(profilePictureUrl))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(profilePictureUrl);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    ProfileImage.Source = bitmap;
                }

                RegistrationDateText.Text = UserSession.RegisteredSince.ToString("d");
                RegistrationTimeText.Text = UserSession.RegisteredSince.ToString("t");
                LastLoginText.Text = UserSession.LoginTime.ToString("g");
                UsernameTextbox.Text = UserSession.UserName;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Laden des Profils:\n{ex.Message}",
                    "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ChangeProfileImage_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Title = "Profilbild auswählen",
                    Filter = "Bilddateien|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Alle Dateien|*.*",
                    FilterIndex = 1
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    ChangeProfileImageButton.IsEnabled = false;
                    ChangeProfileImageButton.Content = "Wird hochgeladen...";

                    string profilePictureUrl = await _profilePicturesRepo.UploadProfilePicture(
                        UserSession.UserId,
                        openFileDialog.FileName
                    );

                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(profilePictureUrl);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    ProfileImage.Source = bitmap;

                    MessageBox.Show("Profilbild erfolgreich aktualisiert!",
                        "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Ändern des Profilbilds:\n{ex.Message}",
                    "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                ChangeProfileImageButton.IsEnabled = true;
                ChangeProfileImageButton.Content = "Bild ändern";
            }
        }

        private void LoadLoginHistory()
        {
            try
            {
                List<DateTime> loginDates = _userRepo.GetAllLoginsByUserId(
                    UserSession.UserId,
                    DatabaseHelper.GetConnection()
                );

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

        private void RefreshLoginHistory_Click(object sender, RoutedEventArgs e)
        {
            LoadLoginHistory();
            MessageBox.Show("Anmeldeverlauf wurde aktualisiert.", "Info",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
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

            try
            {
                _userRepo.ChangePassword(
                    UserSession.UserId,
                    CurrentPasswordBox.Password,
                    NewPasswordBox.Password
                );

                MessageBox.Show("Passwort erfolgreich geändert.", "Erfolg",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                CurrentPasswordBox.Clear();
                NewPasswordBox.Clear();
                ConfirmPasswordBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fehler beim Ändern des Passworts:\n{ex.Message}",
                    "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteAccount_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void ProfileImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            
        }

        private void SavePersonalData_Click(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
