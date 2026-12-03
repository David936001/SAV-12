using System.Collections.Generic;
using System.Linq;

namespace VeloShop.Views
{
    public static class PanierManager
    {
        // Liste des articles (partagée partout)
        public static List<ArticlePanier> Articles { get; } = new List<ArticlePanier>();

        // Frais de livraison fixes
        public const decimal FraisLivraison = 5.90m;

        // 🎁 Réduction par code promo (en %)
        public static decimal ReductionPourcent { get; set; } = 0m;
        public static string CodePromoApplique { get; set; } = null;

        /// <summary>
        /// Ajoute un article au panier. Si le même produit existe déjà, incrémente la quantité.
        /// </summary>
        public static void Ajouter(string nom, decimal prix, System.Drawing.Image image)
        {
            var existant = Articles.FirstOrDefault(a => a.Nom == nom);
            if (existant != null)
            {
                existant.Quantite++;
            }
            else
            {
                Articles.Add(new ArticlePanier(nom, prix, image));
            }
        }

        /// <summary>
        /// Supprime un article du panier.
        /// </summary>
        public static void Supprimer(ArticlePanier article)
        {
            Articles.Remove(article);
        }

        /// <summary>
        /// Vide le panier + retire le code promo.
        /// </summary>
        public static void Vider()
        {
            Articles.Clear();
            ReductionPourcent = 0m;
            CodePromoApplique = null;
        }

        /// <summary>
        /// Sous-total = somme des articles.
        /// </summary>
        public static decimal SousTotal()
        {
            return Articles.Sum(a => a.SousTotal);
        }

        /// <summary>
        /// Réduction en euros selon le code promo appliqué.
        /// </summary>
        public static decimal Reduction()
        {
            return System.Math.Round(SousTotal() * ReductionPourcent / 100, 2);
        }

        /// <summary>
        /// Total = sous-total − réduction + livraison.
        /// </summary>
        public static decimal Total()
        {
            if (Articles.Count == 0) return 0m;
            return SousTotal() - Reduction() + FraisLivraison;
        }

        /// <summary>
        /// Nombre total d'articles (quantités incluses).
        /// </summary>
        public static int NombreArticles()
        {
            return Articles.Sum(a => a.Quantite);
        }
    }
}