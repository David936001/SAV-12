using Microsoft.Data.Sqlite;
using VeloShop.Data;
using VeloShop.Models;
using System;

namespace VeloShop.Services
{
    public class UserService
    {
        public bool Register(
            string firstName,
            string lastName,
            string email,
            string password,
            string phone = "")
        {
            using var connection = Database.GetConnection();
            connection.Open();

            string passwordHash = PasswordHasher.HashPassword(password);

            string query = @"
                INSERT INTO Users
                (
                    FirstName,
                    LastName,
                    Email,
                    PasswordHash,
                    Phone,
                    Role,
                    CreatedAt
                )
                VALUES
                (
                    @FirstName,
                    @LastName,
                    @Email,
                    @PasswordHash,
                    @Phone,
                    'Client',
                    @CreatedAt
                );
            ";

            using var command = new SqliteCommand(query, connection);

            command.Parameters.AddWithValue("@FirstName", firstName);
            command.Parameters.AddWithValue("@LastName", lastName);
            command.Parameters.AddWithValue("@Email", email);
            command.Parameters.AddWithValue("@PasswordHash", passwordHash);
            command.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(phone) ? DBNull.Value : phone);
            command.Parameters.AddWithValue("@CreatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            try
            {
                command.ExecuteNonQuery();
                return true;
            }
            catch (SqliteException)
            {
                return false;
            }
        }

        public User? Login(string email, string password)
        {
            using var connection = Database.GetConnection();
            connection.Open();

            // J'ai ajouté Phone dans la requête SELECT
            string query = @"
                SELECT
                    Id,         -- index 0
                    FirstName,  -- index 1
                    LastName,   -- index 2
                    Email,      -- index 3
                    PasswordHash, -- index 4
                    Phone,      -- index 5
                    Role,       -- index 6
                    CreatedAt   -- index 7
                FROM Users
                WHERE Email = @Email;
            ";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@Email", email);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            string storedHash = reader.GetString(4);

            bool valid = PasswordHasher.VerifyPassword(password, storedHash);

            if (!valid)
            {
                return null;
            }

            // Lecture sécurisée avec les bons index
            return new User
            {
                Id = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Email = reader.GetString(3),
                PasswordHash = reader.GetString(4),
                Phone = reader.IsDBNull(5) ? "" : reader.GetString(5), // index 5
                Role = reader.GetString(6).Trim(), // <-- Ajoute .Trim() ici                          // index 6
                CreatedAt = DateTime.Parse(reader.GetString(7))        // index 7
            };
        }
    }
}