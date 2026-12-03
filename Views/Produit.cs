using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace VeloShop.Views
{
    public partial class Produit : Form
    {
        // 📦 Modèle interne d'un produit
        private class ProduitItem
        {
            public string Nom { get; set; }
            public string Categorie { get; set; }
            public decimal Prix { get; set; }
            public decimal? Reduction { get; set; }
            public Panel Card { get; set; }
            public Label BadgePromo { get; set; }
            public Label LabelPrixBarre { get; set; }

            public bool EnPromo => Reduction.HasValue && Reduction.Value > 0;
            public decimal PrixPromo => EnPromo ? Math.Round(Prix * (1 - Reduction.Value / 100), 2) : Prix;
        }

        private List<ProduitItem> _produits = new List<ProduitItem>();

        public Produit()
        {
            InitializeComponent();
            InitialiserFiltres();
            ChargerProduits();
            MettreAJourBadgePanier();
            AppiquerFiltreEtTri();
        }

        // =============================================
        // INITIALISATION
        // =============================================

        private void InitialiserFiltres()
        {
            // 📂 Catégories
            comboBoxCategorie.Items.Add("Toutes catégories");
            comboBoxCategorie.Items.Add("Vélos");
            comboBoxCategorie.Items.Add("Accessoires");
            comboBoxCategorie.Items.Add("🔥 Promotions");
            comboBoxCategorie.SelectedIndex = 0;

            // 📊 Tri
            comboBoxTri.Items.Add("Nom (A → Z)");
            comboBoxTri.Items.Add("Nom (Z → A)");
            comboBoxTri.Items.Add("Prix croissant");
            comboBoxTri.Items.Add("Prix décroissant");
            comboBoxTri.Items.Add("🔥 Meilleures promos");
            comboBoxTri.SelectedIndex = 0;
        }

        private void ChargerProduits()
        {
            _produits = new List<ProduitItem>
            {
                new ProduitItem { Nom = "VTT",               Categorie = "Vélos",       Prix = 299.90m, Reduction = 20m, Card = panelCard1, BadgePromo = labelBadgePromo1, LabelPrixBarre = labelPrixBarre1 },
                new ProduitItem { Nom = "Vélo électrique",   Categorie = "Vélos",       Prix = 290.99m, Reduction = 15m, Card = panelCard2, BadgePromo = labelBadgePromo2, LabelPrixBarre = labelPrixBarre2 },
                new ProduitItem { Nom = "Casque pour homme", Categorie = "Accessoires", Prix = 21.90m,  Reduction = 30m, Card = panelCard3, BadgePromo = labelBadgePromo3, LabelPrixBarre = labelPrixBarre3 },
                new ProduitItem { Nom = "Pompe",             Categorie = "Accessoires", Prix = 15.90m,  Reduction = null,Card = panelCard4, BadgePromo = labelBadgePromo4, LabelPrixBarre = labelPrixBarre4 },
                new ProduitItem { Nom = "Pneu de vélo",      Categorie = "Accessoires", Prix = 39.90m,  Reduction = 10m, Card = panelCard5, BadgePromo = labelBadgePromo5, LabelPrixBarre = labelPrixBarre5 },
                new ProduitItem { Nom = "Lumière de vélo",   Categorie = "Accessoires", Prix = 19.90m,  Reduction = 25m, Card = panelCard6, BadgePromo = labelBadgePromo6, LabelPrixBarre = labelPrixBarre6 }
            };

            foreach (var p in _produits)
            {
                if (p.EnPromo)
                {
                    p.BadgePromo.Visible = true;
                    p.BadgePromo.Text = $"-{p.Reduction.Value:0}%";
                    p.LabelPrixBarre.Visible = true;
                    p.LabelPrixBarre.Text = $"{p.Prix:F2} €";
                }
                else
                {
                    p.BadgePromo.Visible = false;
                    p.LabelPrixBarre.Visible = false;
                }
            }
        }

        // =============================================
        // FILTRE + TRI
        // =============================================

        private void AppiquerFiltreEtTri()
        {
            string recherche = txtRecherche.Text.Trim().ToLower();
            string categorie = comboBoxCategorie.SelectedItem?.ToString() ?? "Toutes catégories";
            string tri = comboBoxTri.SelectedItem?.ToString() ?? "Nom (A → Z)";

            var resultats = _produits
                .Where(p => string.IsNullOrEmpty(recherche) || p.Nom.ToLower().Contains(recherche))
                .Where(p =>
                    categorie == "Toutes catégories" ||
                    (categorie == "🔥 Promotions" && p.EnPromo) ||
                    (categorie != "🔥 Promotions" && p.Categorie == categorie))
                .ToList();

            switch (tri)
            {
                case "Nom (A → Z)":
                    resultats = resultats.OrderBy(p => p.Nom).ToList();
                    break;
                case "Nom (Z → A)":
                    resultats = resultats.OrderByDescending(p => p.Nom).ToList();
                    break;
                case "Prix croissant":
                    resultats = resultats.OrderBy(p => p.PrixPromo).ToList();
                    break;
                case "Prix décroissant":
                    resultats = resultats.OrderByDescending(p => p.PrixPromo).ToList();
                    break;
                case "🔥 Meilleures promos":
                    resultats = resultats.OrderByDescending(p => p.Reduction ?? 0).ToList();
                    break;
            }

            foreach (var p in _produits)
                p.Card.Visible = false;

            bool modePromo = (categorie == "🔥 Promotions");
            labelTitrePromo.Visible = modePromo;

            if (resultats.Count == 0)
            {
                labelAucunResultat.Visible = true;
            }
            else
            {
                labelAucunResultat.Visible = false;

                int startY = modePromo ? 50 : 20;
                for (int i = 0; i < resultats.Count; i++)
                {
                    var card = resultats[i].Card;
                    card.Visible = true;
                    card.BringToFront();

                    int col = i % 3;
                    int row = i / 3;
                    card.Location = new Point(40 + col * 410, startY + row * 220);
                }
            }

            if (modePromo && resultats.Count > 0)
                labelTitrePromo.BringToFront();
        }

        // =============================================
        // EVENTS
        // =============================================

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            AppiquerFiltreEtTri();
        }

        private void comboBoxCategorie_SelectedIndexChanged(object sender, EventArgs e)
        {
            AppiquerFiltreEtTri();
        }

        private void comboBoxTri_SelectedIndexChanged(object sender, EventArgs e)
        {
            AppiquerFiltreEtTri();
        }

        // =============================================
        // BADGE PANIER
        // =============================================

        private void MettreAJourBadgePanier()
        {
            int nb = PanierManager.NombreArticles();
            buttonPanier.Text = nb > 0
                ? $"🛒 Mon Panier ({nb})"
                : "🛒 Mon Panier";
        }

        // =============================================
        // NAVIGATION
        // =============================================

        private void buttonPanier_Click(object sender, EventArgs e)
        {
            Panier panierForm = new Panier();
            panierForm.ShowDialog();
            MettreAJourBadgePanier();
        }

        private void buttonReclamation_Click(object sender, EventArgs e)
        {
            ReclamationForm reclamationForm = new ReclamationForm();
            reclamationForm.ShowDialog();
        }

        private void buttonVTT_Click(object sender, EventArgs e)
        {
            new VTT().ShowDialog();
            MettreAJourBadgePanier();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Electrique().ShowDialog();
            MettreAJourBadgePanier();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            new Casque().ShowDialog();
            MettreAJourBadgePanier();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form host = new Form();
            host.Text = "VeloShop - Pompe";
            host.ClientSize = new Size(1072, 460);
            host.StartPosition = FormStartPosition.CenterScreen;
            host.FormBorderStyle = FormBorderStyle.FixedSingle;
            host.MaximizeBox = false;
            host.BackColor = Color.FromArgb(253, 246, 240);

            Pompe pompeControl = new Pompe();
            pompeControl.Dock = DockStyle.Fill;
            host.Controls.Add(pompeControl);

            host.ShowDialog();
            MettreAJourBadgePanier();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            new Pneu().ShowDialog();
            MettreAJourBadgePanier();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            new Lumiere().ShowDialog();
            MettreAJourBadgePanier();
        }
    }
}