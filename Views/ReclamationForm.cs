using System;
using System.Linq;
using System.Windows.Forms;

namespace VeloShop.Views
{
    public partial class ReclamationForm : Form
    {
        public ReclamationForm()
        {
            InitializeComponent();
            ChargerProduits();
        }

        private void ChargerProduits()
        {
            comboBoxProduit.Items.Add("VTT Sport");
            comboBoxProduit.Items.Add("Vélo Électrique");
            comboBoxProduit.Items.Add("Casque pour homme");
            comboBoxProduit.Items.Add("Pompe pour vélo");
            comboBoxProduit.Items.Add("Pneu de vélo");
            comboBoxProduit.Items.Add("Lumière de vélo");
            comboBoxProduit.Items.Add("Autre / Non précisé");
            comboBoxProduit.SelectedIndex = 0;
        }

        private void buttonEnvoyer_Click(object sender, EventArgs e)
        {
            // ✅ Validation
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Veuillez saisir votre nom.", "Champ manquant",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNom.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Veuillez saisir votre email.", "Champ manquant",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            // Vérifier qu'un type est choisi
            string type = null;
            if (radioReparation.Checked) type = "Réparation";
            else if (radioEchange.Checked) type = "Échange";
            else if (radioRetour.Checked) type = "Retour / Remboursement";
            else if (radioAutre.Checked) type = "Autre";

            if (type == null)
            {
                MessageBox.Show("Veuillez choisir un type de réclamation.", "Type manquant",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Veuillez décrire votre problème.", "Description manquante",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDescription.Focus();
                return;
            }

            // ✅ Créer la réclamation
            var reclamation = new Reclamation
            {
                Nom = txtNom.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Telephone = txtTelephone.Text.Trim(),
                Type = type,
                Produit = comboBoxProduit.SelectedItem?.ToString() ?? "Non précisé",
                Description = txtDescription.Text.Trim()
            };

            ReclamationManager.Ajouter(reclamation);

            // ✅ Confirmation
            MessageBox.Show(
                $"✅ Réclamation envoyée avec succès !\n\n" +
                $"📋 Type : {reclamation.Type}\n" +
                $"📦 Produit : {reclamation.Produit}\n" +
                $"📅 Date : {reclamation.Date:dd/MM/yyyy HH:mm}\n\n" +
                $"Notre équipe vous contactera sous 48h à l'adresse :\n{reclamation.Email}",
                "Réclamation envoyée",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.Close();
        }

        private void buttonAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}