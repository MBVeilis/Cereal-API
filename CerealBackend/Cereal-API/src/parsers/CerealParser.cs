using System.Globalization;
using CsvHelper;
using Cereal_API.src.models;

namespace Cereal_API.src.parsers
{
    public class CerealParser
    {
        public List<Cereal> Parse(string filePath)
        {
            var options = new CsvReaderOptions
            {
                Separator = ';',
                HasHeader = true,
                FormatProvider = CultureInfo.InvariantCulture,

                // Skip the row containing data types.
                ShouldSkipRecord = row => row.GetString(0) == "String"
            };

            using var csv = CsvReader.FromFile(filePath, options);

            // Parse the remaining rows into Cereal objects.
            return csv.GetRecords<Cereal>().ToList();
        }
    }
}