
using MySqlConnector;
using SchoolManagement.Api.Data;
using SchoolManagement.Api.Models;

namespace SchoolManagement.Api.Services
{
    public class AuthService
    {
        private readonly DatabaseConnection _database;

        public AuthService(DatabaseConnection database)
        {
            _database = database;
        }

        public async Task<(bool Success, string Message)> RegisterAsync(
            RegisterRequest request)
        {
            string username = request.Username.Trim();

            // Validate user type
            string[] allowedTypes = { "Admin", "Teacher", "Student" };

            if (!allowedTypes.Contains(request.UserType))
            {
                return (false, "Invalid user type.");
            }

            await using var connection = _database.GetConnection();

            await connection.OpenAsync();

            // Check whether username already exists
            string checkQuery =
                "SELECT COUNT(*) FROM users WHERE username = @Username";

            await using var checkCommand =
                new MySqlCommand(checkQuery, connection);

            checkCommand.Parameters.AddWithValue(
                "@Username", username);

            int userCount = Convert.ToInt32(
                await checkCommand.ExecuteScalarAsync());

            if (userCount > 0)
            {
                return (false, "Username already exists.");
            }

            // Hash the password
            string passwordHash =
                BCrypt.Net.BCrypt.HashPassword(request.Password);

            // Insert user into database
            string insertQuery = @"
                INSERT INTO users
                (username, password_hash, user_type)
                VALUES
                (@Username, @PasswordHash, @UserType)";

            await using var insertCommand =
                new MySqlCommand(insertQuery, connection);

            insertCommand.Parameters.AddWithValue(
                "@Username", username);

            insertCommand.Parameters.AddWithValue(
                "@PasswordHash", passwordHash);

            insertCommand.Parameters.AddWithValue(
                "@UserType", request.UserType);

            await insertCommand.ExecuteNonQueryAsync();

            return (true, "User registered successfully.");
        }
    }
}
