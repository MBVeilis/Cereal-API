using Cereal_API.src.models;

namespace Cereal_API.src.repositories.Interfaces
{
    public interface ICerealRepository
    {
        Task<IEnumerable<Cereal>> GetAllAsync(CerealFilter filter);
        Task<Cereal?> GetByIdAsync(int id);
        Task<int> CreateAsync(Cereal cereal);
        Task<bool> UpdateAsync(int id, Cereal cereal);
        Task<bool> DeleteAsync(int id);
        Task<int> ImportIfEmptyAsync(IEnumerable<Cereal> cereals);
    }
}
