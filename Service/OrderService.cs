using Entities;
using Microsoft.Extensions.Logging;
using Repositories;
namespace Services
{
    public class OrderService:IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        ILogger<OrderService> _logger;

        public OrderService(IOrderRepository orderRepository, IProductRepository productRepository, ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task<Order?> AddOrder(Order order)
        {
            try
            {
                decimal totalPrice = 0;
                foreach (var item in order.OrderItems)
                {
                    var product = await _productRepository.GetProduct(item.ProductId);
                    if (product == null)
                    {
                        throw new Exception("Try to create order with products that not exist");
                    }
                    totalPrice += product.Price * item.Quentity;
                }
                if (order.TotalSum != totalPrice)
                {
                    _logger.LogError("Try to create order with price that not correct");
                    order.TotalSum = totalPrice;
                }
                return await _orderRepository.AddOrder(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw;
            }
        }

        public async Task<Order> GetOrder(int id)
        {
            return await _orderRepository.GetOrder(id);
        }
    }
}
