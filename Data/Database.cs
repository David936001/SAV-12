using Microsoft.Data.Sqlite;

namespace VeloShop.Data
{
    public static class Database
    {
        private static readonly string ConnectionString = "Data Source=veloshop.db";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        public static void Initialize()
        {
            using var connection = GetConnection();
            connection.Open();

            // 1. Table Users
            string usersQuery = @"
                CREATE TABLE IF NOT EXISTS Users
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    Email TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    Phone TEXT,
                    Role TEXT NOT NULL DEFAULT 'Client',
                    CreatedAt TEXT NOT NULL
                );
            ";

            // 2. Table Produits
            string produitsQuery = @"
                CREATE TABLE IF NOT EXISTS Produits
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Description TEXT,
                    Price REAL NOT NULL,
                    Stock INTEGER NOT NULL DEFAULT 0,
                    Category TEXT NOT NULL,
                    ImageUrl TEXT,
                    Discount REAL
                );
            ";

            // 3. Table Commandes
            string commandesQuery = @"
                CREATE TABLE IF NOT EXISTS Commandes
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ClientId INTEGER NOT NULL,
                    DateCommande TEXT NOT NULL,
                    Total REAL NOT NULL,
                    Statut TEXT NOT NULL DEFAULT 'En attente',
                    ModePaiement TEXT NOT NULL,
                    ModeLivraison TEXT NOT NULL,
                    CodePromo TEXT,
                    FOREIGN KEY (ClientId) REFERENCES Users(Id)
                );
            ";

            // 4. Table LignesCommande
            string lignesQuery = @"
                CREATE TABLE IF NOT EXISTS LignesCommande
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    CommandeId INTEGER NOT NULL,
                    ProduitId INTEGER NOT NULL,
                    Quantite INTEGER NOT NULL,
                    PrixUnitaire REAL NOT NULL,
                    FOREIGN KEY (CommandeId) REFERENCES Commandes(Id) ON DELETE CASCADE,
                    FOREIGN KEY (ProduitId) REFERENCES Produits(Id)
                );
            ";

            // 5. Table Reclamations
            string reclamationsQuery = @"
                CREATE TABLE IF NOT EXISTS Reclamations
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nom TEXT NOT NULL,
                    Email TEXT NOT NULL,
                    Telephone TEXT,
                    Type TEXT NOT NULL,
                    Produit TEXT NOT NULL,
                    Description TEXT NOT NULL,
                    Statut TEXT NOT NULL DEFAULT 'En attente',
                    Priorite TEXT NOT NULL DEFAULT 'Normale',
                    Date TEXT NOT NULL,
                    NumeroTicket TEXT NOT NULL UNIQUE
                );
            ";

            // 6. Table Messages
            string messagesQuery = @"
                CREATE TABLE IF NOT EXISTS Messages
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    ExpediteurId INTEGER NOT NULL,
                    DestinataireId INTEGER NOT NULL,
                    Contenu TEXT NOT NULL,
                    DateEnvoi TEXT NOT NULL,
                    Lu INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (ExpediteurId) REFERENCES Users(Id),
                    FOREIGN KEY (DestinataireId) REFERENCES Users(Id)
                );
            ";

            // Exécution des requêtes de création
            using (var cmd = new SqliteCommand(usersQuery, connection))
                cmd.ExecuteNonQuery();

            using (var cmd = new SqliteCommand(produitsQuery, connection))
                cmd.ExecuteNonQuery();

            using (var cmd = new SqliteCommand(commandesQuery, connection))
                cmd.ExecuteNonQuery();

            using (var cmd = new SqliteCommand(lignesQuery, connection))
                cmd.ExecuteNonQuery();

            using (var cmd = new SqliteCommand(reclamationsQuery, connection))
                cmd.ExecuteNonQuery();

            using (var cmd = new SqliteCommand(messagesQuery, connection))
                cmd.ExecuteNonQuery();

            // 7. Remplir les produits si la table est vide
            SeedProduits(connection);
        }

        private static void SeedProduits(SqliteConnection connection)
        {
            string checkQuery = "SELECT COUNT(*) FROM Produits";
            using var checkCmd = new SqliteCommand(checkQuery, connection);
            long count = (long)checkCmd.ExecuteScalar();

            if (count > 0) return; // Déjà rempli, on ne fait rien

            string insertQuery = @"
                INSERT INTO Produits (Name, Description, Price, Stock, Category, ImageUrl, Discount)
                VALUES
                ('VTT Sport', 'Vélo tout terrain pour les sentiers.', 299.90, 10, 'Vélos', 'VTT2', 20),
                ('Vélo Électrique', 'Vélo électrique pratique pour la ville.', 290.99, 5, 'Vélos', 'Velo_electrique', 15),
                ('Casque pour homme', 'Casque léger et confortable.', 21.90, 50, 'Accessoires', 'casquevelo', 30),
                ('Pompe pour vélo', 'Pompe pratique pour regonfler vos pneus.', 15.90, 30, 'Accessoires', 'pompe2', NULL),
                ('Pneu de vélo', 'Pneu résistant pour une adhérence optimale.', 39.90, 20, 'Accessoires', 'pneue', 10),
                ('Lumière de vélo', 'Lumière LED pour voir et être vu.', 19.90, 40, 'Accessoires', 'lmr', 25);
            ";

            using var cmd = new SqliteCommand(insertQuery, connection);
            cmd.ExecuteNonQuery();
        }
    }
}