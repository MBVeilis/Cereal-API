using Cereal_API.src.database;
using Cereal_API.src.models;
using Cereal_API.src.repositories.Interfaces;

namespace Cereal_API.src.repositories
{
    public class CerealRepository(DatabaseConnection database) : ICerealRepository
    {
        public async Task<IEnumerable<Cereal>> GetAllAsync()
        {
            await using var connection = database.CreateConnection();
            await connection.OpenAsync();

            const string sql = "SELECT * FROM cereals";

            // SQL-query and mapping for Cereal-models.
            // Implement here.

            throw new NotImplementedException();
        }

        public async Task<Cereal?> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<int> CreateAsync(Cereal cereal)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateAsync(int id, Cereal cereal)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
