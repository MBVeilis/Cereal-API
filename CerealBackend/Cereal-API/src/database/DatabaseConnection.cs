using Npgsql;

namespace Cereal_API.src.database
{
    public class DatabaseConnection(IConfiguration configuration)
    {
        private readonly string _connectionString = configuration.GetConnectionString("CerealDatabase")!;

        public NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        public async Task<bool> TestConnectionAsync()
        {
            await using var connection = CreateConnection();

            await connection.OpenAsync();

            return connection.State == System.Data.ConnectionState.Open;
        }
    }
}
