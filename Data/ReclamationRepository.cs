using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using VeloShop.Models;

namespace VeloShop.Data
{
    public static class ReclamationRepository
    {
        // =============================================
        // 1. CRÉER UNE RÉCLAMATION (depuis le formulaire client)
        // =============================================
        public static void Create(Reclamation r)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            // Génération automatique du numéro de ticket (SAV-0001, SAV-0002...)
            if (string.IsNullOrEmpty(r.NumeroTicket))
            {
                string countQuery = "SELECT COUNT(*) FROM Reclamations";
                using var countCmd = new SqliteCommand(countQuery, connection);
                long count = (long)countCmd.ExecuteScalar();
                r.NumeroTicket = $"SAV-{(count + 1):D4}";
            }

            string query = @"
                INSERT INTO Reclamations (Nom, Email, Telephone, Type, Produit, Description, Statut, Priorite, Date, NumeroTicket)
                VALUES (@nom, @email, @tel, @type, @produit, @desc, @statut, @priorite, @date, @ticket);
            ";

            using var cmd = new SqliteCommand(query, connection);
            cmd.Parameters.AddWithValue("@nom", r.Nom);
            cmd.Parameters.AddWithValue("@email", r.Email);
            cmd.Parameters.AddWithValue("@tel", string.IsNullOrEmpty(r.Telephone) ? DBNull.Value : r.Telephone);
            cmd.Parameters.AddWithValue("@type", r.Type);
            cmd.Parameters.AddWithValue("@produit", r.Produit);
            cmd.Parameters.AddWithValue("@desc", r.Description);
            cmd.Parameters.AddWithValue("@statut", r.Statut);
            cmd.Parameters.AddWithValue("@priorite", r.Priorite);
            cmd.Parameters.AddWithValue("@date", r.Date.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@ticket", r.NumeroTicket);

            cmd.ExecuteNonQuery();
        }

        // =============================================
        // 2. RÉCUPÉRER TOUTES LES RÉCLAMATIONS (pour l'Admin)
        // =============================================
        public static List<Reclamation> GetAll()
        {
            var reclamations = new List<Reclamation>();

            using var connection = Database.GetConnection();
            connection.Open();

            string query = "SELECT * FROM Reclamations ORDER BY Date DESC";
            using var cmd = new SqliteCommand(query, connection);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                reclamations.Add(new Reclamation
                {
                    Id = reader.GetInt32(0),
                    Nom = reader.GetString(1),
                    Email = reader.GetString(2),
                    Telephone = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Type = reader.GetString(4),
                    Produit = reader.GetString(5),
                    Description = reader.GetString(6),
                    Statut = reader.GetString(7),
                    Priorite = reader.GetString(8),
                    Date = DateTime.Parse(reader.GetString(9)),
                    NumeroTicket = reader.GetString(10)
                });
            }

            return reclamations;
        }

        // =============================================
        // 3. METTRE À JOUR LE STATUT D'UNE RÉCLAMATION
        // =============================================
        public static void UpdateStatut(int id, string nouveauStatut)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string query = "UPDATE Reclamations SET Statut = @statut WHERE Id = @id";
            using var cmd = new SqliteCommand(query, connection);
            cmd.Parameters.AddWithValue("@statut", nouveauStatut);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}