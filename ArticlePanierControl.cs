using System;
using System.Drawing;
using System.Windows.Forms;

namespace VeloShop.Views
{
    public partial class ArticlePanierControl : UserControl
    {
        private ArticlePanier _article;
        private Action _onChange;

        public ArticlePanierControl(ArticlePanier article, Action onChange = null)
        {
            InitializeComponent();
            _article = article;
            _onChange = onChange;

            pictureBoxImage.Image = article.Image;
            labelNom.Text = article.Nom;
            labelPrix.Text = $"{article.Prix:F2} €";
            numericQuantite.Value = article.Quantite;

            numericQuantite.ValueChanged += NumericQuantite_ValueChanged;
            buttonSupprimer.Click += ButtonSupprimer_Click;
        }

        private void NumericQuantite_ValueChanged(object sender, EventArgs e)
        {
            _article.Quantite = (int)numericQuantite.Value;
            _onChange?.Invoke();
        }

        private void ButtonSupprimer_Click(object sender, EventArgs e)
        {
            PanierManager.Supprimer(_article);
            _onChange?.Invoke();
        }
    }
}