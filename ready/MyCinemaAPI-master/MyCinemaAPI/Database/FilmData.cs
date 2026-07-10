using MyCinemaAPI.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyCinemaAPI.Database
{
    public static class FilmData
    {
        //private static readonly string ConnectionString =
        //    "Host=46.191.235.28;Port=5432;Username=postgres;Password=1111;Database=webfilm";

        private static readonly string ConnectionString =
            "Host=localhost;Port=5432;Username=postgres;Password=1234;Database=webfilm";

        // Получить все фильмы
        public static async Task<List<Film>> GetAllFilmsAsync()
        {
            var films = new List<Film>();
            const string sql = "SELECT * FROM \"Films\";";

            await using (var connection = new NpgsqlConnection(ConnectionString))
            await using (var command = new NpgsqlCommand(sql, connection))
            {
                await connection.OpenAsync();
                await using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        films.Add(new Film
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")), // было id 
                            Title = reader.GetString(reader.GetOrdinal("Title")),  // было title
                            Description = reader.GetString(reader.GetOrdinal("Description")),  // было description
                            PhotoPath = reader.GetString(reader.GetOrdinal("PhotoPath")),  // было photopath
                            Year = reader.GetInt32(reader.GetOrdinal("Year"))  // было year
                        });
                    }
                }
            }

            return films;
        }

        // Получить фильм по ID
        public static async Task<Film> GetFilm(int id)
        {
            Film film = null;
            const string sql = "SELECT * FROM \"Films\" WHERE \"Id\" = @id;"; // было id 

            await using (var connection = new NpgsqlConnection(ConnectionString))
            await using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                await connection.OpenAsync();
                await using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        film = new Film
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")), // было id 
                            Title = reader.GetString(reader.GetOrdinal("Title")), // было title
                            Description = reader.GetString(reader.GetOrdinal("Description")), // было description
                            PhotoPath = reader.GetString(reader.GetOrdinal("PhotoPath")), // было photopath
                            Year = reader.GetInt32(reader.GetOrdinal("Year")) // было year
                        };
                    }
                }
            }

            return film;
        }

        // Добавить новый фильм
        public static async Task<int> AddFilmAsync(Film film)
        {
            //// было 
            //const string sql = @"
            //    INSERT INTO ""Films"" (title, description, photopath, year)
            //    VALUES (@title, @desc, @photo, @year)
            //    RETURNING Id;";

            const string sql = @"
                INSERT INTO ""Films"" (""Title"", ""Description"", ""PhotoPath"", ""Year"") 
                VALUES (@title, @desc, @photo, @year)
                RETURNING ""Id"";";

            await using (var connection = new NpgsqlConnection(ConnectionString))
            await using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@title", film.Title);
                command.Parameters.AddWithValue("@desc", film.Description ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@photo", film.PhotoPath ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@year", film.Year);

                await connection.OpenAsync();
                var newId = await command.ExecuteScalarAsync();

                return Convert.ToInt32(newId);
            }
        }

        // Удалить фильм по ID
        public static async Task<bool> DeleteFilmAsync(int id)
        {
            const string sql = "DELETE FROM \"Films\" WHERE \"Id\" = @id;"; // было id

            await using (var connection = new NpgsqlConnection(ConnectionString))
            await using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);

                await connection.OpenAsync();
                int rowsAffected = await command.ExecuteNonQueryAsync();

                return rowsAffected > 0;
            }
        }

        //Редактировать фильм по ID 
        public static async Task<bool> UpdateFilmAsync(int id , Film film)
        {
            //// было
            //const string sql = "UPDATE \"Films\" " +
            //    "SET title = @title , description = @description , photopath = @photopath , year = @year " +
            //    "WHERE id = @id;";

            const string sql = "UPDATE \"Films\" " +
                "SET \"Title\" = @title, \"Description\" = @description, \"PhotoPath\" = @photopath, \"Year\" = @year " + 
                "WHERE \"Id\" = @id;";

            await using (var connection = new NpgsqlConnection(ConnectionString))
            await using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id); // мспользую id из параметра // было film.Id
                command.Parameters.AddWithValue("@title", film.Title);
                command.Parameters.AddWithValue("@description", film.Description);
                command.Parameters.AddWithValue("@photopath", film.PhotoPath);
                command.Parameters.AddWithValue("@year", film.Year);

                await connection.OpenAsync();
                int rowsAffected = await command.ExecuteNonQueryAsync();

                return rowsAffected > 0;
            }
        }
    }
}