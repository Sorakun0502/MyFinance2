using MyFinance.Models;
using MyFinance.Repositories;
using System;
using System.Collections.Generic;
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
        List<DateTime> loginHistory;
        public ProfilePage()
        {
            InitializeComponent();
            loginHistory = repo.GetAllLoginsByUserId(UserSession.UserId, DatabaseHelper.GetConnection());

            RegistrationTimeText.Text = UserSession.LoginTime.ToString("t");
            LastLoginText.Text = UserSession.LoginTime.ToString("g");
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
            if(string.IsNullOrEmpty(CurrentPasswordBox.Password) || string.IsNullOrEmpty(NewPasswordBox.Password) || string.IsNullOrEmpty(ConfirmPasswordBox.Password))
            {
                MessageBox.Show("Please fill in all password fields.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if(NewPasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("The new passwords do not match.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            else
                userRepsository.ChangePassword(UserSession.UserId, CurrentPasswordBox.Password, NewPasswordBox.Password);
        }

        private void RefreshLoginHistory_Click(object sender, RoutedEventArgs e)
        {
            foreach(DateTime login in loginHistory)
            {
                
            }
        }

        
    }
}
