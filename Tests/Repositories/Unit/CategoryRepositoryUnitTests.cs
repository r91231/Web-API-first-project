using Entities;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace Tests.Repositories.Unit
{
    [Trait("Category", "Unit")]
    public class CategoryRepositoryUnitTests
    {
        private readonly Mock<StoreDBContext> _contextMock = new();
        private readonly CategoryRepository _repository;

        public CategoryRepositoryUnitTests()
        {
            _repository = new CategoryRepository(_contextMock.Object);
        }

        [Fact]
        public async Task GetCategories_CategoriesExist_ReturnsAllCategories()
        {
            var categories = new List<Category>
            {
                TestData.CreateCategory(id: 1, name: "Fruit"),
                TestData.CreateCategory(id: 2, name: "Vegetables")
            };
            _contextMock.Setup(c => c.Categories).ReturnsDbSet(categories);

            var result = await _repository.GetCategories();

            Assert.Equal(categories, result);
        }

        [Fact]
        public async Task GetCategories_NoCategories_ReturnsEmptyList()
        {
            _contextMock.Setup(c => c.Categories).ReturnsDbSet(new List<Category>());

            var result = await _repository.GetCategories();

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetCategories_CategoryWithoutProducts_ReturnsEmptyProducts()
        {
            var category = TestData.CreateCategory(id: 1);
            _contextMock.Setup(c => c.Categories).ReturnsDbSet(new List<Category> { category });

            var result = await _repository.GetCategories();

            Assert.Empty(Assert.Single(result).ProductsDbs);
        }
    }
}
