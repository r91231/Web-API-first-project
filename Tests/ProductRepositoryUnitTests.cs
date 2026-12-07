using Entities;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace Tests
{
    [Trait("Category", "Unit")]
    public class ProductRepositoryUnitTests
    {
        private const int FruitCategoryId = 1;
        private const int VegetablesCategoryId = 2;
        private const int SnacksCategoryId = 3;

        private readonly Mock<StoreDBContext> _contextMock = new();
        private readonly List<ProductsDb> _products;
        private readonly ProductRepository _repository;

        public ProductRepositoryUnitTests()
        {
            var fruit = TestData.CreateCategory(id: FruitCategoryId, name: "Fruit");
            var vegetables = TestData.CreateCategory(id: VegetablesCategoryId, name: "Vegetables");
            var snacks = TestData.CreateCategory(id: SnacksCategoryId, name: "Snacks");

            _products = new List<ProductsDb>
            {
                TestData.CreateProduct(id: 1, name: "Apple", price: 5, description: "Red fruit", category: fruit),
                TestData.CreateProduct(id: 2, name: "Banana", price: 3, description: "Yellow fruit", category: fruit),
                TestData.CreateProduct(id: 3, name: "Carrot", price: 8, description: "Orange vegetable", category: vegetables),
                TestData.CreateProduct(id: 4, name: "Chips", price: 12, description: "Salty snack", category: snacks)
            };
            _contextMock.Setup(c => c.ProductsDbs).ReturnsDbSet(_products);
            _repository = new ProductRepository(_contextMock.Object);
        }

        [Fact]
        public async Task GetProducts_NoFilters_ReturnsAllOrderedByPrice()
        {
            var ids = await GetProductIds();

            Assert.Equal([2, 1, 3, 4], ids);
        }

        [Theory]
        [InlineData("Apple", new[] { 1 })]
        [InlineData("a", new[] { 2, 3 })]
        [InlineData("", new[] { 2, 1, 3, 4 })]
        [InlineData("Pineapple", new int[0])]
        public async Task GetProducts_NameFilter_ReturnsProductsWhoseNameContainsText(string name, int[] expectedIds)
        {
            var ids = await GetProductIds(name: name);

            Assert.Equal(expectedIds, ids);
        }

        [Theory]
        [InlineData("fruit", new[] { 2, 1 })]
        [InlineData("", new[] { 2, 1, 3, 4 })]
        [InlineData("sweet", new int[0])]
        public async Task GetProducts_DescriptionFilter_ReturnsProductsWhoseDescriptionContainsText(string desc, int[] expectedIds)
        {
            var ids = await GetProductIds(desc: desc);

            Assert.Equal(expectedIds, ids);
        }

        [Fact]
        public async Task GetProducts_SingleCategory_ReturnsOnlyThatCategory()
        {
            var ids = await GetProductIds(categoriesId: [VegetablesCategoryId]);

            Assert.Equal([3], ids);
        }

        [Fact]
        public async Task GetProducts_SeveralCategories_ReturnsProductsOfAllOfThem()
        {
            var ids = await GetProductIds(categoriesId: [FruitCategoryId, SnacksCategoryId]);

            Assert.Equal([2, 1, 4], ids);
        }

        [Fact]
        public async Task GetProducts_NonExistingCategory_ReturnsEmpty()
        {
            var ids = await GetProductIds(categoriesId: [999]);

            Assert.Empty(ids);
        }

        [Theory]
        [InlineData(5, null, new[] { 1, 3, 4 })]
        [InlineData(null, 5, new[] { 2, 1 })]
        [InlineData(5, 5, new[] { 1 })]
        [InlineData(3, 8, new[] { 2, 1, 3 })]
        [InlineData(100, null, new int[0])]
        [InlineData(8, 3, new int[0])]
        public async Task GetProducts_PriceRange_ReturnsProductsInInclusiveRange(int? minPrice, int? maxPrice, int[] expectedIds)
        {
            var ids = await GetProductIds(minPrice: minPrice, maxPrice: maxPrice);

            Assert.Equal(expectedIds, ids);
        }

        [Fact]
        public async Task GetProducts_CombinedFilters_ReturnsProductsMatchingAllFilters()
        {
            var ids = await GetProductIds(desc: "fruit", categoriesId: [FruitCategoryId], minPrice: 4);

            Assert.Equal([1], ids);
        }

        [Fact]
        public async Task GetProducts_ProductsWithEqualPrice_ReturnsBoth()
        {
            _products.Add(TestData.CreateProduct(id: 5, name: "Pear", price: 5));

            var ids = await GetProductIds(minPrice: 5, maxPrice: 5);

            Assert.Equal(2, ids.Length);
            Assert.Contains(1, ids);
            Assert.Contains(5, ids);
        }

        [Fact]
        public async Task GetProducts_PositionAndSkip_AreIgnoredAndAllProductsReturned()
        {
            var ids = await GetProductIds(position: 2, skip: 1);

            Assert.Equal([2, 1, 3, 4], ids);
        }

        [Fact]
        public async Task GetProduct_ExistingId_ReturnsProduct()
        {
            var result = await _repository.GetProduct(3);

            Assert.Same(_products[2], result);
        }

        [Theory]
        [InlineData(999)]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetProduct_NonExistingId_ReturnsNull(int id)
        {
            var result = await _repository.GetProduct(id);

            Assert.Null(result);
        }

        [Theory]
        [InlineData(new[] { 1, 2 }, true)]
        [InlineData(new[] { 1, 1, 3 }, true)]
        [InlineData(new int[0], true)]
        [InlineData(new[] { 1, 999 }, false)]
        [InlineData(new[] { 999 }, false)]
        public async Task AllProductsExist_ProductIds_ReturnsTrueOnlyWhenEveryIdExists(int[] productIds, bool expected)
        {
            var result = await _repository.AllProductsExist(productIds);

            Assert.Equal(expected, result);
        }

        private async Task<int[]> GetProductIds(
            string? name = null,
            string? desc = null,
            int?[]? categoriesId = null,
            int? minPrice = null,
            int? maxPrice = null,
            int position = 1,
            int skip = 1)
        {
            var products = await _repository.GetProducts(name, desc, categoriesId ?? [], minPrice, maxPrice, position, skip);
            return products.Select(p => p.Id).ToArray();
        }
    }
}
