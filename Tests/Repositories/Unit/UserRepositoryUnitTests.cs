using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace Tests.Repositories.Unit
{
    [Trait("Category", "Unit")]
    public class UserRepositoryUnitTests
    {
        private const string DefaultEmail = "user@test.com";
        private const string DefaultPassword = "Pass1234!";
        private const string NewUserEmail = "new@test.com";

        private readonly Mock<StoreDBContext> _contextMock = new();
        private readonly User _existingUser = CreateUser(id: 1);
        private readonly List<User> _users;
        private readonly UserRepository _repository;

        public UserRepositoryUnitTests()
        {
            _users = new List<User> { _existingUser };
            _contextMock.Setup(c => c.Users).ReturnsDbSet(_users);
            _repository = new UserRepository(_contextMock.Object);
        }

        private Mock<DbSet<User>> UsersMock => Mock.Get(_contextMock.Object.Users);

        [Fact]
        public async Task AddUser_ValidUser_UserIsFoundInUsers()
        {
            UsersMock
                .Setup(u => u.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
                .Callback<User, CancellationToken>((user, _) => _users.Add(user));
            var user = CreateUser(email: NewUserEmail);

            await _repository.AddUser(user);

            var found = await _contextMock.Object.Users.FirstOrDefaultAsync(u => u.Email == NewUserEmail);
            Assert.Same(user, found);
        }

        [Fact]
        public async Task AddUser_ValidUser_SavesChanges()
        {
            await _repository.AddUser(CreateUser(email: NewUserEmail));

            VerifySavedOnce();
        }

        [Fact]
        public async Task AddUser_ValidUser_ReturnsSameUser()
        {
            var user = CreateUser();

            var result = await _repository.AddUser(user);

            Assert.Same(user, result);
        }

        [Fact]
        public async Task GetUser_ExistingId_ReturnsUser()
        {
            var result = await _repository.GetUser(_existingUser.Id);

            Assert.Same(_existingUser, result);
        }

        [Theory]
        [InlineData(999)]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetUser_NonExistingId_ReturnsNull(int id)
        {
            var result = await _repository.GetUser(id);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUser_CorrectCredentials_ReturnsUser()
        {
            var logInUser = new LogInUser { Email = DefaultEmail, Password = DefaultPassword };

            var result = await _repository.GetUser(logInUser);

            Assert.Same(_existingUser, result);
        }

        [Theory]
        [InlineData(DefaultEmail, "WrongPassword")]
        [InlineData("unknown@test.com", DefaultPassword)]
        public async Task GetUser_WrongCredentials_ReturnsNull(string email, string password)
        {
            var logInUser = new LogInUser { Email = email, Password = password };

            var result = await _repository.GetUser(logInUser);

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateUser_BodyIdDiffersFromIdParameter_UpdatesWithIdParameter()
        {
            var updated = CreateUser(id: 999);

            await _repository.UpdateUser(_existingUser.Id, updated);

            UsersMock.Verify(u => u.Update(It.Is<User>(x => x.Id == _existingUser.Id)), Times.Once);
            VerifySavedOnce();
        }

        private void VerifySavedOnce()
        {
            _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        private static User CreateUser(int id = 0, string email = DefaultEmail)
        {
            return new User
            {
                Id = id,
                Email = email,
                Password = DefaultPassword,
                FirstName = "Test",
                LastName = "User"
            };
        }
    }
}
