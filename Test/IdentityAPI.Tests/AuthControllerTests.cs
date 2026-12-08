using IdentityAPI.Controllers;
using IdentityAPI.Models;
using IdentityAPI.Repositories;
using IdentityAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;

namespace IdentityAPI.Tests;

[TestClass]
public class AuthControllerTests
{
    private Mock<IUserRepo> _mockRepo = null!;
    private AuthController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockRepo = new Mock<IUserRepo>();
        var tokenService = new TokenService(Options.Create(new JwtSettings
        {
            Key = "en-test-nogle-der-er-mindst-32-tegn-lang!",
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            ExpiresMinutes = 5
        }));
        _controller = new AuthController(_mockRepo.Object, tokenService);
    }
        [TestMethod]
    public void Login_ReturnsOk_WhenCredentialsAreValid()
    {
        // Arrange
       var user = new UserAccount(Guid.NewGuid(), "trainer1", "hash", "trainer");
        _mockRepo.Setup(r => r.ValidateUser("trainer1", "Trainer123!")).Returns(user);

        // Act
        var result = _controller.Login(new LoginRequest("trainer1", "Trainer123!"));

        // Assert
        Assert.IsInstanceOfType(result.Result, typeof(OkObjectResult));
        _mockRepo.Verify(r => r.ValidateUser("trainer1", "Trainer123!"), Times.Once);
    }
        [TestMethod]
    public void Login_ReturnsUnauthorized_WhenUserNotFound()
    {
        _mockRepo.Setup(r => r.ValidateUser("trainer1", "forkert")).Returns((UserAccount?)null);

        var result = _controller.Login(new LoginRequest("trainer1", "forkert"));

        Assert.IsInstanceOfType(result.Result, typeof(UnauthorizedObjectResult));
    }

    [TestMethod]
    public void Login_Returns500_WhenRepositoryThrows()
    {
        _mockRepo.Setup(r => r.ValidateUser(It.IsAny<string>(), It.IsAny<string>()))
                 .Throws(new Exception("db nede"));

        var result = _controller.Login(new LoginRequest("trainer1", "Trainer123!"));

        var objectResult = result.Result as ObjectResult;
        Assert.AreEqual(500, objectResult?.StatusCode);
    }
}
    
    

    