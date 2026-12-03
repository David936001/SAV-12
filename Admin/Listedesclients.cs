using System;
using System.Data;
using Microsoft.Data.Sqlite;
using VeloShop.Data;
using System.Windows.Forms;
using System.Drawing;

namespace VeloShop.Admin
{
    public partial class Listedesclients : Form
    {
        public Listedesclients()
        {
            InitializeComponent();
            ChargerTousLesClients();
        }

        private void ChargerTousLesClients()
        {
            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                // Requête pour prendre TOUS les utilisateurs qui sont des Clients
                string query = "SELECT Id, LastName, FirstName, Email, Phone, CreatedAt FROM Users WHERE Role = 'Client' ORDER BY Id";

                using var cmd = new SqliteCommand(query, connection);
                using var reader = cmd.ExecuteReader();

                // On vide le tableau avant de le remplir
                dataGridViewClients.Rows.Clear();
                dataGridViewClients.Columns.Clear();

                // Création des colonnes du tableau
                dataGridViewClients.Columns.Add("Id", "ID");
                dataGridViewClients.Columns.Add("Nom", "Nom");
                dataGridViewClients.Columns.Add("Prenom", "Prénom");
                dataGridViewClients.Columns.Add("Email", "Email");
                dataGridViewClients.Columns.Add("Telephone", "Téléphone");
                dataGridViewClients.Columns.Add("Date", "Date d'inscription");

                // Remplissage des lignes
                while (reader.Read())
                {
                    string id = reader["Id"].ToString();
                    string nom = reader["LastName"].ToString();
                    string prenom = reader["FirstName"].ToString();
                    string email = reader["Email"].ToString();
                    string tel = reader["Phone"] != DBNull.Value ? reader["Phone"].ToString() : "-";
                    string date = reader["CreatedAt"].ToString();
                    
                    dataGridViewClients.Rows.Add(id, nom, prenom, email, tel, date);
                }

                // 🎨 Design du tableau (Optionnel mais rendu pro)
                dataGridViewClients.BackgroundColor = Color.White;
                dataGridViewClients.BorderStyle = BorderStyle.None;
                dataGridViewClients.RowHeadersVisible = false;
                dataGridViewClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridViewClients.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 24, 16);
                dataGridViewClients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridViewClients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                dataGridViewClients.EnableHeadersVisualStyles = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur de chargement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Bouton Retour
        private void buttonRetour_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}