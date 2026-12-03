using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VeloShop.Views
{
    public partial class Commander : Form
    {
        public Commander()
        {
            InitializeComponent();
            ChargerPanier();
        }

        private void ChargerPanier()
        {
            // 📦 Récap des articles
            textBox6.Text = string.Join(", ", PanierManager.Articles.Select(a => a.Nom));
            textBox7.Text = PanierManager.NombreArticles().ToString();

            // 🎁 Frais livraison OU réduction (selon code promo)
            if (PanierManager.ReductionPourcent > 0)
            {
                textBox8.Text = $"-{PanierManager.Reduction():F2} € (code {PanierManager.CodePromoApplique} -{PanierManager.ReductionPourcent:0}%)";
                textBox8.ForeColor = Color.FromArgb(46, 204, 113);   // vert
            }
            else
            {
                textBox8.Text = PanierManager.Articles.Count == 0
                    ? "0.00 €"
                    : $"{PanierManager.FraisLivraison:F2} €";
                textBox8.ForeColor = Color.FromArgb(62, 39, 35);      // marron normal
            }

            // 💰 Total
            textBoxTotal.Text = $"{PanierManager.Total():F2} €";
        }

        // ✅ Bouton "Valider la commande"
        private void buttonValider_Click(object sender, EventArgs e)
        {
            MessageBox.Show("✅ Commande validée ! Merci pour votre achat.",
                "VeloShop", MessageBoxButtons.OK, MessageBoxIcon.Information);

            PanierManager.Vider();     // vide le panier + le code promo
            this.Close();
        }

        // ← Bouton "Annuler"
        private void buttonAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}