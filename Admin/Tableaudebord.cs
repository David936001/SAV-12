using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.Data.Sqlite;
using VeloShop.Data;

namespace VeloShop.Admin
{
    public partial class Tableaudebord : Form
    {
        public Tableaudebord()
        {
            InitializeComponent();
            labelDate.Text = $"📅 {DateTime.Now:dd/MM/yyyy}";
            ChargerDashboard();
        }

        private void ChargerDashboard()
        {
            ChargerKPI();
            ChargerGraphique();
            ChargerTableau();
        }

        // =============================================
        // KPI (Nombres en haut)
        // =============================================
        private void ChargerKPI()
        {
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                // Nombre total d'utilisateurs
                using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM Users", connection))
                {
                    labelKPI1Valeur.Text = Convert.ToInt64(cmd.ExecuteScalar()).ToString();
                }

                // Nombre de réclamations
                using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM Reclamations", connection))
                {
                    labelKPI2Valeur.Text = Convert.ToInt64(cmd.ExecuteScalar()).ToString();
                }
            }
            catch
            {
                labelKPI1Valeur.Text = "0";
                labelKPI2Valeur.Text = "0";
            }
        }

        // =============================================
        // GRAPHIQUE (Utilisateurs par rôle)
        // =============================================
        private void ChargerGraphique()
        {
            chartUtilisateurs.Series.Clear();
            chartUtilisateurs.Legends.Clear();

            var serie = new Series("Utilisateurs")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(230, 126, 34), // Orange VeloShop
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                string query = @"
                    SELECT 
                        CASE WHEN Role = 'Admin' THEN 'Admins' ELSE 'Clients' END AS Role,
                        COUNT(*) AS Total
                    FROM Users
                    GROUP BY Role";

                using var cmd = new SqliteCommand(query, connection);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    serie.Points.AddXY(reader["Role"].ToString(), Convert.ToInt32(reader["Total"]));
                }

                if (serie.Points.Count == 0)
                {
                    serie.Points.AddXY("Aucun", 0);
                }

                chartUtilisateurs.Series.Add(serie);
            }
            catch
            {
                serie.Points.AddXY("Erreur", 0);
                chartUtilisateurs.Series.Add(serie);
            }
        }

        // =============================================
        // TABLEAU (Liste des utilisateurs)
        // =============================================
        private void ChargerTableau()
        {
            try
            {
                dataGridViewUtilisateurs.Columns.Clear();
                dataGridViewUtilisateurs.Rows.Clear();

                // Création des colonnes
                dataGridViewUtilisateurs.Columns.Add("Id", "ID");
                dataGridViewUtilisateurs.Columns.Add("Nom", "Nom");
                dataGridViewUtilisateurs.Columns.Add("Prenom", "Prénom");
                dataGridViewUtilisateurs.Columns.Add("Email", "Email");
                dataGridViewUtilisateurs.Columns.Add("Role", "Rôle");
                dataGridViewUtilisateurs.Columns.Add("Date", "Inscription");

                // Design des colonnes
                dataGridViewUtilisateurs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 24, 16);
                dataGridViewUtilisateurs.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridViewUtilisateurs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                dataGridViewUtilisateurs.EnableHeadersVisualStyles = false;
                dataGridViewUtilisateurs.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
                dataGridViewUtilisateurs.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 235, 205);
                dataGridViewUtilisateurs.DefaultCellStyle.SelectionForeColor = Color.FromArgb(62, 39, 35);
                dataGridViewUtilisateurs.BackgroundColor = Color.White;
                dataGridViewUtilisateurs.BorderStyle = BorderStyle.None;
                dataGridViewUtilisateurs.RowHeadersVisible = false;
                dataGridViewUtilisateurs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                using var connection = Database.GetConnection();
                connection.Open();

                string query = "SELECT Id, FirstName, LastName, Email, Role, CreatedAt FROM Users ORDER BY Id";
                using var cmd = new SqliteCommand(query, connection);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string id = reader["Id"].ToString();
                    string nom = reader["LastName"].ToString();
                    string prenom = reader["FirstName"].ToString();
                    string email = reader["Email"].ToString();
                    string role = reader["Role"].ToString() == "Admin" ? "👑 Admin" : "Client";
                    string date = reader["CreatedAt"].ToString();

                    dataGridViewUtilisateurs.Rows.Add(id, nom, prenom, email, role, date);
                }

                if (dataGridViewUtilisateurs.Rows.Count == 0)
                {
                    dataGridViewUtilisateurs.Rows.Add("", "(aucun utilisateur)", "", "", "", "");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur  tableau : " + ex.Message, "Erreur");
            }
        }

        // =============================================
        // BOUTON REFRESH
        // =============================================
        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            ChargerDashboard();
            MessageBox.Show("✅ Données actualisées !", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

}
