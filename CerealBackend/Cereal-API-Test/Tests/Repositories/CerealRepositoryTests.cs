
using Cereal_API.src.models;

namespace Cereal_API_Test.Tests.Repositories;

[TestClass]
[DoNotParallelize]
public class CerealRepositoryTests : RepositoryTestBase
{
    private static Cereal CreateTestCereal(string name)
    {
        return new Cereal
        {
            Name = name,
            Mfr = "K",
            Type = "C",
            Calories = 100,
            Protein = 3,
            Fat = 2,
            Sodium = 150,
            Fiber = 2.5m,
            Carbo = 10m,
            Sugars = 5,
            Potass = 100,
            Vitamins = 25,
            Shelf = 2,
            Weight = 1m,
            Cups = 0.75m,
            Rating = 50m
        };
    }

    [TestMethod]
    public async Task GetAllAsync_ReturnsAllCereals()
    {
        // Arrange
        await Repository.CreateAsync(CreateTestCereal("Test Cereal 1"));
        await Repository.CreateAsync(CreateTestCereal("Test Cereal 2"));

        // Act
        var result = await Repository.GetAllAsync(new CerealFilter());

        // Assert
        Assert.AreEqual(2, result.Count());
        Assert.AreEqual("Test Cereal 1", result.First().Name);
        Assert.AreEqual("Test Cereal 2", result.Skip(1).First().Name);
    }

    [TestMethod]
    public async Task GetAllAsync_ReturnsEmptyList_WhenNoCerealsExist()
    {
        // Arrange
        // Database is already empty from RepositoryTestBase.

        // Act
        var result = await Repository.GetAllAsync(new CerealFilter());

        // Assert
        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public async Task GetByIdAsync_ReturnsCereal_WhenIdExists()
    {
        // Arrange
        var id = await Repository.CreateAsync(
            CreateTestCereal("Test Cereal"));

        // Act
        var result = await Repository.GetByIdAsync(id);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(id, result.Id);
        Assert.AreEqual("Test Cereal", result.Name);
    }

    [TestMethod]
    public async Task GetByIdAsync_ReturnsNull_WhenIdDoesNotExist()
    {
        // Arrange
        // Database is empty.

        // Act
        var result = await Repository.GetByIdAsync(999);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task CreateAsync_InsertsCerealAndReturnsId()
    {
        // Arrange
        var cereal = CreateTestCereal("Created Cereal");

        // Act
        var id = await Repository.CreateAsync(cereal);
        var result = await Repository.GetByIdAsync(id);

        // Assert
        Assert.IsGreaterThan(0, id);
        Assert.IsNotNull(result);
        Assert.AreEqual("Created Cereal", result.Name);
    }

    [TestMethod]
    public async Task UpdateAsync_UpdatesExistingCereal()
    {
        // Arrange
        var id = await Repository.CreateAsync(
            CreateTestCereal("Original Cereal"));

        var updatedCereal = CreateTestCereal("Updated Cereal");

        // Act
        var result = await Repository.UpdateAsync(id, updatedCereal);
        var updated = await Repository.GetByIdAsync(id);

        // Assert
        Assert.IsTrue(result);
        Assert.IsNotNull(updated);
        Assert.AreEqual("Updated Cereal", updated.Name);
    }

    [TestMethod]
    public async Task DeleteAsync_DeletesExistingCereal()
    {
        // Arrange
        var id = await Repository.CreateAsync(
            CreateTestCereal("Cereal To Delete"));

        // Act
        var result = await Repository.DeleteAsync(id);
        var deleted = await Repository.GetByIdAsync(id);

        // Assert
        Assert.IsTrue(result);
        Assert.IsNull(deleted);
    }

    [TestMethod]
    public async Task UpdateAsync_ReturnsFalse_WhenCerealDoesNotExist()
    {
        // Arrange
        var cereal = CreateTestCereal("Non-existing Cereal");

        // Act
        var result = await Repository.UpdateAsync(999, cereal);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task DeleteAsync_ReturnsFalse_WhenCerealDoesNotExist()
    {
        // Arrange
        // Database is empty.

        // Act
        var result = await Repository.DeleteAsync(999);

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public async Task CreateAsync_PersistsAllCerealProperties()
    {
        // Arrange
        var cereal = CreateTestCereal("Complete Cereal");

        // Act
        var id = await Repository.CreateAsync(cereal);
        var result = await Repository.GetByIdAsync(id);

        // Assert
        Assert.IsNotNull(result);

        Assert.AreEqual(cereal.Name, result.Name);
        Assert.AreEqual(cereal.Mfr, result.Mfr);
        Assert.AreEqual(cereal.Type, result.Type);
        Assert.AreEqual(cereal.Calories, result.Calories);
        Assert.AreEqual(cereal.Protein, result.Protein);
        Assert.AreEqual(cereal.Fat, result.Fat);
        Assert.AreEqual(cereal.Sodium, result.Sodium);
        Assert.AreEqual(cereal.Fiber, result.Fiber);
        Assert.AreEqual(cereal.Carbo, result.Carbo);
        Assert.AreEqual(cereal.Sugars, result.Sugars);
        Assert.AreEqual(cereal.Potass, result.Potass);
        Assert.AreEqual(cereal.Vitamins, result.Vitamins);
        Assert.AreEqual(cereal.Shelf, result.Shelf);
        Assert.AreEqual(cereal.Weight, result.Weight);
        Assert.AreEqual(cereal.Cups, result.Cups);
        Assert.AreEqual(cereal.Rating, result.Rating);
    }

    [TestMethod]
    public async Task ImportIfEmptyAsync_ImportsCereals_WhenDatabaseIsEmpty()
    {
        // Arrange
        var cereals = new List<Cereal>
        {
            CreateTestCereal("Imported Cereal 1"),
            CreateTestCereal("Imported Cereal 2"),
            CreateTestCereal("Imported Cereal 3")
        };

        // Act
        var importedCount = await Repository.ImportIfEmptyAsync(cereals);
        var result = await Repository.GetAllAsync(new CerealFilter());

        // Assert
        Assert.AreEqual(3, importedCount);
        Assert.AreEqual(3, result.Count());
    }

    [TestMethod]
    public async Task ImportIfEmptyAsync_ThrowsException_WhenDatabaseContainsData()
    {
        // Arrange
        await Repository.CreateAsync(CreateTestCereal("Existing Cereal"));

        var cereals = new List<Cereal>
        {
            CreateTestCereal("New Cereal")
        };

        // Act & Assert
        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            async () => await Repository.ImportIfEmptyAsync(cereals));
    }

    [TestMethod]
    public async Task ImportIfEmptyAsync_ReturnsZero_WhenListIsEmpty()
    {
        // Arrange
        var cereals = new List<Cereal>();

        // Act
        var result = await Repository.ImportIfEmptyAsync(cereals);

        // Assert
        Assert.AreEqual(0, result);
    }
}