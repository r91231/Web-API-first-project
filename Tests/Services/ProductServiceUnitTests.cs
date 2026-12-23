using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests.Services
{
    [Trait("Category", "Unit")]
    public class ProductServiceUnitTests
    {
        private readonly Mock<IProductRepository> _repositoryMock = new();
        private readonly ProductService _service;

        public ProductServiceUnitTests()
        {
            _service = new ProductService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetProducts_AnyFilters_PassesAllFiltersToRepository()
        {
            int?[] categoriesId = [1, 2];

            await _service.GetProducts("name", "desc", categoriesId, 10, 20, 2, 3);

            _repositoryMock.Verify(r => r.GetProducts("name", "desc", categoriesId, 10, 20, 2, 3), Times.Once);
        }

        [Fact]
        public async Task GetProducts_RepositoryReturnsProducts_ReturnsSameProducts()
        {
            var products = new List<ProductsDb> { TestData.CreateProduct(id: 1) };
            SetupGetProducts().ReturnsAsync(products);

            var result = await _service.GetProducts(null, null, [], null, null, 1, 1);

            Assert.Same(products, result);
        }

        [Fact]
        public async Task GetProducts_RepositoryThrows_ExceptionPropagates()
        {
            SetupGetProducts().ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.GetProducts(null, null, [], null, null, 1, 1));
        }

        [Fact]
        public async Task GetProduct_RepositoryReturnsProduct_ReturnsSameProduct()
        {
            var product = TestData.CreateProduct(id: 1);
            _repositoryMock.Setup(r => r.GetProduct(1)).ReturnsAsync(product);

            var result = await _service.GetProduct(1);

            Assert.Same(product, result);
        }

        [Fact]
        public async Task GetProduct_RepositoryReturnsNull_ReturnsNull()
        {
            _repositoryMock.Setup(r => r.GetProduct(It.IsAny<int>())).ReturnsAsync((ProductsDb)null!);

            var result = await _service.GetProduct(999);

            Assert.Null(result);
        }

        private Moq.Language.Flow.ISetup<IProductRepository, Task<IEnumerable<ProductsDb>>> SetupGetProducts()
        {
            return _repositoryMock.Setup(r => r.GetProducts(
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<int?[]>(),
                It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>()));
        }
    }
}
