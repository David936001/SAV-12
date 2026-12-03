using VeloShop.Models;

namespace VeloShop
{
    public static class SessionManager
    {
        // Stocke l'utilisateur actuellement connecté (Client ou Admin)
        public static User? CurrentUser { get; set; }

        public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == "Admin";

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}