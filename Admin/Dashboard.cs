using System;
using System.Windows.Forms;

namespace VeloShop.Admin
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            labelDate.Text = $"📅 {DateTime.Now:dd/MM/yyyy}";
        }

        // 1. Tableau de bord
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Tableaudebord().ShowDialog();
            this.Show();
        }

        // 2. Demandes SAV
        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            new demandesav().ShowDialog();
            this.Show();
        }

        // 3. Liste des clients
        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Listedesclients().ShowDialog();
            this.Show();
        }

        // 4. Produits / Pièces
        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();

            // On crée une vraie fenêtre temporaire
            Form host = new Form();
            host.Text = "VeloShop Admin - Produits / Pièces";
            host.ClientSize = new Size(1214, 551);
            host.StartPosition = FormStartPosition.CenterScreen;
            host.BackColor = Color.FromArgb(253, 246, 240);
            host.FormBorderStyle = FormBorderStyle.FixedSingle;

            // On colle ta page dedans
            pieceproduit page = new pieceproduit();
            page.Dock = DockStyle.Fill;
            host.Controls.Add(page);

            // On affiche la fenêtre
            host.ShowDialog();

            this.Show();
        }

        // 5. Chat / Messagerie
        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            new chat().ShowDialog();
            this.Show();
        }

        // 6. Retours / Remboursements / Garanties
        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            new retourremboursementetgarantie().ShowDialog();
            this.Show();
        }
    }
}