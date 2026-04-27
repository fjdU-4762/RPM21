using RPM21.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPM21
{
    public static class AuthService
    {
        public static User CurrentUser { get; set; }

        public static bool IsGuest => CurrentUser?.Role == "Guest";
        public static bool IsClient => CurrentUser?.Role == "Client";
        public static bool IsManager => CurrentUser?.Role == "Manager";
        public static bool IsAdmin => CurrentUser?.Role == "Administrator";

        public static bool CanEdit => IsAdmin;
        public static bool CanManageStock => IsManager || IsAdmin;

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
