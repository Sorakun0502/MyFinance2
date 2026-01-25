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
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using MaterialDesignThemes.Wpf;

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

            SnackbarProfilPage.MessageQueue = new SnackbarMessageQueue();

            _userRepo = new UserRepository();
            _profilePicturesRepo = new ProfilePicturesRepository();

            this.DataContext = this;

            LoginHistory = new ObservableCollection<LoginHistoryItem>();

            LoadLoginHistory();
            LoadProfileData();

            // Event-Handler für Klicks auf die gesamte Page
            this.PreviewMouseDown += Page_PreviewMouseDown;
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
                SnackbarProfilPage.MessageQueue.Enqueue("Fehler beim Laden des Profils:\n" + ex.Message);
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
                SnackbarProfilPage.MessageQueue.Enqueue("Fehler beim Laden des Anmeldeverlaufs:\n" + ex.Message);
            }
        }

        private void RefreshLoginHistory_Click(object sender, RoutedEventArgs e)
        {
            LoadLoginHistory();
            SnackbarProfilPage.MessageQueue.Enqueue("Anmeldeverlauf wurde aktualisiert.");
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(CurrentPasswordBox.Password) ||
                string.IsNullOrEmpty(NewPasswordBox.Password) ||
                string.IsNullOrEmpty(ConfirmPasswordBox.Password))
            {
                SnackbarProfilPage.MessageQueue.Enqueue("Bitte füllen Sie alle Passwortfelder aus.");
                return;
            }

            if (NewPasswordBox.Password != ConfirmPasswordBox.Password)
            {
                SnackbarProfilPage.MessageQueue.Enqueue("Die neuen Passwörter stimmen nicht überein.");
                return;
            }

            try
            {
                _userRepo.ChangePassword(
                    UserSession.UserId,
                    CurrentPasswordBox.Password,
                    NewPasswordBox.Password
                );

                SnackbarProfilPage.MessageQueue.Enqueue("Passwort erfolgreich geändert.");

                CurrentPasswordBox.Clear();
                NewPasswordBox.Clear();
                ConfirmPasswordBox.Clear();
            }
            catch (Exception ex)
            {
                SnackbarProfilPage.MessageQueue.Enqueue("Fehler beim Ändern des Passworts:\n" + ex.Message);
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

                        // Header-Profilbild im MainWindow aktualisieren
                        MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
                        if (mainWindow != null)
                        {
                            mainWindow.RefreshHeaderProfilePicture();
                        }

                        SnackbarProfilPage.MessageQueue.Enqueue("Profilbild erfolgreich aktualisiert!");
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
                SnackbarProfilPage.MessageQueue.Enqueue("Fehler beim Ändern des Profilbilds:\n" + ex.Message);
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

                    // Header-Profilbild im MainWindow aktualisieren
                    MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
                    if (mainWindow != null)
                    {
                        mainWindow.RefreshHeaderProfilePicture();
                    }

                    SnackbarProfilPage.MessageQueue.Enqueue("Profilbild erfolgreich gelöscht.");
                }
                catch (Exception ex)
                {
                    SnackbarProfilPage.MessageQueue.Enqueue("Fehler beim Löschen des Profilbilds:\n" + ex.Message);
                }
            }
        }

        private void DeleteAccount_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Möchten Sie Ihr Konto wirklich löschen? Dieser Vorgang ist unwiderruflich.",
                "Konto löschen",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _userRepo.DeleteUser(UserSession.UserId);

                UserSession.Logout();

                MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
                LoginScreen loginScreen = new LoginScreen();
                Application.Current.MainWindow = loginScreen;
                mainWindow.Close();
                loginScreen.Show();
            }
        }

        private void SavePersonalData_Click(object sender, RoutedEventArgs e) { }

        /// <summary>
        /// Schließt das Dropdown, wenn außerhalb geklickt wird
        /// </summary>
        private void Page_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            // Prüfen ob das Dropdown sichtbar ist
            if (ProfileImageDropdown.Visibility != Visibility.Visible)
                return;

            // Hole die Position des Klicks
            Point clickPosition = e.GetPosition(this);

            // Hole die Bounds des Dropdown-Menüs
            Point dropdownPosition = ProfileImageDropdown.TransformToAncestor(this).Transform(new Point(0, 0));
            Rect dropdownBounds = new Rect(
                dropdownPosition.X,
                dropdownPosition.Y,
                ProfileImageDropdown.ActualWidth,
                ProfileImageDropdown.ActualHeight
            );

            // Hole die Bounds des Profilbild-Bereichs (HoverOverlay)
            Point imagePosition = HoverOverlay.TransformToAncestor(this).Transform(new Point(0, 0));
            Rect imageBounds = new Rect(
                imagePosition.X,
                imagePosition.Y,
                HoverOverlay.ActualWidth,
                HoverOverlay.ActualHeight
            );

            // Wenn außerhalb von beiden geklickt wurde, schließe das Dropdown
            if (!dropdownBounds.Contains(clickPosition) && !imageBounds.Contains(clickPosition))
            {
                ProfileImageDropdown.Visibility = Visibility.Collapsed;

                // Fade-Out Animation für die Overlay-Elemente
                DoubleAnimation fadeOut = new DoubleAnimation();
                fadeOut.From = 1;
                fadeOut.To = 0;
                fadeOut.Duration = TimeSpan.FromMilliseconds(200);

                DarkOverlay.BeginAnimation(UIElement.OpacityProperty, fadeOut);
                CameraIcon.BeginAnimation(UIElement.OpacityProperty, fadeOut);
            }
        }
    }
}