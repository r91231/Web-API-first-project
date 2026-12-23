using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;

namespace Tests.Controllers
{
    [Trait("Category", "Unit")]
    public class ProductControllerUnitTests
    {
        private readonly Mock<IProductService> _serviceMock = new();
        private readonly ProductController _controller;
        private readonly ProductsDb _apple = TestData.CreateProduct(
            id: 1, name: "Apple", price: 5, description: "Red fruit", category: TestData.CreateCategory(id: 1, name: "Fruit"));

        public ProductControllerUnitTests()
        {
            _controller = new ProductController(_serviceMock.Object, TestData.CreateMapper());
        }

        private static ProductDTO AppleDto => new(1, "Apple", "Fruit", 5, "Red fruit", "image.png");

        [Fact]
        public async Task GetProducts_ProductsExist_ReturnsOkWithMappedProducts()
        {
            SetupGetProducts().ReturnsAsync(new List<ProductsDb> { _apple });

            var result = await GetAllProducts();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var dtos = Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(ok.Value);
            Assert.Equal([AppleDto], dtos);
        }

        [Fact]
        public async Task GetProducts_AnyFilters_PassesFiltersToService()
        {
            int?[] categoriesId = [1, 2];
            SetupGetProducts().ReturnsAsync(new List<ProductsDb>());

            await _controller.Get("name", "desc", categoriesId, 10, 20, 2, 3);

            _serviceMock.Verify(s => s.GetProducts("name", "desc", categoriesId, 10, 20, 2, 3), Times.Once);
        }

        [Fact]
        public async Task GetProducts_NoProducts_ReturnsOkWithEmptyList()
        {
            SetupGetProducts().ReturnsAsync(new List<ProductsDb>());

            var result = await GetAllProducts();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(ok.Value));
        }

        [Fact]
        public async Task GetProducts_ServiceReturnsNull_ReturnsNotFound()
        {
            SetupGetProducts().ReturnsAsync((IEnumerable<ProductsDb>)null!);

            var result = await GetAllProducts();

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetProduct_ExistingId_ReturnsOkWithMappedProduct()
        {
            _serviceMock.Setup(s => s.GetProduct(1)).ReturnsAsync(_apple);

            var result = await _controller.Get(1);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(AppleDto, ok.Value);
        }

        [Fact]
        public async Task GetProduct_NonExistingId_ReturnsNotFound()
        {
            _serviceMock.Setup(s => s.GetProduct(It.IsAny<int>())).ReturnsAsync((ProductsDb)null!);

            var result = await _controller.Get(999);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        private Task<ActionResult<IEnumerable<ProductDTO>>> GetAllProducts()
        {
            return _controller.Get(null, null, [], null, null);
        }

        private Moq.Language.Flow.ISetup<IProductService, Task<IEnumerable<ProductsDb>>> SetupGetProducts()
        {
            return _serviceMock.Setup(s => s.GetProducts(
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<int?[]>(),
                It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int>(), It.IsAny<int>()));
        }
    }
}
