using AutoMapper;
using DTOs;
using Entities;

namespace Tests
{
    [Trait("Category", "Unit")]
    public class AutoMappingUnitTests
    {
        private readonly IMapper _mapper = TestData.CreateMapper();

        [Fact]
        public void Map_OrderRequestWithSeveralItems_MapsAllItemsInOrder()
        {
            var request = new OrderDTORequest(
                3, new DateTime(2026, 1, 1), 40, [new OrderItemDTORequest(1, 2), new OrderItemDTORequest(2, 3)]);

            var order = _mapper.Map<Order>(request);

            Assert.Equal(request.UserId, order.UserId);
            Assert.Equal(request.Date, order.Date);
            Assert.Equal(request.TotalSum, order.TotalSum);
            Assert.Equal([(1, 2), (2, 3)], order.OrderItems.Select(i => (i.ProductId, i.Quentity)));
        }

        [Fact]
        public void Map_ProductWithNullDescription_KeepsDescriptionNull()
        {
            var product = TestData.CreateProduct(description: null);

            var dto = _mapper.Map<ProductDTO>(product);

            Assert.Null(dto.Description);
        }

        [Fact]
        public void Map_OrderItemWithoutLoadedProduct_MapsNullProductName()
        {
            var item = TestData.CreateOrderItem(productId: 1, quantity: 2);

            var dto = _mapper.Map<OrderItemDTOResponse>(item);

            Assert.Equal(new OrderItemDTOResponse(null!, 2), dto);
        }
    }
}
