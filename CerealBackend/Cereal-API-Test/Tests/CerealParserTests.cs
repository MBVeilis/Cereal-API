using Cereal_API.src.parsers;

namespace Cereal_API_Test.Tests;

[TestClass]
public class CerealParserTests
{
    private readonly CerealParser _parser = new();

    [TestMethod]
    public void Parse_ShouldReturnAll77Cereals()
    {
        // Arrange
        var filePath = GetCsvFilePath();

        // Act
        var result = _parser.Parse(filePath);

        // Assert
        Assert.HasCount(77, result);
    }

    [TestMethod]
    public void Parse_ShouldSkipDataTypeRow()
    {
        // Arrange
        var filePath = GetCsvFilePath();

        // Act
        var result = _parser.Parse(filePath);

        // Assert
        Assert.IsFalse(result.Any(c => c.Name == "String"));
    }

    [TestMethod]
    public void Parse_ShouldConvertCerealPropertiesCorrectly()
    {
        // Arrange
        var filePath = GetCsvFilePath();

        // Act
        var result = _parser.Parse(filePath);
        var cereal = result.First();

        // Assert
        Assert.AreEqual("100% Bran", cereal.Name);
        Assert.AreEqual("N", cereal.Mfr);
        Assert.AreEqual("C", cereal.Type);
        Assert.AreEqual(70, cereal.Calories);
        Assert.AreEqual(4, cereal.Protein);
        Assert.AreEqual(1, cereal.Fat);
    }

    private static string GetCsvFilePath()
    {
        return Path.Combine(AppContext.BaseDirectory, "cereal.csv");
    }
}