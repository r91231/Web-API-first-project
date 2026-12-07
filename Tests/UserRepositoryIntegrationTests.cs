using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace Tests
{
    [Trait("Category", "Integration")]
    public class UserRepositoryIntegrationTests : IDisposable
    {
        private const string DefaultEmail = "user@test.com";
        private const string DefaultPassword = "Pass1234!";
        private const int NonExistingId = 999999;

        private readonly DatabaseFixture _fixture = new();

        public void Dispose() => _fixture.Dispose();

        [Fact]
        public async Task AddUser_ValidUser_SavesUserAndAssignsId()
        {
            using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);

            var result = await repository.AddUser(CreateUser());

            Assert.True(result.Id > 0);
            var saved = await FindUserAsync(result.Id);
            Assert.NotNull(saved);
            Assert.Equal(DefaultEmail, saved.Email);
        }

        [Fact]
        public async Task AddUser_MissingRequiredField_ThrowsDbUpdateException()
        {
            using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);
            var user = CreateUser(email: null!);

            await Assert.ThrowsAsync<DbUpdateException>(() => repository.AddUser(user));
        }

        [Fact]
        public async Task AddUser_EmailLongerThan50Characters_ThrowsDbUpdateException()
        {
            using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);
            var user = CreateUser(email: new string('a', 45) + "@t.com");

            await Assert.ThrowsAsync<DbUpdateException>(() => repository.AddUser(user));
        }

        [Fact]
        public async Task AddUser_DuplicateEmail_SavesSecondUser()
        {
            await SeedUserAsync();
            using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);

            var result = await repository.AddUser(CreateUser());

            Assert.True(result.Id > 0);
            Assert.Equal(2, await context.Users.CountAsync(u => u.Email == DefaultEmail));
        }

        [Theory]
        [InlineData(NonExistingId)]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetUser_NonExistingId_ReturnsNull(int id)
        {
            using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);

            var result = await repository.GetUser(id);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUser_PasswordInDifferentLetterCase_ReturnsNull()
        {
            await SeedUserAsync();
            using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);
            var logInUser = new LogInUser { Email = DefaultEmail, Password = DefaultPassword.ToUpperInvariant() };

            var result = await repository.GetUser(logInUser);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUser_ExistingId_ReturnsUser()
        {
            var seeded = await SeedUserAsync();
            using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);

            var result = await repository.GetUser(seeded.Id);

            Assert.NotNull(result);
            Assert.Equal(seeded.Email, result.Email);
        }

        [Fact]
        public async Task GetUser_CorrectCredentials_ReturnsUser()
        {
            var seeded = await SeedUserAsync();
            using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);
            var logInUser = new LogInUser { Email = DefaultEmail, Password = DefaultPassword };

            var result = await repository.GetUser(logInUser);

            Assert.NotNull(result);
            Assert.Equal(seeded.Id, result.Id);
        }

        [Fact]
        public async Task UpdateUser_ExistingUser_UpdatesDetails()
        {
            var seeded = await SeedUserAsync();
            using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);
            var updated = CreateUser(firstName: "Updated");

            await repository.UpdateUser(seeded.Id, updated);

            var saved = await FindUserAsync(seeded.Id);
            Assert.NotNull(saved);
            Assert.Equal("Updated", saved.FirstName);
        }

        [Fact]
        public async Task UpdateUser_NonExistingId_ThrowsDbUpdateConcurrencyException()
        {
            using var context = _fixture.CreateContext();
            var repository = new UserRepository(context);

            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(
                () => repository.UpdateUser(NonExistingId, CreateUser()));
        }

        private static User CreateUser(
            string email = DefaultEmail,
            string password = DefaultPassword,
            string firstName = "Test",
            string lastName = "User")
        {
            return new User
            {
                Email = email,
                Password = password,
                FirstName = firstName,
                LastName = lastName
            };
        }

        private async Task<User> SeedUserAsync()
        {
            using var context = _fixture.CreateContext();
            var user = CreateUser();
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }

        private async Task<User?> FindUserAsync(int id)
        {
            using var context = _fixture.CreateContext();
            return await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
