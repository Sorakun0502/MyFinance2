using System;
using System.Runtime.InteropServices;

namespace MyFinance.Models
{
    public static class UserSession
    {
        private static User CurrentUser { get; set; }
        public static int UserId => CurrentUser != null ? CurrentUser.UserID : -1;
        public static string UserName => CurrentUser != null ? CurrentUser.UserName : null;
        public static DateTime RegisteredSince { get { return CurrentUser.RegisteredSince; } } 
        public static DateTime LoginTime { get { return CurrentUser.LastLogin; } }
        public static string  Os = RuntimeInformation.OSDescription;

        public static void Login(User user)
        {
            CurrentUser = user;
        }
        public static void Logout()
        {
            CurrentUser = null;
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
