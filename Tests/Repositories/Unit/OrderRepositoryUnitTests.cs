using Entities;
using Microsoft.EntityFrameworkCore;
using Moq;
using Moq.EntityFrameworkCore;
using Repositories;

namespace Tests.Repositories.Unit
{
    [Trait("Category", "Unit")]
    public class OrderRepositoryUnitTests
    {
        private const int NewOrderId = 2;

        private readonly Mock<StoreDBContext> _contextMock = new();
        private readonly Order _existingOrder;
        private readonly List<Order> _orders;
        private readonly OrderRepository _repository;

        public OrderRepositoryUnitTests()
        {
            _existingOrder = TestData.CreateOrder(id: 1, items: TestData.CreateOrderItem(TestData.CreateProduct(id: 1)));
            _orders = new List<Order> { _existingOrder };
            _contextMock.Setup(c => c.Orders).ReturnsDbSet(_orders);
            _repository = new OrderRepository(_contextMock.Object);
        }

        private Mock<DbSet<Order>> OrdersMock => Mock.Get(_contextMock.Object.Orders);

        [Fact]
        public async Task AddOrder_ValidOrder_AddsAndSavesOnce()
        {
            var order = TestData.CreateOrder(id: NewOrderId);

            await _repository.AddOrder(order);

            OrdersMock.Verify(o => o.AddAsync(order, It.IsAny<CancellationToken>()), Times.Once);
            _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task AddOrder_ValidOrder_ReturnsSavedOrder()
        {
            OrdersMock
                .Setup(o => o.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
                .Callback<Order, CancellationToken>((order, _) => _orders.Add(order));
            var order = TestData.CreateOrder(id: NewOrderId);

            var result = await _repository.AddOrder(order);

            Assert.Same(order, result);
        }

        [Fact]
        public async Task GetOrder_ExistingId_ReturnsOrderWithItems()
        {
            var result = await _repository.GetOrder(_existingOrder.Id);

            Assert.Same(_existingOrder, result);
            Assert.Single(result.OrderItems);
        }

        [Theory]
        [InlineData(999)]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetOrder_NonExistingId_ReturnsNull(int id)
        {
            var result = await _repository.GetOrder(id);

            Assert.Null(result);
        }
    }
}
