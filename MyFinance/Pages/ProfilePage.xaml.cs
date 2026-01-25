using Microsoft.Win32;
using MyFinance.Models;
using MyFinance.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace MyFinance.Pages
{
    public partial class ProfilePage : Page
    {
        private readonly UserRepository _userRepo;
        private readonly ProfilePicturesRepository _profilePicturesRepo;
        private TaskCompletionSource<bool> _imageDownloadTcs;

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
                // Sicherstellen, dass die Seite unsichtbar startet
                this.Opacity = 0;

                string profilePictureUrl = await _profilePicturesRepo.GetProfilePictureUrl(UserSession.UserId);

                if (!string.IsNullOrEmpty(profilePictureUrl))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(profilePictureUrl, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                    bitmap.EndInit();

                    if (bitmap.IsDownloading)
                    {
                        _imageDownloadTcs = new TaskCompletionSource<bool>();

                        bitmap.DownloadCompleted += OnBitmapDownloadCompleted;
                        bitmap.DownloadFailed += OnBitmapDownloadFailed;

                        await _imageDownloadTcs.Task;

                        bitmap.DownloadCompleted -= OnBitmapDownloadCompleted;
                        bitmap.DownloadFailed -= OnBitmapDownloadFailed;
                    }

                    if (bitmap.CanFreeze)
                    {
                        bitmap.Freeze();
                    }

                    ProfileImage.Source = bitmap;
                }

                // Restliche Daten laden
                RegistrationDateText.Text = UserSession.RegisteredSince.ToString("d");
                RegistrationTimeText.Text = UserSession.RegisteredSince.ToString("t");
                LastLoginText.Text = UserSession.LoginTime.ToString("g");
                UsernameTextbox.Text = UserSession.UserName;

                // Alles geladen? Dann weich einblenden
                StartPageFadeIn();
            }
            catch (Exception ex)
            {
                this.Opacity = 1;
                MessageBox.Show("Fehler beim Laden des Profils:\n" + ex.Message,
                    "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnBitmapDownloadCompleted(object sender, EventArgs e)
        {
            if (_imageDownloadTcs != null)
            {
                _imageDownloadTcs.TrySetResult(true);
            }
        }

        private void OnBitmapDownloadFailed(object sender, ExceptionEventArgs e)
        {
            if (_imageDownloadTcs != null)
            {
                _imageDownloadTcs.TrySetResult(false);
            }
        }

        private void StartPageFadeIn()
        {
            DoubleAnimation fadeIn = new DoubleAnimation();
            fadeIn.From = 0;
            fadeIn.To = 1;
            fadeIn.Duration = TimeSpan.FromMilliseconds(250);
            this.BeginAnimation(Page.OpacityProperty, fadeIn);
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
                    LoginHistoryItem item = new LoginHistoryItem();
                    item.DateTime = loginDate.ToString("g");
                    item.Device = "Windows PC";
                    item.Location = "Leipzig, Deutschland";
                    LoginHistory.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Laden des Anmeldeverlaufs:\n" + ex.Message,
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
                MessageBox.Show("Fehler beim Ändern des Passworts:\n" + ex.Message,
                    "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProfileImageArea_MouseEnter(object sender, MouseEventArgs e)
        {
            DoubleAnimation fadeIn = new DoubleAnimation();
            fadeIn.From = 0;
            fadeIn.To = 1;
            fadeIn.Duration = TimeSpan.FromMilliseconds(200);

            DarkOverlay.BeginAnimation(UIElement.OpacityProperty, fadeIn);
            CameraIcon.BeginAnimation(UIElement.OpacityProperty, fadeIn);
        }

        private void ProfileImageArea_MouseLeave(object sender, MouseEventArgs e)
        {
            if (ProfileImageDropdown.Visibility != Visibility.Visible)
            {
                DoubleAnimation fadeOut = new DoubleAnimation();
                fadeOut.From = 1;
                fadeOut.To = 0;
                fadeOut.Duration = TimeSpan.FromMilliseconds(200);

                DarkOverlay.BeginAnimation(UIElement.OpacityProperty, fadeOut);
                CameraIcon.BeginAnimation(UIElement.OpacityProperty, fadeOut);
            }
        }

        private void ProfileImageArea_Click(object sender, MouseButtonEventArgs e)
        {
            if (ProfileImageDropdown.Visibility == Visibility.Visible)
            {
                ProfileImageDropdown.Visibility = Visibility.Collapsed;

                DoubleAnimation fadeOut = new DoubleAnimation();
                fadeOut.From = 1;
                fadeOut.To = 0;
                fadeOut.Duration = TimeSpan.FromMilliseconds(200);

                DarkOverlay.BeginAnimation(UIElement.OpacityProperty, fadeOut);
                CameraIcon.BeginAnimation(UIElement.OpacityProperty, fadeOut);
            }
            else
            {
                ProfileImageDropdown.Visibility = Visibility.Visible;
            }
        }

        private async void EditProfilePicture_Click(object sender, RoutedEventArgs e)
        {
            ProfileImageDropdown.Visibility = Visibility.Collapsed;

            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Title = "Profilbild auswählen";
                openFileDialog.Filter = "Bilddateien (*.jpg;*.jpeg;*.png;*.gif;*.bmp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                openFileDialog.FilterIndex = 1;

                if (openFileDialog.ShowDialog() == true)
                {
                    DarkOverlay.Opacity = 1;
                    CameraIcon.Opacity = 0;

                    TextBlock loadingText = new TextBlock();
                    loadingText.Text = "Wird hochgeladen...";
                    loadingText.Foreground = Brushes.White;
                    loadingText.FontSize = 12;
                    loadingText.HorizontalAlignment = HorizontalAlignment.Center;
                    loadingText.VerticalAlignment = VerticalAlignment.Center;

                    HoverOverlay.Children.Add(loadingText);

                    try
                    {
                        string profilePictureUrl = await _profilePicturesRepo.UploadProfilePicture(
                            UserSession.UserId,
                            openFileDialog.FileName
                        );

                        BitmapImage bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(profilePictureUrl, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                        bitmap.EndInit();

                        ProfileImage.Source = bitmap;

                        MessageBox.Show("Profilbild erfolgreich aktualisiert!",
                            "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    finally
                    {
                        HoverOverlay.Children.Remove(loadingText);
                        DarkOverlay.Opacity = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Ändern des Profilbilds:\n" + ex.Message,
                    "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void DeleteProfilePicture_Click(object sender, RoutedEventArgs e)
        {
            ProfileImageDropdown.Visibility = Visibility.Collapsed;

            MessageBoxResult result = MessageBox.Show(
                "Möchten Sie Ihr Profilbild wirklich löschen?",
                "Profilbild löschen",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _profilePicturesRepo.DeleteProfilePicture(UserSession.UserId);
                    ProfileImage.Source = null;

                    MessageBox.Show("Profilbild erfolgreich gelöscht.",
                        "Erfolg", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fehler beim Löschen des Profilbilds:\n" + ex.Message,
                        "Fehler", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Leere Event-Handler für Vollständigkeit
        private void DeleteAccount_Click(object sender, RoutedEventArgs e) { }
        private void SavePersonalData_Click(object sender, RoutedEventArgs e) { }
    }
}