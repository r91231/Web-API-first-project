using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WebApi.Controllers;

namespace Tests.Controllers
{
    [Trait("Category", "Unit")]
    public class OrdersControllerUnitTests
    {
        private const int SavedOrderId = 7;
        private const int UserId = 3;

        private readonly Mock<IOrderService> _serviceMock = new();
        private readonly OrdersController _controller;

        public OrdersControllerUnitTests()
        {
            _controller = new OrdersController(
                _serviceMock.Object, NullLogger<OrdersController>.Instance, TestData.CreateMapper());
        }

        [Fact]
        public async Task GetOrder_ExistingId_ReturnsOkWithMappedOrder()
        {
            var product = TestData.CreateProduct(id: 1, name: "Apple");
            var order = TestData.CreateOrder(id: SavedOrderId, userId: UserId, items: TestData.CreateOrderItem(product, quantity: 2));
            _serviceMock.Setup(s => s.GetOrder(SavedOrderId)).ReturnsAsync(order);

            var result = await _controller.Get(SavedOrderId);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var dto = Assert.IsType<OrderDTOResponse>(ok.Value);
            Assert.Equal(SavedOrderId, dto.Id);
            Assert.Equal(UserId, dto.UserId);
            Assert.Equal(order.TotalSum, dto.TotalSum);
            Assert.Equal(new OrderItemDTOResponse("Apple", 2), Assert.Single(dto.OrderItems));
        }

        [Fact]
        public async Task GetOrder_NonExistingId_ReturnsNotFound()
        {
            _serviceMock.Setup(s => s.GetOrder(It.IsAny<int>())).ReturnsAsync((Order)null!);

            var result = await _controller.Get(999);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Post_ValidOrder_PassesMappedOrderToService()
        {
            SetupAddOrderAssignsId();

            await _controller.Post(CreateOrderRequest());

            _serviceMock.Verify(s => s.AddOrder(It.Is<Order>(o =>
                o.UserId == UserId &&
                o.OrderItems.Count == 1 &&
                o.OrderItems.First().ProductId == 1 &&
                o.OrderItems.First().Quentity == 2)), Times.Once);
        }

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedAtGetWithSavedId()
        {
            SetupAddOrderAssignsId();

            var result = await _controller.Post(CreateOrderRequest());

            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrdersController.Get), created.ActionName);
            Assert.Equal(SavedOrderId, created.RouteValues!["id"]);
            var dto = Assert.IsType<OrderDTOResponse>(created.Value);
            Assert.Equal(SavedOrderId, dto.Id);
            Assert.Equal(UserId, dto.UserId);
        }

        [Fact]
        public async Task Post_ServiceReturnsNull_ReturnsBadRequest()
        {
            _serviceMock.Setup(s => s.AddOrder(It.IsAny<Order>())).ReturnsAsync((Order)null!);

            var result = await _controller.Post(CreateOrderRequest());

            Assert.IsType<BadRequestResult>(result.Result);
        }

        [Fact]
        public async Task Post_ServiceThrows_ReturnsNotFound()
        {
            _serviceMock.Setup(s => s.AddOrder(It.IsAny<Order>())).ThrowsAsync(new Exception());

            var result = await _controller.Post(CreateOrderRequest());

            Assert.IsType<NotFoundResult>(result.Result);
        }

        private static OrderDTORequest CreateOrderRequest()
        {
            return new OrderDTORequest(UserId, new DateTime(2026, 1, 1), 100, [new OrderItemDTORequest(1, 2)]);
        }

        /// <summary>Simulates the repository: the saved order gets its database id.</summary>
        private void SetupAddOrderAssignsId()
        {
            _serviceMock
                .Setup(s => s.AddOrder(It.IsAny<Order>()))
                .ReturnsAsync((Order order) =>
                {
                    order.Id = SavedOrderId;
                    return order;
                });
        }
    }
}
