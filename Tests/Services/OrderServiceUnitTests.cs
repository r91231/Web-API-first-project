using Entities;
using Microsoft.Extensions.Logging;
using Moq;
using Repositories;
using Services;

namespace Tests.Services
{
    [Trait("Category", "Unit")]
    public class OrderServiceUnitTests
    {
        private const int AppleId = 1;
        private const int BreadId = 2;
        private const int NonExistingProductId = 999;
        private const int CorrectTotalSum = 40;

        private readonly Mock<IOrderRepository> _orderRepositoryMock = new();
        private readonly Mock<IProductRepository> _productRepositoryMock = new();
        private readonly Mock<ILogger<OrderService>> _loggerMock = new();
        private readonly OrderService _service;

        public OrderServiceUnitTests()
        {
            SetupProduct(AppleId, price: 5);
            SetupProduct(BreadId, price: 10);
            _productRepositoryMock.Setup(r => r.GetProduct(NonExistingProductId)).ReturnsAsync((ProductsDb)null!);
            _service = new OrderService(
                _orderRepositoryMock.Object, _productRepositoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task AddOrder_ValidOrder_PassesOrderToRepositoryAndReturnsResult()
        {
            var order = CreateOrderWithTotalSum(CorrectTotalSum);
            var saved = TestData.CreateOrder(id: 1);
            _orderRepositoryMock.Setup(r => r.AddOrder(order)).ReturnsAsync(saved);

            var result = await _service.AddOrder(order);

            Assert.Same(saved, result);
        }

        [Fact]
        public async Task AddOrder_AnyItems_ChecksEachItemsProduct()
        {
            await _service.AddOrder(CreateOrderWithTotalSum(CorrectTotalSum));

            _productRepositoryMock.Verify(r => r.GetProduct(AppleId), Times.Once);
            _productRepositoryMock.Verify(r => r.GetProduct(BreadId), Times.Once);
        }

        [Fact]
        public async Task AddOrder_NonExistingProduct_ThrowsAndDoesNotSaveOrder()
        {
            var order = TestData.CreateOrder(
                items: [TestData.CreateOrderItem(AppleId),TestData.CreateOrderItem(NonExistingProductId)]);

            await Assert.ThrowsAsync<Exception>(() => _service.AddOrder(order));

            _orderRepositoryMock.Verify(r => r.AddOrder(It.IsAny<Order>()), Times.Never);
        }

        [Theory]
        [InlineData(CorrectTotalSum)]
        [InlineData(CorrectTotalSum - 1)]
        [InlineData(CorrectTotalSum + 1)]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task AddOrder_AnyRequestedTotalSum_SavesTotalCalculatedFromProductPrices(int requestedTotalSum)
        {
            await _service.AddOrder(CreateOrderWithTotalSum(requestedTotalSum));

            _orderRepositoryMock.Verify(r => r.AddOrder(It.Is<Order>(o => o.TotalSum == CorrectTotalSum)), Times.Once);
        }

        [Fact]
        public async Task AddOrder_WrongTotalSum_LogsError()
        {
            await _service.AddOrder(CreateOrderWithTotalSum(CorrectTotalSum + 1));

            _loggerMock.VerifyErrorsLogged(Times.Once());
        }

        [Fact]
        public async Task AddOrder_CorrectTotalSum_DoesNotLogError()
        {
            await _service.AddOrder(CreateOrderWithTotalSum(CorrectTotalSum));

            _loggerMock.VerifyErrorsLogged(Times.Never());
        }

        [Fact]
        public async Task AddOrder_RepositoryThrows_ExceptionPropagates()
        {
            _orderRepositoryMock.Setup(r => r.AddOrder(It.IsAny<Order>())).ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.AddOrder(TestData.CreateOrder()));
        }

        [Fact]
        public async Task GetOrder_RepositoryReturnsOrder_ReturnsSameOrder()
        {
            var order = TestData.CreateOrder(id: 1);
            _orderRepositoryMock.Setup(r => r.GetOrder(1)).ReturnsAsync(order);

            var result = await _service.GetOrder(1);

            Assert.Same(order, result);
        }

        [Fact]
        public async Task GetOrder_RepositoryReturnsNull_ReturnsNull()
        {
            _orderRepositoryMock.Setup(r => r.GetOrder(It.IsAny<int>())).ReturnsAsync((Order)null!);

            var result = await _service.GetOrder(999);

            Assert.Null(result);
        }

        /// <summary>Order of 2 apples and 3 breads, whose real total is <see cref="CorrectTotalSum"/>.</summary>
        private static Order CreateOrderWithTotalSum(decimal totalSum)
        {
            var order = TestData.CreateOrder(
                items: [TestData.CreateOrderItem(AppleId, quantity: 2), TestData.CreateOrderItem(BreadId, quantity: 3)]);
            order.TotalSum = totalSum;
            return order;
        }

        private void SetupProduct(int id, decimal price)
        {
            _productRepositoryMock.Setup(r => r.GetProduct(id)).ReturnsAsync(TestData.CreateProduct(id: id, price: price));
        }    }
}
