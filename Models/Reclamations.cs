
using System;

namespace VeloShop.Models
{
    public class Reclamation
    {
        public int Id { get; set; }

        public string Nom { get; set; } = "";

        public string Email { get; set; } = "";

        public string Telephone { get; set; } = "";

        public string Type { get; set; } = "";       // Réparation, Échange, Retour, Autre

        public string Produit { get; set; } = "";    // Nom du produit concerné

        public string Description { get; set; } = "";

        public string Statut { get; set; } = "En attente";  // En attente, En cours, Traitée, Résolue

        public string Priorite { get; set; } = "Normale";   // Basse, Normale, Haute

        public DateTime Date { get; set; } = DateTime.Now;

        public string NumeroTicket { get; set; } = "";      // Ex: SAV-0001

        // Propriété pour l'affichage facile dans les DataGrids
        public string DateString => Date.ToString("dd/MM/yyyy HH:mm");
    }
}