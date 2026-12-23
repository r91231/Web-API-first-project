using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.Services
{
    [Trait("Category", "Unit")]
    public class CategoryServiceUnitTests
    {
        private readonly Mock<ICategoryRepository> _repositoryMock = new();
        private readonly CategoryService _service;

        public CategoryServiceUnitTests()
        {
            _service = new CategoryService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetCategories_RepositoryReturnsCategories_ReturnsSameCategories()
        {
            var categories = new List<Category> { TestData.CreateCategory(id: 1) };
            _repositoryMock.Setup(r => r.GetCategories()).ReturnsAsync(categories);

            var result = await _service.GetCategories();

            Assert.Same(categories, result);
        }

        [Fact]
        public async Task GetCategories_RepositoryReturnsNull_ReturnsNull()
        {
            _repositoryMock.Setup(r => r.GetCategories()).ReturnsAsync((IEnumerable<Category>)null!);

            var result = await _service.GetCategories();

            Assert.Null(result);
        }

        [Fact]
        public async Task GetCategories_RepositoryThrows_ExceptionPropagates()
        {
            _repositoryMock.Setup(r => r.GetCategories()).ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.GetCategories());
        }
    }
}
