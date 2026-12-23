using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.Services
{
    [Trait("Category", "Unit")]
    public class UsersServiceUnitTests
    {
        private readonly Mock<IUserRepository> _repositoryMock = new();
        private readonly UsersService _service;

        public UsersServiceUnitTests()
        {
            _service = new UsersService(_repositoryMock.Object);
        }

        [Fact]
        public async Task AddUser_ValidUser_PassesUserToRepositoryAndReturnsResult()
        {
            var user = TestData.CreateUser();
            var saved = TestData.CreateUser(id: 1);
            _repositoryMock.Setup(r => r.AddUser(user)).ReturnsAsync(saved);

            var result = await _service.AddUser(user);

            Assert.Same(saved, result);
        }

        [Fact]
        public async Task AddUser_RepositoryThrows_ExceptionPropagates()
        {
            _repositoryMock.Setup(r => r.AddUser(It.IsAny<User>())).ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.AddUser(TestData.CreateUser()));
        }

        [Fact]
        public async Task GetUserById_RepositoryReturnsUser_ReturnsSameUser()
        {
            var user = TestData.CreateUser(id: 1);
            _repositoryMock.Setup(r => r.GetUser(1)).ReturnsAsync(user);

            var result = await _service.GetUser(1);

            Assert.Same(user, result);
        }

        [Fact]
        public async Task GetUserById_RepositoryReturnsNull_ReturnsNull()
        {
            _repositoryMock.Setup(r => r.GetUser(It.IsAny<int>())).ReturnsAsync((User)null!);

            var result = await _service.GetUser(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUserByLogIn_RepositoryReturnsUser_ReturnsSameUser()
        {
            var logInUser = new LogInUser { Email = TestData.DefaultEmail, Password = TestData.DefaultPassword };
            var user = TestData.CreateUser(id: 1);
            _repositoryMock.Setup(r => r.GetUser(logInUser)).ReturnsAsync(user);

            var result = await _service.GetUser(logInUser);

            Assert.Same(user, result);
        }

        [Fact]
        public async Task GetUserByLogIn_RepositoryReturnsNull_ReturnsNull()
        {
            _repositoryMock.Setup(r => r.GetUser(It.IsAny<LogInUser>())).ReturnsAsync((User)null!);

            var result = await _service.GetUser(new LogInUser { Email = "unknown@test.com", Password = "x" });

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateUser_AnyUser_PassesIdAndDetailsToRepository()
        {
            var user = TestData.CreateUser();

            await _service.UpdateUser(5, user);

            _repositoryMock.Verify(r => r.UpdateUser(5, user), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_RepositoryThrows_ExceptionPropagates()
        {
            _repositoryMock.Setup(r => r.UpdateUser(It.IsAny<int>(), It.IsAny<User>())).ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.UpdateUser(5, TestData.CreateUser()));
        }
    }
}
