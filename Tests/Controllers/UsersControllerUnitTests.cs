using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WebApi.Controllers;

namespace Tests.Controllers
{
    [Trait("Category", "Unit")]
    public class UsersControllerUnitTests
    {
        private const int CreateScoreThreshold = 2;
        private const int SavedUserId = 5;

        private readonly Mock<IUserService> _userServiceMock = new();
        private readonly Mock<IStrongPasswordService> _passwordServiceMock = new();
        private readonly UserDTORequest _userRequest = new(TestData.DefaultEmail, TestData.DefaultPassword, "Test", "User");
        private readonly UserDTOResponse _expectedResponse = new(SavedUserId, TestData.DefaultEmail, "Test", "User");

        [Fact]
        public async Task GetUser_ExistingId_ReturnsMappedUser()
        {
            _userServiceMock.Setup(s => s.GetUser(SavedUserId)).ReturnsAsync(TestData.CreateUser(id: SavedUserId));

            var result = await CreateController().Get(SavedUserId);

            Assert.Equal(_expectedResponse, result);
        }

        [Fact]
        public async Task GetUser_NonExistingId_ReturnsNull()
        {
            _userServiceMock.Setup(s => s.GetUser(It.IsAny<int>())).ReturnsAsync((User)null!);

            var result = await CreateController().Get(999);

            Assert.Null(result);
        }

        [Theory]
        [InlineData(CreateScoreThreshold + 1)]
        [InlineData(4)]
        public async Task CreateUser_ScoreAboveThreshold_ReturnsCreatedAtGetWithSavedUser(int score)
        {
            SetupPasswordScore(score);
            _userServiceMock.Setup(s => s.AddUser(It.IsAny<User>())).ReturnsAsync(TestData.CreateUser(id: SavedUserId));

            var result = await CreateController().Post(_userRequest);

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), created.ActionName);
            Assert.Equal(SavedUserId, created.RouteValues!["id"]);
            Assert.Equal(_expectedResponse, created.Value);
        }

        [Fact]
        public async Task CreateUser_ScoreAboveThreshold_PassesMappedUserToService()
        {
            SetupPasswordScore(CreateScoreThreshold + 1);
            _userServiceMock.Setup(s => s.AddUser(It.IsAny<User>())).ReturnsAsync(TestData.CreateUser(id: SavedUserId));

            await CreateController().Post(_userRequest);

            _userServiceMock.Verify(s => s.AddUser(It.Is<User>(u =>
                u.Email == TestData.DefaultEmail && u.Password == TestData.DefaultPassword)), Times.Once);
        }

        [Theory]
        [InlineData(CreateScoreThreshold)]
        [InlineData(CreateScoreThreshold - 1)]
        [InlineData(0)]
        public async Task CreateUser_ScoreAtOrBelowThreshold_ReturnsBadRequestAndDoesNotSave(int score)
        {
            SetupPasswordScore(score);

            var result = await CreateController().Post(_userRequest);

            Assert.IsType<BadRequestResult>(result.Result);
            _userServiceMock.Verify(s => s.AddUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task CreateUser_ThresholdMissingFromConfiguration_ThrowsArgumentNullException()
        {
            SetupPasswordScore(4);
            var controller = CreateController(createScoreThreshold: null);

            await Assert.ThrowsAsync<ArgumentNullException>(() => controller.Post(_userRequest));
        }

        [Fact]
        public async Task LogIn_CorrectCredentials_ReturnsOkWithMappedUser()
        {
            _userServiceMock
                .Setup(s => s.GetUser(It.Is<LogInUser>(l =>
                    l.Email == TestData.DefaultEmail && l.Password == TestData.DefaultPassword)))
                .ReturnsAsync(TestData.CreateUser(id: SavedUserId));

            var result = await CreateController().Post(new LogInUserDTO(TestData.DefaultEmail, TestData.DefaultPassword));

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(_expectedResponse, ok.Value);
        }

        [Fact]
        public async Task LogIn_WrongCredentials_ReturnsNoContent()
        {
            _userServiceMock.Setup(s => s.GetUser(It.IsAny<LogInUser>())).ReturnsAsync((User)null!);

            var result = await CreateController().Post(new LogInUserDTO(TestData.DefaultEmail, "WrongPassword"));

            Assert.IsType<NoContentResult>(result.Result);
        }

        [Theory]
        [InlineData(3)]
        [InlineData(4)]
        public async Task UpdateUser_ScoreAboveTwo_ReturnsOkAndUpdatesWithRouteId(int score)
        {
            SetupPasswordScore(score);

            var result = await CreateController().Put(SavedUserId, _userRequest);

            Assert.IsType<OkResult>(result);
            _userServiceMock.Verify(s => s.UpdateUser(SavedUserId, It.Is<User>(u => u.Email == TestData.DefaultEmail)), Times.Once);
        }

        [Theory]
        [InlineData(2)]
        [InlineData(1)]
        [InlineData(0)]
        public async Task UpdateUser_ScoreTwoOrLess_ReturnsBadRequestAndDoesNotUpdate(int score)
        {
            SetupPasswordScore(score);

            var result = await CreateController().Put(SavedUserId, _userRequest);

            Assert.IsType<BadRequestResult>(result);
            _userServiceMock.Verify(s => s.UpdateUser(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }

        private void SetupPasswordScore(int score)
        {
            _passwordServiceMock
                .Setup(p => p.GetStrongPassword(It.IsAny<string>()))
                .Returns(TestData.CreatePasswordResult(score));
        }

        private UsersController CreateController(int? createScoreThreshold = CreateScoreThreshold)
        {
            var settings = new Dictionary<string, string?>();
            if (createScoreThreshold != null)
                settings["StrongPasswordScore:Developer"] = createScoreThreshold.ToString();

            var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();

            return new UsersController(
                _userServiceMock.Object,
                _passwordServiceMock.Object,
                configuration,
                NullLogger<UsersController>.Instance,
                TestData.CreateMapper());
        }
    }
}
