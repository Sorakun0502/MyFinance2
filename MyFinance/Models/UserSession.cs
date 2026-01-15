using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinance.Models
{
    public static class UserSession
    {
        private static User CurrentUser { get; set; }
        public static int UserId => CurrentUser != null ? CurrentUser.UserID : -1;
        public static DateTime LoginTime { get; set; } 

        public static void Login(User user)
        {
            CurrentUser = user;
            LoginTime = DateTime.Now;
        }
        public static void Logout()
        {
            CurrentUser = null;
            LoginTime = DateTime.MinValue;
        }
        public static TimeSpan GetSessionDuration()
        {
            if (CurrentUser == null)
            {
                throw new InvalidOperationException("No user is currently logged in.");
            }
             return DateTime.Now - LoginTime;
        }
    }
}
