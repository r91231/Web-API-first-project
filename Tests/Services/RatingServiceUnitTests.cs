using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.Services
{
    [Trait("Category", "Unit")]
    public class RatingServiceUnitTests
    {
        private readonly Mock<IRatingRepository> _repositoryMock = new();
        private readonly RatingService _service;

        public RatingServiceUnitTests()
        {
            _service = new RatingService(_repositoryMock.Object);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void AddRating_AnyRating_PassesRatingToRepositoryAndReturnsRowCount(int rowsAffected)
        {
            var rating = TestData.CreateRating();
            _repositoryMock.Setup(r => r.AddRating(rating)).Returns(rowsAffected);

            var result = _service.AddRating(rating);

            Assert.Equal(rowsAffected, result);
            _repositoryMock.Verify(r => r.AddRating(rating), Times.Once);
        }

        [Fact]
        public void AddRating_RepositoryThrows_ExceptionPropagates()
        {
            _repositoryMock.Setup(r => r.AddRating(It.IsAny<Rating>())).Throws(new InvalidOperationException());

            Assert.Throws<InvalidOperationException>(() => _service.AddRating(TestData.CreateRating()));
        }
    }
}
