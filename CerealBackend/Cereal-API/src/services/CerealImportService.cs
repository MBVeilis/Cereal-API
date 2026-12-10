using Cereal_API.src.parsers;
using Cereal_API.src.repositories.Interfaces;
using Cereal_API.src.services.Interfaces;

namespace Cereal_API.src.services;

public class CerealImportService(CerealParser parser, ICerealRepository repository, IWebHostEnvironment environment) : ICerealImportService
{
    public async Task<int> ImportAsync()
    {
        var filePath = Path.Combine(environment.ContentRootPath, "cereal.csv");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("The cereal.csv file could not be found.", filePath);
        }

        var cereals = parser.Parse(filePath);

        if (cereals.Count == 0)
        {
            throw new InvalidOperationException("The CSV file does not contain any cereals.");
        }

        return await repository.ImportIfEmptyAsync(cereals);
    }
}