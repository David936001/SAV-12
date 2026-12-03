using System.Collections.Generic;
using System.Linq;

namespace VeloShop.Views
{
    public static class ReclamationManager
    {
        // 📋 Liste de toutes les réclamations (partagée)
        public static List<Reclamation> Reclamations { get; } = new List<Reclamation>();

        /// <summary>
        /// Ajoute une réclamation.
        /// </summary>
        public static void Ajouter(Reclamation r)
        {
            Reclamations.Add(r);
        }

        /// <summary>
        /// Nombre total de réclamations.
        /// </summary>
        public static int Nombre()
        {
            return Reclamations.Count;
        }

        /// <summary>
        /// Vide toutes les réclamations (admin).
        /// </summary>
        public static void Vider()
        {
            Reclamations.Clear();
        }
    }
}