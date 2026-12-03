namespace VeloShop.Models
{
    public class LigneCommande
    {
        public int Id { get; set; }
        public int CommandeId { get; set; }
        public int ProduitId { get; set; }
        public int Quantite { get; set; }
        public decimal PrixUnitaire { get; set; }

        // Champs d'affichage (remplis lors de la lecture en base, pas stockés dans LignesCommande)
        public string NomProduit { get; set; } = "";
        public string ImageUrl { get; set; } = "";

        // Propriété calculée
        public decimal SousTotal => Quantite * PrixUnitaire;
    }
}