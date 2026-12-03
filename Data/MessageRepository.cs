using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using Message = VeloShop.Models.Message;
namespace VeloShop.Data
{
    public static class MessageRepository
    {
        // =============================================
        // 1. ENVOYER UN MESSAGE
        // =============================================
        public static void Send(Message message)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO Messages (ExpediteurId, DestinataireId, Contenu, DateEnvoi, Lu)
                VALUES (@exp, @dest, @contenu, @date, 0);
            ";

            using var cmd = new SqliteCommand(query, connection);
            cmd.Parameters.AddWithValue("@exp", message.ExpediteurId);
            cmd.Parameters.AddWithValue("@dest", message.DestinataireId);
            cmd.Parameters.AddWithValue("@contenu", message.Contenu);
            cmd.Parameters.AddWithValue("@date", message.DateEnvoi.ToString("yyyy-MM-dd HH:mm:ss"));

            cmd.ExecuteNonQuery();
        }

        // =============================================
        // 2. RÉCUPÉRER LA CONVERSATION ENTRE 2 UTILISATEURS
        // =============================================
        public static List<Message> GetConversation(int userId1, int userId2)
        {
            var messages = new List<Message>();

            using var connection = Database.GetConnection();
            connection.Open();

            string query = @"
                SELECT m.Id, m.ExpediteurId, m.DestinataireId, m.Contenu, m.DateEnvoi, m.Lu, u.FirstName
                FROM Messages m
                JOIN Users u ON u.Id = m.ExpediteurId
                WHERE (m.ExpediteurId = @u1 AND m.DestinataireId = @u2)
                   OR (m.ExpediteurId = @u2 AND m.DestinataireId = @u1)
                ORDER BY m.DateEnvoi ASC
            ";

            using var cmd = new SqliteCommand(query, connection);
            cmd.Parameters.AddWithValue("@u1", userId1);
            cmd.Parameters.AddWithValue("@u2", userId2);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                messages.Add(new Message
                {
                    Id = reader.GetInt32(0),
                    ExpediteurId = reader.GetInt32(1),
                    DestinataireId = reader.GetInt32(2),
                    Contenu = reader.GetString(3),
                    DateEnvoi = DateTime.Parse(reader.GetString(4)),
                    Lu = reader.GetInt32(5) == 1,
                    NomExpediteur = reader.GetString(6)
                });
            }

            return messages;
        }

        // =============================================
        // 3. MARQUER COMME LU
        // =============================================
        public static void MarkAsRead(int destinataireId, int expediteurId)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string query = @"
                UPDATE Messages 
                SET Lu = 1 
                WHERE DestinataireId = @dest AND ExpediteurId = @exp AND Lu = 0
            ";

            using var cmd = new SqliteCommand(query, connection);
            cmd.Parameters.AddWithValue("@dest", destinataireId);
            cmd.Parameters.AddWithValue("@exp", expediteurId);
            cmd.ExecuteNonQuery();
        }
    }
}