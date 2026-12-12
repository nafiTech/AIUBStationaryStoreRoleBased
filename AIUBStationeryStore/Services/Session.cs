using AIUBStationeryStore.Models;

namespace AIUBStationeryStore.Services
{
    
    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static bool IsAdmin
        {
            get { return CurrentUser != null && CurrentUser.Role == "Admin"; }
        }

        public static void Clear()
        {
            CurrentUser = null;
        }
    }
}
