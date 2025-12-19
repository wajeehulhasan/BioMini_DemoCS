using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioMini_DemoCS
{
    public static class UserSession
    {
        public static string UserId { get; set; }
        public static string Username { get; set; }
        public static int RoleId { get; set; }
        public static bool IsLoggedIn { get; set; }
        public static int SessionId { get; set; }

        public static void ClearSession()
        {
            UserId = "";
            Username = string.Empty;
            RoleId = 0;
            SessionId = 0;
            IsLoggedIn = false;
        }
    }
}
