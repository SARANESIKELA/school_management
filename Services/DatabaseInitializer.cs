
using MySqlConnector;
using SchoolManagement.Api.Data;

namespace SchoolManagement.Api.Services
{
    public class DatabaseInitializer
    {
        private readonly DatabaseConnection _database;
        private readonly ILogger<DatabaseInitializer> _logger;

        public DatabaseInitializer(
            DatabaseConnection database,
            ILogger<DatabaseInitializer> logger)
        {
            _database = database;
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            try
            {
                await using var connection = _database.GetConnection();
                await connection.OpenAsync();

                _logger.LogInformation("Creating database schema...");

                string createUsersTable = @"
                    CREATE TABLE IF NOT EXISTS users (
                        id INT AUTO_INCREMENT PRIMARY KEY,
                        username VARCHAR(100) NOT NULL UNIQUE,
                        password_hash VARCHAR(255) NOT NULL,
                        user_type ENUM('Admin', 'Teacher', 'Student') NOT NULL,
                        created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                        INDEX idx_username (username),
                        INDEX idx_user_type (user_type)
                    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
                ";

                await using var command = new MySqlCommand(createUsersTable, connection);
                await command.ExecuteNonQueryAsync();

                _logger.LogInformation("Database schema initialized successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize database schema.");
                throw;
            }
        }
    }
}
