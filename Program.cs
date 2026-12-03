using VeloShop.Data;

namespace VeloShop
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Création de la base SQLite
            Database.Initialize();

            // Lancement de la page Login
            Application.Run(new Login());
        }
    }
}