using Cereal_API.src.services;
using Microsoft.AspNetCore.Hosting;
using Moq;

namespace Cereal_API_Test.Tests;

[TestClass]
public class CerealImageServiceTests
{
    private Mock<IWebHostEnvironment> _environmentMock = null!;
    private CerealImageService _imageService = null!;

    private const string WebRootPath = @"C:\TestWebsite\wwwroot";

    [TestInitialize]
    public void TestInitialize()
    {
        _environmentMock = new Mock<IWebHostEnvironment>();

        _environmentMock.Setup(environment => environment.WebRootPath).Returns(WebRootPath);

        _imageService = new CerealImageService(_environmentMock.Object);
    }

    [TestMethod]
    public void GetImagePath_ShouldReturnCorrectPath_WhenManufacturerExists()
    {
        // Arrange
        var manufacturer = "N";

        // Act
        var result = _imageService.GetImagePath(manufacturer);

        // Assert
        var expectedPath = Path.Combine(
            WebRootPath,
            "Cereal Pictures",
            "100%Bran.jpg"
        );

        Assert.AreEqual( expectedPath, result );
    }

    [TestMethod]
    public void GetImagePath_ShouldReturnNull_WhenManufacturerDoesNotExist()
    {
        // Arrange
        var manufacturer = "X";

        // Act
        var result = _imageService.GetImagePath(manufacturer);

        // Assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public void GetImagePath_ShouldReturnCorrectPath_ForAllManufacturers()
    {
        // Arrange
        var manufacturers = new Dictionary<string, string>
        {
            ["A"] = "Maypo.jpg",
            ["G"] = "Cheerios.jpg",
            ["K"] = "Frosted Flakes.png",
            ["N"] = "100%Bran.jpg",
            ["P"] = "Post Nat, Raisin Bran.jpg",
            ["Q"] = "Quaker Oatmeal.jpg",
            ["R"] = "Rice Chex.jpg"
        };

        // Act & Assert
        foreach (var manufacturer in manufacturers)
        {
            var result = _imageService.GetImagePath(manufacturer.Key);

            var expectedPath = Path.Combine(
                WebRootPath,
                "Cereal Pictures",
                manufacturer.Value
            );

            Assert.AreEqual(expectedPath, result);
        }
    }

    /*
    // These tests can be activated, if GetImagePath() later -
    // is changed to use CerealImages instead of ManucaturerImages.

    [TestMethod]
    public void GetImagePath_ShouldReturnCorrectPath_WhenCerealExists()
    {
        // Arrange
        var cerealName = "100% Bran";

        // Act
        var result = _imageService.GetImagePath(cerealName);

        // Assert
        var expectedPath = Path.Combine(
            WebRootPath,
            "Cereal Pictures",
            "100%Bran.jpg"
        );

        Assert.AreEqual(expectedPath, result);
    }

    [TestMethod]
    public void GetImagePath_ShouldReturnNull_WhenCerealDoesNotExist()
    {
        // Arrange
        var cerealName = "Unknown Cereal";

        // Act
        var result = _imageService.GetImagePath(cerealName);

        // Assert
        Assert.IsNull(result);
    }
    */
}
