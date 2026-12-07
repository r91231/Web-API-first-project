using Entities;
using Moq;
using Repositories;
using Services;

namespace Tests
{
    [Trait("Category", "Unit")]
    public class OrderServiceUnitTests
    {
        private const int ExistingUserId = 1;
        private const int NonExistingUserId = 999;

        private readonly Mock<IOrderRepository> _orderRepositoryMock = new();
        private readonly Mock<IUserRepository> _userRepositoryMock = new();
        private readonly Mock<IProductRepository> _productRepositoryMock = new();
        private readonly OrderService _service;

        public OrderServiceUnitTests()
        {
            _userRepositoryMock.Setup(r => r.GetUser(ExistingUserId)).ReturnsAsync(TestData.CreateUser(id: ExistingUserId));
            _userRepositoryMock.Setup(r => r.GetUser(NonExistingUserId)).ReturnsAsync((User)null!);
            SetupAllProductsExist(true);
            _service = new OrderService(_orderRepositoryMock.Object, _userRepositoryMock.Object, _productRepositoryMock.Object);
        }

        [Fact]
        public async Task AddOrder_ExistingUser_PassesOrderToRepositoryAndReturnsResult()
        {
            var order = TestData.CreateOrder(userId: ExistingUserId);
            var saved = TestData.CreateOrder(id: 1, userId: ExistingUserId);
            _orderRepositoryMock.Setup(r => r.AddOrder(order)).ReturnsAsync(saved);

            var result = await _service.AddOrder(order);

            Assert.Same(saved, result);
        }

        [Fact]
        public async Task AddOrder_ExistingUser_ChecksTheOrdersUser()
        {
            await _service.AddOrder(TestData.CreateOrder(userId: ExistingUserId));

            _userRepositoryMock.Verify(r => r.GetUser(ExistingUserId), Times.Once);
        }

        [Fact]
        public async Task AddOrder_NonExistingUser_ReturnsNull()
        {
            var result = await _service.AddOrder(TestData.CreateOrder(userId: NonExistingUserId));

            Assert.Null(result);
        }

        [Fact]
        public async Task AddOrder_NonExistingUser_DoesNotSaveOrder()
        {
            await _service.AddOrder(TestData.CreateOrder(userId: NonExistingUserId));

            _orderRepositoryMock.Verify(r => r.AddOrder(It.IsAny<Order>()), Times.Never);
        }

        [Fact]
        public async Task AddOrder_NonExistingUser_DoesNotCheckProducts()
        {
            await _service.AddOrder(TestData.CreateOrder(userId: NonExistingUserId));

            _productRepositoryMock.Verify(r => r.AllProductsExist(It.IsAny<IEnumerable<int>>()), Times.Never);
        }

        [Fact]
        public async Task AddOrder_AnyItems_ChecksTheItemsProductIds()
        {
            var order = TestData.CreateOrder(
                userId: ExistingUserId,
                items: [TestData.CreateOrderItem(productId: 1), TestData.CreateOrderItem(productId: 2)]);

            await _service.AddOrder(order);

            _productRepositoryMock.Verify(
                r => r.AllProductsExist(It.Is<IEnumerable<int>>(ids => ids.SequenceEqual(new[] { 1, 2 }))),
                Times.Once);
        }

        [Fact]
        public async Task AddOrder_NonExistingProduct_ReturnsNullAndDoesNotSaveOrder()
        {
            SetupAllProductsExist(false);

            var result = await _service.AddOrder(
                TestData.CreateOrder(userId: ExistingUserId, items: TestData.CreateOrderItem(productId: 999)));

            Assert.Null(result);
            _orderRepositoryMock.Verify(r => r.AddOrder(It.IsAny<Order>()), Times.Never);
        }

        [Fact]
        public async Task AddOrder_RepositoryThrows_ExceptionPropagates()
        {
            _orderRepositoryMock.Setup(r => r.AddOrder(It.IsAny<Order>())).ThrowsAsync(new InvalidOperationException());

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.AddOrder(TestData.CreateOrder(userId: ExistingUserId)));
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

        private void SetupAllProductsExist(bool exist)
        {
            _productRepositoryMock
                .Setup(r => r.AllProductsExist(It.IsAny<IEnumerable<int>>()))
                .ReturnsAsync(exist);
        }
    }
}
