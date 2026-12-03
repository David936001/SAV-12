using System;

namespace VeloShop.Models
{
    public class Commande
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime DateCommande { get; set; } = DateTime.Now;
        public decimal Total { get; set; }
        public string Statut { get; set; } = "En attente"; // En attente, Validée, Expédiée, Livrée, Annulée
        public string ModePaiement { get; set; } = "Carte bancaire";
        public string ModeLivraison { get; set; } = "Point relais";
        public string CodePromo { get; set; } = "";

        // Propriété calculée pour l'affichage facile (pas stockée en base)
        public string DateCommandeString => DateCommande.ToString("dd/MM/yyyy HH:mm");
    }
}