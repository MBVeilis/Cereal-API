using Cereal_API.src.models;
using Cereal_API.src.services.Interfaces;

using Cereal_API.src.models;
using Cereal_API.src.services.Interfaces;
using Cereal_API.src.repositories.Interfaces;

namespace Cereal_API.src.services;
public class CerealService(ICerealRepository repository) : ICerealService
{
    public Task<IEnumerable<Cereal>> GetAllAsync(CerealFilter filter)
    {
        return repository.GetAllAsync(filter);
    }

    public Task<Cereal?> GetByIdAsync(int id)
    {
        return repository.GetByIdAsync(id);
    }
    public Task<int> CreateAsync(Cereal cereal)
    {
        return repository.CreateAsync(cereal);
    }

    public Task<bool> UpdateAsync(int id, Cereal cereal)
    {
        return repository.UpdateAsync(id, cereal);
    }
    public Task<bool> DeleteAsync(int id)
    {
        return repository.DeleteAsync(id);
    }
}