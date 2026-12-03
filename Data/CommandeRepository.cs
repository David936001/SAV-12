using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using VeloShop.Models;

namespace VeloShop.Data
{
    public static class CommandeRepository
    {
        // =============================================
        // 1. CRÉER UNE COMMANDE (avec ses lignes)
        // =============================================
        public static int Create(Commande commande, List<LigneCommande> lignes)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            // A. Insérer la commande principale
            string insertCmd = @"
                INSERT INTO Commandes (ClientId, DateCommande, Total, Statut, ModePaiement, ModeLivraison, CodePromo)
                VALUES (@clientId, @date, @total, @statut, @paiement, @livraison, @codePromo);
                SELECT last_insert_rowid();
            ";

            using var cmd = new SqliteCommand(insertCmd, connection);
            cmd.Parameters.AddWithValue("@clientId", commande.ClientId);
            cmd.Parameters.AddWithValue("@date", commande.DateCommande.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@total", commande.Total);
            cmd.Parameters.AddWithValue("@statut", commande.Statut);
            cmd.Parameters.AddWithValue("@paiement", commande.ModePaiement);
            cmd.Parameters.AddWithValue("@livraison", commande.ModeLivraison);
            cmd.Parameters.AddWithValue("@codePromo", string.IsNullOrEmpty(commande.CodePromo) ? DBNull.Value : commande.CodePromo);

            int commandeId = Convert.ToInt32(cmd.ExecuteScalar());

            // B. Insérer les lignes de commande
            string insertLigne = @"
                INSERT INTO LignesCommande (CommandeId, ProduitId, Quantite, PrixUnitaire)
                VALUES (@commandeId, @produitId, @quantite, @prix);
            ";

            foreach (var ligne in lignes)
            {
                using var cmdLigne = new SqliteCommand(insertLigne, connection);
                cmdLigne.Parameters.AddWithValue("@commandeId", commandeId);
                cmdLigne.Parameters.AddWithValue("@produitId", ligne.ProduitId);
                cmdLigne.Parameters.AddWithValue("@quantite", ligne.Quantite);
                cmdLigne.Parameters.AddWithValue("@prix", ligne.PrixUnitaire);
                cmdLigne.ExecuteNonQuery();
            }

            return commandeId;
        }

        // =============================================
        // 2. RÉCUPÉRER TOUTES LES COMMANDES
        // =============================================
        public static List<Commande> GetAll()
        {
            var commandes = new List<Commande>();

            using var connection = Database.GetConnection();
            connection.Open();

            string query = "SELECT * FROM Commandes ORDER BY DateCommande DESC";
            using var cmd = new SqliteCommand(query, connection);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                commandes.Add(new Commande
                {
                    Id = reader.GetInt32(0),
                    ClientId = reader.GetInt32(1),
                    DateCommande = DateTime.Parse(reader.GetString(2)),
                    Total = (decimal)reader.GetDouble(3),
                    Statut = reader.GetString(4),
                    ModePaiement = reader.GetString(5),
                    ModeLivraison = reader.GetString(6),
                    CodePromo = reader.IsDBNull(7) ? "" : reader.GetString(7)
                });
            }

            return commandes;
        }

        // =============================================
        // 3. RÉCUPÉRER LES LIGNES D'UNE COMMANDE
        // =============================================
        public static List<LigneCommande> GetLignes(int commandeId)
        {
            var lignes = new List<LigneCommande>();

            using var connection = Database.GetConnection();
            connection.Open();

            string query = @"
                SELECT lc.Id, lc.CommandeId, lc.ProduitId, lc.Quantite, lc.PrixUnitaire, 
                       p.Name, p.ImageUrl
                FROM LignesCommande lc
                JOIN Produits p ON p.Id = lc.ProduitId
                WHERE lc.CommandeId = @commandeId
            ";

            using var cmd = new SqliteCommand(query, connection);
            cmd.Parameters.AddWithValue("@commandeId", commandeId);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lignes.Add(new LigneCommande
                {
                    Id = reader.GetInt32(0),
                    CommandeId = reader.GetInt32(1),
                    ProduitId = reader.GetInt32(2),
                    Quantite = reader.GetInt32(3),
                    PrixUnitaire = (decimal)reader.GetDouble(4),
                    NomProduit = reader.GetString(5),
                    ImageUrl = reader.IsDBNull(6) ? "" : reader.GetString(6)
                });
            }

            return lignes;
        }

        // =============================================
        // 4. METTRE À JOUR LE STATUT D'UNE COMMANDE
        // =============================================
        public static void UpdateStatut(int commandeId, string nouveauStatut)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string query = "UPDATE Commandes SET Statut = @statut WHERE Id = @id";
            using var cmd = new SqliteCommand(query, connection);
            cmd.Parameters.AddWithValue("@statut", nouveauStatut);
            cmd.Parameters.AddWithValue("@id", commandeId);
            cmd.ExecuteNonQuery();
        }
    }
}