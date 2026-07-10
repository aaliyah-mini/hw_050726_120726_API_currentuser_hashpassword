using MyCinemaAPI.Models;
using Npgsql;
using System.Threading.Tasks;

namespace MyCinemaAPI.Database
{
    public static class UserData
    {
        //private static readonly string ConnectionString =
        //    "Host=46.191.235.28;Port=5432;Username=postgres;Password=1111;Database=webfilm";

        
        private static readonly string ConnectionString =
            "Host=localhost;Port=5432;Username=postgres;Password=1234;Database=webfilm";

        // получение пользователя по логину
        public static async Task<User> GetUserByLoginAsync(string login)
        {
            const string sql = "SELECT * FROM \"Users\" WHERE \"Login\" = @login;";

            await using (var connection = new NpgsqlConnection(ConnectionString))
            await using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@login", login);
                await connection.OpenAsync();

                await using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new User
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Login = reader.GetString(reader.GetOrdinal("Login")),
                            Email = reader.GetString(reader.GetOrdinal("Email")),
                            PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                            Role = reader.GetString(reader.GetOrdinal("Role")),
                            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                            LastLogin = reader.IsDBNull(reader.GetOrdinal("LastLogin"))
                                ? null
                                : reader.GetDateTime(reader.GetOrdinal("LastLogin")),
                            isAsctive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                        };
                    }
                }
            }

            return null;
        }

        // обновление LastLogin
        public static async Task UpdateLastLoginAsync(int userId)
        {
            const string sql = "UPDATE \"Users\" SET \"LastLogin\" = @lastLogin WHERE \"Id\" = @userId;";

            await using (var connection = new NpgsqlConnection(ConnectionString))
            await using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@lastLogin", DateTime.Now);
                command.Parameters.AddWithValue("@userId", userId);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
        }

        // создание нового пользователя
        public static async Task<int> CreateUserAsync(User user)
        {
            const string sql = @"
                INSERT INTO ""Users"" (""Login"", ""Email"", ""PasswordHash"", ""Role"", ""CreatedAt"", ""IsActive"") 
                VALUES (@login, @email, @passwordHash, @role, @createdAt, @isActive)
                RETURNING ""Id"";";

            await using (var connection = new NpgsqlConnection(ConnectionString))
            await using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@login", user.Login);
                command.Parameters.AddWithValue("@email", user.Email);
                command.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
                command.Parameters.AddWithValue("@role", user.Role ?? "user");
                command.Parameters.AddWithValue("@createdAt", DateTime.Now);
                command.Parameters.AddWithValue("@isActive", true);

                await connection.OpenAsync();

                var newId = await command.ExecuteScalarAsync();

                return Convert.ToInt32(newId);
            }
        }



    }
}

