using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HabitTracker.Helpers
{
    public static class Session
    {
        public static int CurrentUserId { get; set; } = 0;
        public static string CurrentUsername { get; set; } = "";
        public static bool IsLoggedIn => CurrentUserId > 0;
        public static void Logout()
        {
            CurrentUserId = 0;
            CurrentUsername = "";
        }
    }
}
