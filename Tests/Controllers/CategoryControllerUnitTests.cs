using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebApi.Controllers;

namespace Tests.Controllers
{
    [Trait("Category", "Unit")]
    public class CategoryControllerUnitTests
    {
        private readonly Mock<ICategoryService> _serviceMock = new();
        private readonly CategoryController _controller;

        public CategoryControllerUnitTests()
        {
            _controller = new CategoryController(_serviceMock.Object, TestData.CreateMapper());
        }

        [Fact]
        public async Task Get_CategoriesExist_ReturnsOkWithMappedCategories()
        {
            var categories = new List<Category>
            {
                TestData.CreateCategory(id: 1, name: "Fruit"),
                TestData.CreateCategory(id: 2, name: "Vegetables")
            };
            _serviceMock.Setup(s => s.GetCategories()).ReturnsAsync(categories);

            var result = await _controller.Get();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var dtos = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value);
            Assert.Equal([new CategoryDTO(1, "Fruit"), new CategoryDTO(2, "Vegetables")], dtos);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsOkWithEmptyList()
        {
            _serviceMock.Setup(s => s.GetCategories()).ReturnsAsync(new List<Category>());

            var result = await _controller.Get();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value));
        }

        [Fact]
        public async Task Get_ServiceReturnsNull_ReturnsNotFound()
        {
            _serviceMock.Setup(s => s.GetCategories()).ReturnsAsync((IEnumerable<Category>)null!);

            var result = await _controller.Get();

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
