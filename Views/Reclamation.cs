using System;

namespace VeloShop.Views
{
    public class Reclamation
    {
        public DateTime Date { get; set; }
        public string Nom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
        public string Type { get; set; }        // Réparation, Échange, Retour, Autre
        public string Produit { get; set; }
        public string Description { get; set; }

        public Reclamation()
        {
            Date = DateTime.Now;
        }
    }
}