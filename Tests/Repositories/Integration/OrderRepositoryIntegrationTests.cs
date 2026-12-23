using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace Tests.Repositories.Integration
{
    [Trait("Category", "Integration")]
    public class OrderRepositoryIntegrationTests : IDisposable
    {
        private const int NonExistingId = 999999;

        private readonly DatabaseFixture _fixture = new();
        private readonly ProductsDb _product;
        private readonly User _user;

        public OrderRepositoryIntegrationTests()
        {
            _product = TestData.CreateProduct(name: "Apple");
            _user = TestData.CreateUser();
            using var context = _fixture.CreateContext();
            context.ProductsDbs.Add(_product);
            context.Users.Add(_user);
            context.SaveChanges();
        }

        public void Dispose() => _fixture.Dispose();

        [Fact]
        public async Task AddOrder_OrderWithItems_SavesOrderAndAssignsId()
        {
            using var context = _fixture.CreateContext();
            var repository = new OrderRepository(context);

            var result = await repository.AddOrder(CreateOrderWithItem(quantity: 2));

            Assert.True(result.Id > 0);
            var saved = await FindOrderAsync(result.Id);
            Assert.NotNull(saved);
            Assert.Equal(2, Assert.Single(saved.OrderItems).Quentity);
        }

        [Fact]
        public async Task AddOrder_OrderWithItems_ReturnsOrderWithProductsLoaded()
        {
            using var context = _fixture.CreateContext();
            var repository = new OrderRepository(context);

            var result = await repository.AddOrder(CreateOrderWithItem());

            Assert.Equal("Apple", Assert.Single(result.OrderItems).Product.ProductName);
        }

        [Fact]
        public async Task AddOrder_OrderWithoutItems_SavesOrder()
        {
            using var context = _fixture.CreateContext();
            var repository = new OrderRepository(context);

            var result = await repository.AddOrder(TestData.CreateOrder(userId: _user.Id));

            var saved = await FindOrderAsync(result.Id);
            Assert.NotNull(saved);
            Assert.Empty(saved.OrderItems);
        }

        [Fact]
        public async Task AddOrder_ItemWithNonExistingProduct_ThrowsDbUpdateException()
        {
            using var context = _fixture.CreateContext();
            var repository = new OrderRepository(context);
            var order = TestData.CreateOrder(userId: _user.Id, items: TestData.CreateOrderItem(productId: NonExistingId));

            await Assert.ThrowsAsync<DbUpdateException>(() => repository.AddOrder(order));
        }

        [Fact]
        public async Task AddOrder_NonExistingUser_ThrowsDbUpdateException()
        {
            using var context = _fixture.CreateContext();
            var repository = new OrderRepository(context);
            var order = TestData.CreateOrder(userId: NonExistingId, items: TestData.CreateOrderItem(_product.Id));

            await Assert.ThrowsAsync<DbUpdateException>(() => repository.AddOrder(order));
        }

        [Fact]
        public async Task AddOrder_NullOrder_ThrowsArgumentNullException()
        {
            using var context = _fixture.CreateContext();
            var repository = new OrderRepository(context);

            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddOrder(null!));
        }

        [Fact]
        public async Task GetOrder_ExistingId_ReturnsOrderWithItemsAndProducts()
        {
            var seeded = await SeedOrderAsync();
            using var context = _fixture.CreateContext();
            var repository = new OrderRepository(context);

            var result = await repository.GetOrder(seeded.Id);

            Assert.NotNull(result);
            Assert.Equal("Apple", Assert.Single(result.OrderItems).Product.ProductName);
        }

        [Theory]
        [InlineData(NonExistingId)]
        [InlineData(0)]
        [InlineData(-1)]
        public async Task GetOrder_NonExistingId_ReturnsNull(int id)
        {
            using var context = _fixture.CreateContext();
            var repository = new OrderRepository(context);

            var result = await repository.GetOrder(id);

            Assert.Null(result);
        }

        private Order CreateOrderWithItem(int quantity = 1)
        {
            return TestData.CreateOrder(userId: _user.Id, items: TestData.CreateOrderItem(_product.Id, quantity));
        }

        private async Task<Order> SeedOrderAsync()
        {
            using var context = _fixture.CreateContext();
            var order = CreateOrderWithItem();
            context.Orders.Add(order);
            await context.SaveChangesAsync();
            return order;
        }

        private async Task<Order?> FindOrderAsync(int id)
        {
            using var context = _fixture.CreateContext();
            return await context.Orders
                .Include(o => o.OrderItems)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
