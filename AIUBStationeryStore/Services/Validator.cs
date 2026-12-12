using System.Text.RegularExpressions;

namespace AIUBStationeryStore.Services
{
    public static class Validator
    {
        
        public static bool IsValidUsername(string username)
        {
            return Regex.IsMatch(username ?? "", @"^[A-Za-z0-9_.]{3,30}$");
        }

        
        public static bool IsValidPhone(string phone)
        {
            return Regex.IsMatch(phone ?? "", @"^\+?[0-9]{10,15}$");
        }

        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrEmpty(password) && password.Length >= 6 && password.Length <= 100;
        }
    }
}
