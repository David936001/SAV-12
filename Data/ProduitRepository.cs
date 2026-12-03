using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using VeloShop.Models;

namespace VeloShop.Data
{
    public static class ProduitRepository
    {
        public static List<Article> GetAll()
        {
            var produits = new List<Article>();

            using var connection = Database.GetConnection();
            connection.Open();

            string query = "SELECT Id, Name, Description, Price, Stock, Category, ImageUrl, Discount FROM Produits ORDER BY Id";

            using var cmd = new SqliteCommand(query, connection);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                produits.Add(new Article
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Price = (decimal)reader.GetDouble(3),
                    Stock = reader.GetInt32(4),
                    Category = reader.GetString(5),
                    ImageUrl = reader.IsDBNull(6) ? "" : reader.GetString(6),
                    Discount = reader.IsDBNull(7) ? (decimal?)null : (decimal)reader.GetDouble(7)
                });
            }

            return produits;
        }
    }
}