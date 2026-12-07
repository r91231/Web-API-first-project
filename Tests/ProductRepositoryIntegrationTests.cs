using Entities;
using Repositories;

namespace Tests
{
    [Trait("Category", "Integration")]
    public class ProductRepositoryIntegrationTests : IDisposable
    {
        private const int NonExistingId = 999999;

        private readonly DatabaseFixture _fixture = new();
        private readonly Category _fruit;
        private readonly Category _vegetables;

        public ProductRepositoryIntegrationTests()
        {
            _fruit = TestData.CreateCategory(name: "Fruit");
            _vegetables = TestData.CreateCategory(name: "Vegetables");
            TestData.CreateProduct(name: "Apple", price: 5, description: "Red fruit", category: _fruit);
            TestData.CreateProduct(name: "Banana", price: 3, description: "Yellow fruit", category: _fruit);
            TestData.CreateProduct(name: "Carrot", price: 8, description: null, category: _vegetables);

            using var context = _fixture.CreateContext();
            context.Categories.AddRange(_fruit, _vegetables);
            context.SaveChanges();
        }

        public void Dispose() => _fixture.Dispose();

        [Fact]
        public async Task GetProducts_NoFilters_ReturnsAllOrderedByPrice()
        {
            var names = await GetProductNames();

            Assert.Equal(["Banana", "Apple", "Carrot"], names);
        }

        [Fact]
        public async Task GetProducts_NameInDifferentCase_ReturnsMatch()
        {
            var names = await GetProductNames(name: "apple");

            Assert.Equal(["Apple"], names);
        }

        [Fact]
        public async Task GetProducts_DescriptionFilterWithNullDescriptions_ReturnsOnlyMatches()
        {
            var names = await GetProductNames(desc: "fruit");

            Assert.Equal(["Banana", "Apple"], names);
        }

        [Fact]
        public async Task GetProducts_CategoryFilter_ReturnsOnlyThatCategory()
        {
            var names = await GetProductNames(categoriesId: [_vegetables.Id]);

            Assert.Equal(["Carrot"], names);
        }

        [Fact]
        public async Task GetProducts_PriceRange_IncludesBoundaries()
        {
            var names = await GetProductNames(minPrice: 3, maxPrice: 5);

            Assert.Equal(["Banana", "Apple"], names);
        }

        [Fact]
        public async Task GetProducts_MinPriceGreaterThanMaxPrice_ReturnsEmpty()
        {
            var names = await GetProductNames(minPrice: 8, maxPrice: 3);

            Assert.Empty(names);
        }

        [Fact]
        public async Task GetProduct_ExistingId_ReturnsProductWithCategory()
        {
            var appleId = _fruit.ProductsDbs.Single(p => p.ProductName == "Apple").Id;
            using var context = _fixture.CreateContext();
            var repository = new ProductRepository(context);

            var result = await repository.GetProduct(appleId);

            Assert.NotNull(result);
            Assert.Equal("Apple", result.ProductName);
            Assert.Equal("Fruit", result.Category.CategoryName);
        }

        [Theory]
        [InlineData(NonExistingId)]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetProduct_NonExistingId_ReturnsNull(int id)
        {
            using var context = _fixture.CreateContext();
            var repository = new ProductRepository(context);

            var result = await repository.GetProduct(id);

            Assert.Null(result);
        }

        [Fact]
        public async Task AllProductsExist_AllIdsExist_ReturnsTrue()
        {
            var ids = _fruit.ProductsDbs.Select(p => p.Id).ToList();
            using var context = _fixture.CreateContext();
            var repository = new ProductRepository(context);

            var result = await repository.AllProductsExist(ids);

            Assert.True(result);
        }

        [Fact]
        public async Task AllProductsExist_OneIdMissing_ReturnsFalse()
        {
            var ids = _fruit.ProductsDbs.Select(p => p.Id).Append(NonExistingId);
            using var context = _fixture.CreateContext();
            var repository = new ProductRepository(context);

            var result = await repository.AllProductsExist(ids);

            Assert.False(result);
        }

        private async Task<string[]> GetProductNames(
            string? name = null,
            string? desc = null,
            int?[]? categoriesId = null,
            int? minPrice = null,
            int? maxPrice = null)
        {
            using var context = _fixture.CreateContext();
            var repository = new ProductRepository(context);
            var products = await repository.GetProducts(name, desc, categoriesId ?? [], minPrice, maxPrice, position: 1, skip: 1);
            return products.Select(p => p.ProductName).ToArray();
        }
    }
}
