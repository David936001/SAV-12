using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace VeloShop.Views
{
    public partial class Panier : Form
    {
        // 🎁 Codes promo valides : Code → Réduction en %
        private static readonly Dictionary<string, decimal> CodesPromo = new Dictionary<string, decimal>
        {
            { "VELO5",     5m  },   // -5%
            { "BIENVENUE", 10m },   // -10%
            { "PROMO10",   10m },   // -10%
            
        };

        // 🎁 Code promo actuellement appliqué
        private string _codePromoApplique = null;
        private decimal _reductionPct = 0m;

        public Panier()
        {
            InitializeComponent();
            RafraichirPanier();
        }

        // =============================================
        // AFFICHAGE
        // =============================================

        private void RafraichirPanier()
        {
            flowLayoutPanelArticles.Controls.Clear();

            if (PanierManager.Articles.Count == 0)
            {
                labelVide.Visible = true;
                flowLayoutPanelArticles.Visible = false;
            }
            else
            {
                labelVide.Visible = false;
                flowLayoutPanelArticles.Visible = true;

                foreach (var article in PanierManager.Articles)
                {
                    var control = new ArticlePanierControl(article, RafraichirPanier);
                    control.Width = flowLayoutPanelArticles.Width - 25;
                    flowLayoutPanelArticles.Controls.Add(control);
                }
            }

            MettreAJourTotaux();
            labelTitreArticles.Text = $"🛍 Vos articles ({PanierManager.NombreArticles()})";
        }

        private void MettreAJourTotaux()
        {
            decimal sousTotal = PanierManager.SousTotal();
            decimal reduction = Math.Round(sousTotal * _reductionPct / 100, 2);
            decimal livraison = PanierManager.Articles.Count == 0 ? 0m : PanierManager.FraisLivraison;
            decimal total = sousTotal - reduction + livraison;

            if (PanierManager.Articles.Count == 0) total = 0m;

            // Sous-total avec réduction visible
            if (_reductionPct > 0 && sousTotal > 0)
            {
                labelSousTotalValeur.Text = $"{sousTotal:F2} € → {sousTotal - reduction:F2} €";
                labelSousTotalValeur.ForeColor = Color.FromArgb(46, 204, 113);   // vert
            }
            else
            {
                labelSousTotalValeur.Text = $"{sousTotal:F2} €";
                labelSousTotalValeur.ForeColor = Color.FromArgb(62, 39, 35);
            }

            labelLivraisonValeur.Text = $"{livraison:F2} €";
            labelTotalValeur.Text = $"{total:F2} €";
        }

        // =============================================
        // CODE PROMO
        // =============================================

        private void buttonAppliquerCode_Click(object sender, EventArgs e)
        {
            AppliquerCodePromo();
        }

        private void txtCodePromo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AppliquerCodePromo();
                e.SuppressKeyPress = true;
            }
        }

        private void AppliquerCodePromo()
        {
            string code = txtCodePromo.Text.Trim().ToUpper();

            // Cas 1 : champ vide
            if (string.IsNullOrEmpty(code))
            {
                AfficherStatus("⚠️ Entrez un code promo.", Color.FromArgb(230, 126, 34));
                return;
            }

            // Cas 2 : code déjà appliqué → permet de retirer
            if (_codePromoApplique != null)
            {
                if (code == _codePromoApplique)
                {
                    // Retirer le code
                    _codePromoApplique = null;
                    _reductionPct = 0m;

                    // Synchroniser avec PanierManager
                    PanierManager.ReductionPourcent = 0m;
                    PanierManager.CodePromoApplique = null;

                    buttonAppliquerCode.Text = "✓ Appliquer";
                    txtCodePromo.ReadOnly = false;
                    txtCodePromo.Text = "";
                    MettreAJourTotaux();
                    AfficherStatus("❌ Code promo retiré.", Color.FromArgb(180, 160, 150));
                    return;
                }
                else
                {
                    AfficherStatus("⚠️ Retirez d'abord le code actuel.", Color.FromArgb(230, 126, 34));
                    return;
                }
            }

            // Cas 3 : code valide ?
            if (CodesPromo.TryGetValue(code, out decimal reduction))
            {
                _codePromoApplique = code;
                _reductionPct = reduction;

                // Synchroniser avec PanierManager
                PanierManager.ReductionPourcent = reduction;
                PanierManager.CodePromoApplique = code;

                buttonAppliquerCode.Text = "✗ Retirer";
                txtCodePromo.ReadOnly = true;
                MettreAJourTotaux();
                AfficherStatus($"✅ Code '{code}' appliqué ! -{reduction:0}% de réduction.",
                    Color.FromArgb(46, 204, 113));
            }
            else
            {
                AfficherStatus("❌ Code invalide.", Color.FromArgb(220, 53, 69));
            }
        }

        private void AfficherStatus(string message, Color couleur)
        {
            labelCodePromoStatus.Text = message;
            labelCodePromoStatus.ForeColor = couleur;
        }

        // =============================================
        // NAVIGATION
        // =============================================

        private void button1_Click(object sender, EventArgs e)
        {
            if (PanierManager.Articles.Count == 0)
            {
                MessageBox.Show("Votre panier est vide !", "Panier vide",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Commander commanderForm = new Commander();
            commanderForm.ShowDialog();
            RafraichirPanier();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}