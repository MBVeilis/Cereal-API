using Cereal_API.src.models;
using Cereal_API.src.parsers;
using Cereal_API.src.repositories.Interfaces;
using Cereal_API.src.services;
using Microsoft.AspNetCore.Hosting;
using Moq;

namespace Cereal_API_Test.Tests;

[TestClass]
public class CerealImportServiceTests
{
    private Mock<ICerealRepository> _repositoryMock = null!;
    private Mock<IWebHostEnvironment> _environmentMock = null!;
    private CerealImportService _importService = null!;

    private string _testDirectory = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        Directory.CreateDirectory(_testDirectory);

        _repositoryMock = new Mock<ICerealRepository>();
        _environmentMock = new Mock<IWebHostEnvironment>();

        _environmentMock
            .Setup(environment => environment.ContentRootPath)
            .Returns(_testDirectory);

        var parser = new CerealParser();

        _importService = new CerealImportService(parser, _repositoryMock.Object, _environmentMock.Object);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }

    [TestMethod]
    public async Task ImportAsync_ShouldImportCereals_WhenCsvFileExists()
    {
        // Arrange
        CreateCsvFile();

        _repositoryMock
            .Setup(repository => repository.ImportIfEmptyAsync(
                It.Is<IEnumerable<Cereal>>(cereals =>
                    cereals.Count() == 1 &&
                    cereals.First().Name == "100% Bran"
                )))
            .ReturnsAsync(1);

        // Act
        var result = await _importService.ImportAsync();

        // Assert
        Assert.AreEqual(1, result);

        _repositoryMock.Verify(
            repository => repository.ImportIfEmptyAsync(
                It.Is<IEnumerable<Cereal>>(cereals => cereals.Count() == 1)
            ),
            Times.Once
        );
    }

    [TestMethod]
    public async Task ImportAsync_ShouldThrowFileNotFoundException_WhenCsvFileIsMissing()
    {
        // Arrange
        // We don't setup a CSV-file.

        // Act & Assert
        await Assert.ThrowsExactlyAsync<FileNotFoundException>(
            () => _importService.ImportAsync()
        );

        _repositoryMock.Verify(
            repository => repository.ImportIfEmptyAsync(
                It.IsAny<IEnumerable<Cereal>>()
            ),
            Times.Never
        );
    }

    [TestMethod]
    public async Task ImportAsync_ShouldThrowInvalidOperationException_WhenCsvIsEmpty()
    {
        // Arrange
        var csvContent =
            "name;mfr;type;calories;protein;fat;sodium;fiber;carbo;sugars;potass;vitamins;shelf;weight;cups;rating";

        File.WriteAllText(
            Path.Combine(_testDirectory, "cereal.csv"),
            csvContent
        );

        // Act & Assert
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => _importService.ImportAsync()
        );

        _repositoryMock.Verify(
            repository => repository.ImportIfEmptyAsync(
                It.IsAny<IEnumerable<Cereal>>()
            ),
            Times.Never
        );
    }

    [TestMethod]
    public async Task ImportAsync_ShouldPropagateException_WhenRepositoryFails()
    {
        // Arrange
        CreateCsvFile();

        _repositoryMock
            .Setup(repository => repository.ImportIfEmptyAsync(
                It.IsAny<IEnumerable<Cereal>>()
            ))
            .ThrowsAsync(new InvalidOperationException("Database error"));

        // Act & Assert
        var exception = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => _importService.ImportAsync()
        );

        Assert.AreEqual("Database error", exception.Message);
    }

    private void CreateCsvFile()
    {
        var csvContent =
            "name;mfr;type;calories;protein;fat;sodium;fiber;carbo;sugars;potass;vitamins;shelf;weight;cups;rating\n" +
            "100% Bran;N;C;70;4;1;130;10;5;6;280;25;3;1;0.33;68.4";

        File.WriteAllText(
            Path.Combine(_testDirectory, "cereal.csv"),
            csvContent
        );
    }
}