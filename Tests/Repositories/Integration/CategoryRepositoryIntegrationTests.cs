using Repositories;

namespace Tests.Repositories.Integration
{
    [Trait("Category", "Integration")]
    public class CategoryRepositoryIntegrationTests : IDisposable
    {
        private readonly DatabaseFixture _fixture = new();

        public void Dispose() => _fixture.Dispose();

        [Fact]
        public async Task GetCategories_SeededCategories_ReturnsAllWithTheirProducts()
        {
            await SeedCategoriesAsync();
            using var context = _fixture.CreateContext();
            var repository = new CategoryRepository(context);

            var result = (await repository.GetCategories()).ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal(2, result.Single(c => c.CategoryName == "Fruit").ProductsDbs.Count);
            Assert.Empty(result.Single(c => c.CategoryName == "Vegetables").ProductsDbs);
        }

        [Fact]
        public async Task GetCategories_EmptyTable_ReturnsEmptyList()
        {
            using var context = _fixture.CreateContext();
            var repository = new CategoryRepository(context);

            var result = await repository.GetCategories();

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        private async Task SeedCategoriesAsync()
        {
            using var context = _fixture.CreateContext();
            var fruit = TestData.CreateCategory(name: "Fruit");
            TestData.CreateProduct(name: "Apple", category: fruit);
            TestData.CreateProduct(name: "Banana", category: fruit);
            context.Categories.AddRange(fruit, TestData.CreateCategory(name: "Vegetables"));
            await context.SaveChangesAsync();
        }
    }
}
