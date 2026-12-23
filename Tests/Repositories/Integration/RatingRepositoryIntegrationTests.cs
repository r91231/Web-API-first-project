using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Repositories;

namespace Tests.Repositories.Integration
{
    [Trait("Category", "Integration")]
    public class RatingRepositoryIntegrationTests : IDisposable
    {
        private readonly DatabaseFixture _fixture = new();
        private readonly StoreDBContext _context;
        private readonly RatingRepository _repository;

        public RatingRepositoryIntegrationTests()
        {
            _context = _fixture.CreateContext();
            _repository = new RatingRepository(_context, CreateConfiguration());
        }

        public void Dispose()
        {
            _context.Dispose();
            _fixture.Dispose();
        }

        [Fact]
        public async Task AddRating_FullRating_SavesAllValuesAndReturnsOne()
        {
            var rating = TestData.CreateRating();

            var result = _repository.AddRating(rating);

            Assert.Equal(1, result);
            var saved = await _context.Ratings.AsNoTracking().SingleAsync();
            Assert.Equal(rating.Host, saved.Host);
            // The column has a fixed length, so SQL Server pads the value with spaces.
            Assert.Equal(rating.Method, saved.Method.TrimEnd());
            Assert.Equal(rating.Path, saved.Path);
            Assert.Equal(rating.Referer, saved.Referer);
            Assert.Equal(rating.UserAgent, saved.UserAgent);
            Assert.Equal(rating.RecordDate, saved.RecordDate);
        }

        /// <summary>Documents current behavior: null values are not converted to DBNull, so the insert fails.</summary>
        [Theory]
        [InlineData(null, "TestAgent")]
        [InlineData("http://localhost/Home.html", null)]
        public async Task AddRating_NullRefererOrUserAgent_ThrowsSqlExceptionAndSavesNothing(string? referer, string? userAgent)
        {
            var rating = TestData.CreateRating(referer, userAgent);

            Assert.Throws<SqlException>(() => _repository.AddRating(rating));

            Assert.False(await _context.Ratings.AnyAsync());
        }

        private IConfiguration CreateConfiguration()
        {
            var settings = new Dictionary<string, string?>
            {
                ["ConnectionStrings:Home"] = _context.Database.GetConnectionString()
            };
            return new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        }
    }
}
