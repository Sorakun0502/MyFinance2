using MyFinance.Models;
using MyFinance.Pages;
using System;
using System.Windows;
using System.Windows.Input;
using MyFinance.Repositories;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MaterialDesignThemes.Wpf;

namespace MyFinance
{
    /// <summary>
    /// Interaktionslogik für MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        LoginScreen _loginScreen;
        private readonly ProfilePicturesRepository _profilePicturesRepo;
        public MainWindow(LoginScreen loginScreen)
        {
            InitializeComponent();

            SnackbarMainWindow.MessageQueue = new SnackbarMessageQueue();

            // Check if user is logged in
            if (UserSession.UserId == -1)
            {
                SnackbarMainWindow.MessageQueue.Enqueue("Sie müssen eingeloggt sein um auf das Fenster zuzugreifen.");
                this.Close();
                return;
            }
            Application.Current.MainWindow = this;
            _loginScreen = loginScreen;
            _profilePicturesRepo = new ProfilePicturesRepository();

            

            LoadHeaderProfilePicturesSync();

            ContentFrame.Navigate(new MainWindowPage());
        }
        public void LogoutAndReturnToLogin()
        {
            // Session beenden
            UserSession.Logout();

            // LoginScreen anzeigen
            _loginScreen.Show();
            _loginScreen.Visibility = Visibility.Visible;

            // MainWindow schließen
            this.Close();
        }
        private async void LoadHeaderProfilePicturesSync() // Der Name bleibt gleich, damit du nichts anderes ändern musst
        {
            try
            {
                // 1. URL holen, ohne den UI-Thread zu blockieren
                string profilePictureUrl = await _profilePicturesRepo.GetProfilePictureUrl(UserSession.UserId);

                if (!string.IsNullOrEmpty(profilePictureUrl))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(profilePictureUrl, UriKind.Absolute);
                    // OnLoad sorgt dafür, dass das Bild sofort in den Speicher geladen wird
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                    bitmap.EndInit();

                    // 2. Falls das Bild noch lädt, warten wir asynchron darauf
                    if (bitmap.IsDownloading)
                    {
                        TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
                        bitmap.DownloadCompleted += (s, e) => tcs.SetResult(true);
                        bitmap.DownloadFailed += (s, e) => tcs.SetResult(false);
                        await tcs.Task;
                    }

                    // 3. Erst jetzt, wo das Bild fertig im RAM liegt, zeigen wir es an
                    HeaderProfileImage.Source = bitmap;
                    HeaderProfileImage.Visibility = Visibility.Visible;
                    HeaderDefaultAvatar.Visibility = Visibility.Collapsed;
                }
                else
                {
                    SetDefaultAvatar();
                }
            }
            catch (Exception)
            {
                SetDefaultAvatar();
            }
        }

        // Hilfsmethode für den Standard-Avatar
        private void SetDefaultAvatar()
        {
            HeaderProfileImage.Visibility = Visibility.Collapsed;
            HeaderDefaultAvatar.Visibility = Visibility.Visible;
        }

        public void RefreshHeaderProfilePicture()
        {
            LoadHeaderProfilePicturesSync();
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

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            UserSession.Logout();
            LoginScreen loginScreen = new LoginScreen();
            Application.Current.MainWindow = loginScreen;
            this.Close();
            loginScreen.Show();
        }
    }
}
