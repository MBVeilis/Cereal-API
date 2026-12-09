using Cereal_API.src.models;

namespace Cereal_API.src.services.Interfaces;
public interface ICerealService
{
    Task <IEnumerable<Cereal>> GetAllAsync(CerealFilter filter);
    Task<Cereal?> GetByIdAsync(int id);
    Task<int> CreateAsync(Cereal cereal);
    Task<bool> UpdateAsync(int id, Cereal cereal);
    Task<bool> DeleteAsync(int id);
}