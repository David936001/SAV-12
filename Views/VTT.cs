using System;
using System.Windows.Forms;

namespace VeloShop.Views
{
    public partial class VTT : Form
    {
        // 🏷️ Configuration promo
        private const decimal PRIX_NORMAL = 299.90m;
        private const decimal REDUCTION_PCT = 20m;   // -20%
        private const bool EN_PROMO = true;

        private decimal PrixPromo => Math.Round(PRIX_NORMAL * (1 - REDUCTION_PCT / 100), 2);

        public VTT()
        {
            InitializeComponent();
            AppliquerPromo();
        }

        // =============================================
        // AFFICHAGE PROMO
        // =============================================

        private void AppliquerPromo()
        {
            if (EN_PROMO && REDUCTION_PCT > 0)
            {
                // Afficher badge header
                labelBadgeHeader.Visible = true;
                labelBadgeHeader.Text = $"-{REDUCTION_PCT:0}%";

                // Afficher badge promo près du prix
                labelBadgePromo.Visible = true;
                labelBadgePromo.Text = $"-{REDUCTION_PCT:0}%";

                // Afficher prix barré
                labelPrixBarre.Visible = true;
                labelPrixBarre.Text = $"{PRIX_NORMAL:F2} €";

                // Afficher prix promo
                label1.Text = $"{PrixPromo:F2} €";
            }
            else
            {
                // Pas de promo
                labelBadgeHeader.Visible = false;
                labelBadgePromo.Visible = false;
                labelPrixBarre.Visible = false;
                label1.Text = $"{PRIX_NORMAL:F2} €";
            }
        }

        // =============================================
        // AJOUTER AU PANIER
        // =============================================

        private void button1_Click(object sender, EventArgs e)
        {
            decimal prixAAjouter = EN_PROMO ? PrixPromo : PRIX_NORMAL;

            // Ajouter au panier avec le BON prix (promo ou normal)
            PanierManager.Ajouter("VTT Sport", prixAAjouter, Properties.Resources.VTT2);

            // Message avec le prix appliqué
            string message = EN_PROMO
                ? $"✅ VTT Sport ajouté au panier !\n\n🔥 Prix promo : {PrixPromo:F2} € (-{REDUCTION_PCT:0}%)\n(au lieu de {PRIX_NORMAL:F2} €)\n\nVoulez-vous voir votre panier ?"
                : $"✅ VTT Sport ajouté au panier !\n\nPrix : {PRIX_NORMAL:F2} €\n\nVoulez-vous voir votre panier ?";

            var result = MessageBox.Show(
                message,
                "VeloShop",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                Panier panierForm = new Panier();
                panierForm.ShowDialog();
            }

            this.Close();
        }
    }
}