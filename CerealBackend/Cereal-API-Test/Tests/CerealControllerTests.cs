using Cereal_API.src.controllers;
using Cereal_API.src.models;
using Cereal_API.src.services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Cereal_API_Test.Tests;

[TestClass]
public class CerealControllerTests
{
    private Mock<ICerealService> _serviceMock = null!;
    private Mock<ICerealImportService> _importServiceMock = null!;
    private Mock<ICerealImageService> _imageServiceMock = null!;
    private CerealController _controller = null!;

    private string _testImagePath = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _serviceMock = new Mock<ICerealService>();
        _importServiceMock = new Mock<ICerealImportService>();
        _imageServiceMock = new Mock<ICerealImageService>();

        _controller = new CerealController(
            _serviceMock.Object,
            _importServiceMock.Object,
            _imageServiceMock.Object
        );

        _testImagePath = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid() + ".jpg"
        );
    }

    [TestCleanup]
    public void TestCleanup()
    {
        if (File.Exists(_testImagePath))
        {
            File.Delete(_testImagePath);
        }
    }

    [TestMethod]
    public async Task GetCereals_ShouldReturnOk_WithCereals()
    {
        // Arrange
        var filter = new CerealFilter();

        var cereals = new List<Cereal>
        {
            new() { Id = 1, Name = "100% Bran" },
            new() { Id = 2, Name = "Cheerios" }
        };

        _serviceMock
            .Setup(service => service.GetAllAsync(filter))
            .ReturnsAsync(cereals);

        // Act
        var result = await _controller.GetCereals(filter);

        // Assert
        var okResult = result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);
        Assert.AreEqual(cereals, okResult.Value);
    }

    [TestMethod]
    public async Task GetCereals_ShouldReturnBadRequest_WhenArgumentExceptionOccurs()
    {
        // Arrange
        var filter = new CerealFilter();

        _serviceMock
            .Setup(service => service.GetAllAsync(filter))
            .ThrowsAsync(new ArgumentException("Invalid filter"));

        // Act
        var result = await _controller.GetCereals(filter);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public async Task GetCerealById_ShouldReturnOk_WhenCerealExists()
    {
        // Arrange
        var cereal = new Cereal { Id = 1, Name = "100% Bran" };

        _serviceMock
            .Setup(service => service.GetByIdAsync(1))
            .ReturnsAsync(cereal);

        // Act
        var result = await _controller.GetCerealById(1);

        // Assert
        var okResult = result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(cereal, okResult.Value);
    }

    [TestMethod]
    public async Task GetCerealById_ShouldReturnNotFound_WhenCerealDoesNotExist()
    {
        // Arrange
        _serviceMock
            .Setup(service => service.GetByIdAsync(999))
            .ReturnsAsync((Cereal?)null);

        // Act
        var result = await _controller.GetCerealById(999);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public async Task GetCerealImage_ShouldReturnPhysicalFile_WhenImageExists()
    {
        // Arrange
        File.WriteAllText(_testImagePath, "test image");

        var cereal = new Cereal { Id = 1, Name = "100% Bran", Mfr = "N" };

        _serviceMock
            .Setup(service => service.GetByIdAsync(1))
            .ReturnsAsync(cereal);

        _imageServiceMock
            .Setup(service => service.GetImagePath("N"))
            .Returns(_testImagePath);

        // Act
        var result = await _controller.GetCerealImage(1);

        // Assert
        var fileResult = result as PhysicalFileResult;

        Assert.IsNotNull(fileResult);
        Assert.AreEqual(_testImagePath, fileResult.FileName);
        Assert.AreEqual("image/jpeg", fileResult.ContentType);
    }

    [TestMethod]
    public async Task GetCerealImage_ShouldReturnNotFound_WhenCerealDoesNotExist()
    {
        // Arrange
        _serviceMock
            .Setup(service => service.GetByIdAsync(999))
            .ReturnsAsync((Cereal?)null);

        // Act
        var result = await _controller.GetCerealImage(999);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public async Task GetCerealImage_ShouldReturnNotFound_WhenImageDoesNotExist()
    {
        // Arrange
        var cereal = new Cereal { Id = 1, Name = "100% Bran", Mfr = "N" };

        _serviceMock
            .Setup(service => service.GetByIdAsync(1))
            .ReturnsAsync(cereal);

        _imageServiceMock
            .Setup(service => service.GetImagePath("N"))
            .Returns((string?)null);

        // Act
        var result = await _controller.GetCerealImage(1);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public async Task SaveCereal_ShouldReturnBadRequest_WhenIdIsNegative()
    {
        // Arrange
        var cereal = new Cereal { Id = -1, Name = "Test Cereal" };

        // Act
        var result = await _controller.SaveCereal(cereal);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public async Task SaveCereal_ShouldReturnCreated_WhenCreatingNewCereal()
    {
        // Arrange
        var cereal = new Cereal { Name = "Test Cereal" };

        _serviceMock
            .Setup(service => service.CreateAsync(cereal))
            .ReturnsAsync(78);

        // Act
        var result = await _controller.SaveCereal(cereal);

        // Assert
        var createdResult = result as CreatedAtActionResult;

        Assert.IsNotNull(createdResult);
        Assert.AreEqual(78, cereal.Id);
        Assert.AreEqual(78, createdResult.RouteValues!["id"]);
        Assert.AreEqual(cereal, createdResult.Value);
    }

    [TestMethod]
    public async Task SaveCereal_ShouldReturnOk_WhenUpdatingExistingCereal()
    {
        // Arrange
        var cereal = new Cereal { Id = 1, Name = "Updated Cereal" };

        _serviceMock
            .Setup(service => service.GetByIdAsync(1))
            .ReturnsAsync(new Cereal { Id = 1, Name = "Old Cereal" });

        _serviceMock
            .Setup(service => service.UpdateAsync(1, cereal))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.SaveCereal(cereal);

        // Assert
        var okResult = result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(cereal, okResult.Value);
    }

    [TestMethod]
    public async Task SaveCereal_ShouldReturnBadRequest_WhenChosenIdDoesNotExist()
    {
        // Arrange
        var cereal = new Cereal { Id = 999, Name = "Test Cereal" };

        _serviceMock
            .Setup(service => service.GetByIdAsync(999))
            .ReturnsAsync((Cereal?)null);

        // Act
        var result = await _controller.SaveCereal(cereal);

        // Assert
        Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));

        _serviceMock.Verify(
            service => service.CreateAsync(It.IsAny<Cereal>()),
            Times.Never
        );
    }

    [TestMethod]
    public async Task ImportCereals_ShouldReturnOk_WhenImportSucceeds()
    {
        // Arrange
        _importServiceMock
            .Setup(service => service.ImportAsync())
            .ReturnsAsync(77);

        // Act
        var result = await _controller.ImportCereals();

        // Assert
        var okResult = result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(200, okResult.StatusCode);

        _importServiceMock.Verify(
            service => service.ImportAsync(),
            Times.Once
        );
    }

    [TestMethod]
    public async Task ImportCereals_ShouldReturnConflict_WhenImportFails()
    {
        // Arrange
        _importServiceMock
            .Setup(service => service.ImportAsync())
            .ThrowsAsync(new InvalidOperationException("Database is not empty."));

        // Act
        var result = await _controller.ImportCereals();

        // Assert
        Assert.IsInstanceOfType(result, typeof(ConflictObjectResult));
    }

    [TestMethod]
    public async Task DeleteCereal_ShouldReturnNoContent_WhenDeleteSucceeds()
    {
        // Arrange
        _serviceMock
            .Setup(service => service.DeleteAsync(1))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteCereal(1);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
    }

    [TestMethod]
    public async Task DeleteCereal_ShouldReturnNotFound_WhenCerealDoesNotExist()
    {
        // Arrange
        _serviceMock
            .Setup(service => service.DeleteAsync(999))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteCereal(999);

        // Assert
        Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));
    }
}