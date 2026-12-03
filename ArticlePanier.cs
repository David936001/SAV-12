using System.Drawing;

namespace VeloShop.Views
{
    public class ArticlePanier
    {
        public string Nom { get; set; }
        public decimal Prix { get; set; }
        public Image Image { get; set; }
        public int Quantite { get; set; }

        public decimal SousTotal => Prix * Quantite;

        public ArticlePanier(string nom, decimal prix, Image image, int quantite = 1)
        {
            Nom = nom;
            Prix = prix;
            Image = image;
            Quantite = quantite;
        }
    }
}