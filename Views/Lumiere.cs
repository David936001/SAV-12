
using System;
using System.Windows.Forms;

namespace VeloShop.Views
{
    public partial class Lumiere : Form
    {
        // 🏷️ Configuration promo
        private const decimal PRIX_NORMAL = 19.90m;
        private const decimal REDUCTION_PCT = 25m;   // -25%
        private const bool EN_PROMO = true;

        private decimal PrixPromo => Math.Round(PRIX_NORMAL * (1 - REDUCTION_PCT / 100), 2);

        public Lumiere()
        {
            InitializeComponent();
            AppliquerPromo();
        }

        private void AppliquerPromo()
        {
            if (EN_PROMO && REDUCTION_PCT > 0)
            {
                labelBadgeHeader.Visible = true;
                labelBadgeHeader.Text = $"-{REDUCTION_PCT:0}%";

                labelBadgePromo.Visible = true;
                labelBadgePromo.Text = $"-{REDUCTION_PCT:0}%";

                labelPrixBarre.Visible = true;
                labelPrixBarre.Text = $"{PRIX_NORMAL:F2} €";

                label1.Text = $"{PrixPromo:F2} €";
            }
            else
            {
                labelBadgeHeader.Visible = false;
                labelBadgePromo.Visible = false;
                labelPrixBarre.Visible = false;
                label1.Text = $"{PRIX_NORMAL:F2} €";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            decimal prixAAjouter = EN_PROMO ? PrixPromo : PRIX_NORMAL;

            PanierManager.Ajouter("Lumière de vélo", prixAAjouter, Properties.Resources.lmr);

            string message = EN_PROMO
                ? $"✅ Lumière de vélo ajoutée au panier !\n\n🔥 Prix promo : {PrixPromo:F2} € (-{REDUCTION_PCT:0}%)\n(au lieu de {PRIX_NORMAL:F2} €)\n\nVoulez-vous voir votre panier ?"
                : $"✅ Lumière de vélo ajoutée au panier !\n\nPrix : {PRIX_NORMAL:F2} €\n\nVoulez-vous voir votre panier ?";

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