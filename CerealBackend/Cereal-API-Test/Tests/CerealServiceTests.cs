using Cereal_API.src.models;
using Cereal_API.src.repositories.Interfaces;
using Cereal_API.src.services;
using Moq;

namespace Cereal_API_Test.Tests;

[TestClass]
public class CerealServiceTests
{
    private Mock<ICerealRepository> _repositoryMock = null!;
    private CerealService _cerealService = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _repositoryMock = new Mock<ICerealRepository>();
        _cerealService = new CerealService(_repositoryMock.Object);
    }

    [TestMethod]
    public async Task GetAllAsync_ShouldReturnCerealsFromRepository()
    {
        // Arrange
        var filter = new CerealFilter();

        var cereals = new List<Cereal>
        {
            new() { Id = 1, Name = "100% Bran" },
            new() { Id = 2, Name = "Cheerios" }
        };

        _repositoryMock
            .Setup(repository => repository.GetAllAsync(filter))
            .ReturnsAsync(cereals);

        // Act
        var result = await _cerealService.GetAllAsync(filter);

        // Assert
        Assert.AreEqual(2, result.Count());
        _repositoryMock.Verify(
            repository => repository.GetAllAsync(filter),
            Times.Once
        );
    }

    [TestMethod]
    public async Task GetByIdAsync_ShouldReturnCerealFromRepository()
    {
        // Arrange
        var cereal = new Cereal { Id = 1, Name = "100% Bran" };

        _repositoryMock
            .Setup(repository => repository.GetByIdAsync(1))
            .ReturnsAsync(cereal);

        // Act
        var result = await _cerealService.GetByIdAsync(1);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("100% Bran", result.Name);

        _repositoryMock.Verify(
            repository => repository.GetByIdAsync(1),
            Times.Once
        );
    }

    [TestMethod]
    public async Task GetByIdAsync_ShouldReturnNull_WhenCerealDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(repository => repository.GetByIdAsync(999))
            .ReturnsAsync((Cereal?)null);

        // Act
        var result = await _cerealService.GetByIdAsync(999);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task CreateAsync_ShouldReturnIdFromRepository()
    {
        // Arrange
        var cereal = new Cereal { Name = "Test Cereal" };

        _repositoryMock
            .Setup(repository => repository.CreateAsync(cereal))
            .ReturnsAsync(78);

        // Act
        var result = await _cerealService.CreateAsync(cereal);

        // Assert
        Assert.AreEqual(78, result);

        _repositoryMock.Verify(
            repository => repository.CreateAsync(cereal),
            Times.Once
        );
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldReturnTrue_WhenUpdateSucceeds()
    {
        // Arrange
        var cereal = new Cereal { Name = "Updated Cereal" };

        _repositoryMock
            .Setup(repository => repository.UpdateAsync(1, cereal))
            .ReturnsAsync(true);

        // Act
        var result = await _cerealService.UpdateAsync(1, cereal);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task UpdateAsync_ShouldReturnFalse_WhenCerealDoesNotExist()
    {
        // Arrange
        var cereal = new Cereal { Name = "Updated Cereal" };

        _repositoryMock
            .Setup(repository => repository.UpdateAsync(999, cereal))
            .ReturnsAsync(false);

        // Act
        var result = await _cerealService.UpdateAsync(999, cereal);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldReturnTrue_WhenDeleteSucceeds()
    {
        // Arrange
        _repositoryMock
            .Setup(repository => repository.DeleteAsync(1))
            .ReturnsAsync(true);

        // Act
        var result = await _cerealService.DeleteAsync(1);

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public async Task DeleteAsync_ShouldReturnFalse_WhenCerealDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(repository => repository.DeleteAsync(999))
            .ReturnsAsync(false);

        // Act
        var result = await _cerealService.DeleteAsync(999);

        // Assert
        Assert.IsFalse(result);
    }
}