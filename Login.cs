using System;
using System.Windows.Forms;
using VeloShop.Models;
using VeloShop.Services;
using VeloShop.Views;
using VeloShop.Admin;

namespace VeloShop
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = lblPassword.Text; // ou txtPassword selon ton designer

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserService userService = new UserService();
            User? user = userService.Login(email, password);

            if (user == null)
            {
                MessageBox.Show("Email ou mot de passe incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Sauvegarde de l'utilisateur
            SessionManager.CurrentUser = user;

            // =========================================================
            // 🕵️‍♂️ TEST DE DÉBOGAGE : Affiche le rôle lu par le programme
            // =========================================================
            MessageBox.Show($"Rôle lu en base : [{user.Role}]\nRôle attendu : [Admin]", "Test de connexion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // =========================================================

            // Redirection
            if (user.Role.Trim() == "Admin")
            {
                // ✅ Ouvre la page avec les 8 boutons
                VeloShop.Admin.Dashboard dashboardMenu = new VeloShop.Admin.Dashboard();
                dashboardMenu.Show();
                this.Hide();
            }
            else
            {
                Views.Produit pageProduit = new Views.Produit();
                pageProduit.Show();
                this.Hide();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Assure-toi que le nom de ta classe d'inscription est bien "RegisterForm"
            Views.RegisterForm registerForm = new Views.RegisterForm();
            registerForm.Show();
            this.Hide();
        }
    }
}